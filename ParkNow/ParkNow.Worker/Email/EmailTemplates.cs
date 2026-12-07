using System.Globalization;
using System.Net;
using ParkNow.Model.Enums;
using ParkNow.Model.Messages;

namespace ParkNow.Worker.Email;

/// <summary>
/// HTML e-mails in Bosnian. Every value from a message is HTML-encoded; times are shown in Sarajevo time.
/// Returns null when a message needs no e-mail.
/// </summary>
public static class EmailTemplates
{
    private static readonly TimeZoneInfo Sarajevo = TimeZoneInfo.FindSystemTimeZoneById("Europe/Sarajevo");
    private static readonly CultureInfo Bosnian = CultureInfo.InvariantCulture;

    public static EmailMessage? ReservationStatusChanged(ReservationStatusChanged m)
    {
        var details = Rows(
            ("Kod rezervacije", m.ReservationCode),
            ("Parking", m.ParkingName),
            ("Mjesto", m.SpotLabel),
            ("Vozilo", m.LicensePlate),
            ("Termin", $"{Local(m.StartTime)} – {Local(m.EndTime)}"),
            ("Iznos", Money(m.TotalPrice)));

        return m switch
        {
            { OldStatus: null } => Build(m.Email, m.FirstName, $"Rezervacija {m.ReservationCode} čeka plaćanje",
                $"<p>Vaša rezervacija je kreirana i mjesto je sačuvano za vas.</p>{details}" +
                $"<p>Platite je u aplikaciji do <b>{E(Local(m.PaymentDeadline))}</b>. Nakon toga se rezervacija automatski otkazuje.</p>"),
            { NewStatusCode: ReservationStatusCode.Confirmed } => Build(m.Email, m.FirstName, $"Rezervacija {m.ReservationCode} je potvrđena",
                $"<p>Plaćanje je uspjelo i rezervacija je potvrđena. Pokažite kod <b>{E(m.ReservationCode)}</b> na ulazu.</p>{details}"),
            { NewStatusCode: ReservationStatusCode.Cancelled, Expired: true } => Build(m.Email, m.FirstName, $"Rezervacija {m.ReservationCode} je istekla",
                $"<p>Rezervacija nije plaćena na vrijeme, pa je otkazana i mjesto je oslobođeno. Ništa nije naplaćeno.</p>{details}"),
            { NewStatusCode: ReservationStatusCode.Cancelled } => Build(m.Email, m.FirstName, $"Rezervacija {m.ReservationCode} je otkazana",
                $"<p>Rezervacija je otkazana. Razlog: <b>{E(m.Reason ?? "-")}</b>.</p>{details}" +
                (m.RefundAmount > 0 ? $"<p>Povrat od {E(Money(m.RefundAmount.Value))} je pokrenut (posebna poruka slijedi).</p>" : "<p>Za ovu rezervaciju nema povrata novca.</p>")),
            { NewStatusCode: ReservationStatusCode.Completed } => Build(m.Email, m.FirstName, $"Hvala što ste parkirali sa ParkNow ({m.ReservationCode})",
                $"<p>Vaša rezervacija je završena.</p>{details}<p>Kako je bilo? Ocijenite parking u aplikaciji u narednih 7 dana.</p>"),
            _ => null
        };
    }

    public static EmailMessage PaymentSucceeded(PaymentSucceeded m) => Build(m.Email, m.FirstName, $"Potvrda plaćanja: {m.Description}",
        "<p>Primili smo vaše plaćanje.</p>" + Rows(
            ("Za", m.Description),
            ("Iznos", Money(m.Amount)),
            ("Datum", Local(m.PaidAt)),
            ("Stripe referenca", m.StripeReference)));

    public static EmailMessage RefundIssued(RefundIssued m) => Build(m.Email, m.FirstName, $"Povrat novca za rezervaciju {m.ReservationCode}",
        "<p>Pokrenuli smo povrat novca na vašu karticu.</p>" + Rows(
            ("Rezervacija", m.ReservationCode),
            ("Iznos povrata", $"{Money(m.Amount)} ({m.Percent}%)"),
            ("Razlog", m.Reason)) +
        "<p>Novac obično stiže u roku od 5 do 10 radnih dana, zavisno od banke.</p>");

    public static EmailMessage ReservationEndingSoon(ReservationEndingSoon m) => Build(m.Email, m.FirstName, $"Rezervacija {m.ReservationCode} uskoro ističe",
        $"<p>Vaša rezervacija na parkingu <b>{E(m.ParkingName)}</b> (mjesto {E(m.SpotLabel)}) ističe u <b>{E(Local(m.EndTime))}</b>.</p>" +
        "<p>Ako vam treba još vremena, napravite novu rezervaciju u aplikaciji.</p>");

    public static EmailMessage PasswordResetRequested(PasswordResetRequested m) => Build(m.Email, m.FirstName, "Kod za promjenu lozinke",
        $"<p>Vaš kod za promjenu lozinke je:</p><p style=\"font-size:28px;font-weight:bold;letter-spacing:6px\">{E(m.Code)}</p>" +
        $"<p>Kod važi do {E(Local(m.ExpiresAt))}. Ako niste tražili promjenu lozinke, zanemarite ovu poruku.</p>");

    public static EmailMessage ServerErrorOccurred(ServerErrorOccurred m, string adminEmail) => Build(adminEmail, "Administrator", $"Greška na serveru: {m.Method} {m.Path}",
        "<p>API je vratio grešku 500.</p>" + Rows(
            ("Vrijeme", Local(m.OccurredAt)),
            ("Ruta", $"{m.Method} {m.Path}"),
            ("Korisnik", m.User),
            ("Trace id", m.TraceId),
            ("Tip greške", m.ExceptionType)) +
        "<p>Detalji su u logu servera pod istim trace id-jem.</p>");

    private static EmailMessage Build(string to, string firstName, string subject, string body)
    {
        var html = $"""
            <!DOCTYPE html>
            <html lang="bs"><body style="font-family:Arial,sans-serif;color:#222;max-width:600px;margin:auto">
            <h2 style="color:#1565C0">PARKNOW BIH</h2>
            <p>Pozdrav {E(firstName)},</p>
            {body}
            <hr style="border:none;border-top:1px solid #ddd"><p style="color:#888;font-size:12px">Ova poruka je poslana automatski. Ne odgovarajte na nju.</p>
            </body></html>
            """;
        return new EmailMessage(to, firstName, subject, html);
    }

    private static string Rows(params (string Label, string Value)[] rows)
        => "<table style=\"border-collapse:collapse\">" +
           string.Concat(rows.Select(r => $"<tr><td style=\"padding:4px 12px 4px 0;color:#666\">{E(r.Label)}</td><td style=\"padding:4px 0\"><b>{E(r.Value)}</b></td></tr>")) +
           "</table>";

    private static string E(string? value) => WebUtility.HtmlEncode(value ?? string.Empty);

    private static string Local(DateTime? utc) => utc.HasValue
        ? TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc.Value, DateTimeKind.Utc), Sarajevo).ToString("dd.MM.yyyy. HH:mm", Bosnian)
        : "-";

    private static string Money(decimal amount) => amount.ToString("0.00", Bosnian).Replace('.', ',') + " KM";
}
