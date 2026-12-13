using Bytex.Indicators.Tests.Support;

namespace Bytex.Indicators.Tests;

public class ChaikinMoneyFlowTests
{
    [Fact]
    public void It_weights_each_close_by_volume_over_the_latest_full_window()
    {
        ChaikinMoneyFlow cmf = new(2);

        cmf.Update(Make.Bar(12m, 8m, 11m, volume: 3m));
        Assert.True(cmf.HasInputs);
        Assert.False(cmf.IsInitialized);

        cmf.Update(Make.Bar(12m, 8m, 8m, volume: 1m));

        // Signed volumes +1.5 and -1 give 0.5 over 4 total volume.
        Assert.True(cmf.IsInitialized);
        Assert.Equal(0.125m, cmf.Value);

        cmf.Update(Make.Bar(12m, 8m, 12m, volume: 3m));

        // The first bar leaves the window. Signed volumes -1 and +3 give 2 over 4.
        Assert.Equal(0.5m, cmf.Value);
    }

    [Fact]
    public void A_flat_bar_adds_its_volume_but_has_no_signed_volume()
    {
        ChaikinMoneyFlow cmf = new(2);

        cmf.Update(Make.Bar(12m, 8m, 12m, volume: 1m));
        cmf.Update(Make.Bar(10m, 10m, 10m, volume: 3m));

        Assert.Equal(0.25m, cmf.Value);
    }

    [Fact]
    public void A_full_window_with_no_volume_reports_zero()
    {
        ChaikinMoneyFlow cmf = new(2);

        cmf.Update(Make.Bar(12m, 8m, 12m, volume: 1m));
        cmf.Update(Make.Bar(12m, 8m, 12m, volume: 0m));
        Assert.Equal(1m, cmf.Value);

        cmf.Update(Make.Bar(12m, 8m, 8m, volume: 0m));

        Assert.True(cmf.IsInitialized);
        Assert.Equal(0m, cmf.Value);
    }

    [Fact]
    public void An_update_requires_a_full_bar()
    {
        ChaikinMoneyFlow cmf = new();

        Assert.Throws<NotSupportedException>(() => cmf.UpdateRaw(10m));
        Assert.Throws<NotSupportedException>(() => cmf.Update(Make.Quote(10m, 11m)));
        Assert.Throws<NotSupportedException>(() => cmf.Update(Make.Trade(10m)));
        Assert.False(cmf.HasInputs);
    }
}
