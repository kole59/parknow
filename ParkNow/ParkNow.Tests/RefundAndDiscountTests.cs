using Microsoft.Extensions.Options;
using ParkNow.Model.Enums;
using ParkNow.Services.Options;
using ParkNow.Services.Reservations;
using Xunit;

namespace ParkNow.Tests;

public class RefundAndDiscountTests
{
    private static readonly DateTime Now = new(2027, 1, 10, 10, 0, 0, DateTimeKind.Utc);
    private readonly RefundPolicy _policy = new(Microsoft.Extensions.Options.Options.Create(new RefundOptions()));

    [Theory]
    [InlineData(180, false, 100, 10.00)] // 3 h before the start
    [InlineData(120, false, 100, 10.00)] // exactly 2 h
    [InlineData(119, false, 50, 5.00)]
    [InlineData(1, false, 50, 5.00)]
    [InlineData(0, false, 0, 0.00)]      // already started
    [InlineData(-30, false, 0, 0.00)]
    [InlineData(-30, true, 100, 10.00)]  // admin always refunds everything
    public void RefundPolicy_FollowsRules(int minutesBeforeStart, bool admin, int percent, decimal amount)
    {
        var decision = _policy.Evaluate(10.00m, Now.AddMinutes(minutesBeforeStart), Now, admin);
        Assert.Equal(percent, decision.Percent);
        Assert.Equal(amount, decision.Amount);
    }

    [Fact]
    public void RefundPolicy_UsesAmountReceived_AndRounds()
    {
        Assert.Equal(3.33m, _policy.Evaluate(6.65m, Now.AddMinutes(30), Now, false).Amount);
    }

    [Fact]
    public void Discounts_SubscriptionFirstThenPercentPromo()
    {
        var r = DiscountCalculator.Apply(20.00m, 20, DiscountType.Percentage, 10);
        Assert.Equal((4.00m, 1.60m, 14.40m), (r.SubscriptionDiscount, r.PromoDiscount, r.Total));
    }

    [Fact]
    public void Discounts_FixedPromoNeverBelowZero()
    {
        var r = DiscountCalculator.Apply(3.00m, 0, DiscountType.FixedAmount, 5);
        Assert.Equal((0m, 3.00m, 0m), (r.SubscriptionDiscount, r.PromoDiscount, r.Total));
    }

    [Fact]
    public void Discounts_NoneLeavesBasePrice()
    {
        Assert.Equal(12.80m, DiscountCalculator.Apply(12.80m, 0, null, 0).Total);
    }
}
