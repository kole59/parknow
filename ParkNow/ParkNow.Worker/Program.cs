using DotNetEnv;
using EasyNetQ;
using ParkNow.Worker;
using ParkNow.Worker.Email;
using ParkNow.Common.Services.Messaging;
using Serilog;

// Configuration lives only in ParkNow/.env. Variables already set (e.g. by docker-compose) win.
Env.NoClobber().TraversePath().Load();

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .CreateLogger();

try
{
    var builder = Host.CreateApplicationBuilder(args);
    builder.Services.AddSerilog();

    var rabbitOptions = builder.Configuration.GetSection(RabbitMqOptions.SectionName).Get<RabbitMqOptions>()
        ?? throw new InvalidOperationException("RabbitMQ settings are missing. Check the .env file.");

    builder.Services.RegisterEasyNetQ(rabbitOptions.ToConnectionString(), register => register.EnableSystemTextJson());
    builder.Services.Configure<SmtpOptions>(builder.Configuration.GetSection(SmtpOptions.SectionName));
    builder.Services.AddSingleton<IEmailSender, SmtpEmailSender>();
    builder.Services.AddHostedService<MessageConsumerService>();

    var host = builder.Build();
    await host.RunAsync();
}
catch (Exception ex) when (ex is not HostAbortedException)
{
    Log.Fatal(ex, "ParkNow Worker terminated unexpectedly");
}
finally
{
    await Log.CloseAndFlushAsync();
}
