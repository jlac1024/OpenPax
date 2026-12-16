using OpenPax.Ui.Widgets;

namespace OpenPax.Ui.Tests;

public class SystemViewWrapTests
{
    [Fact]
    public void RetrogradeMoonCrossingZeroStaysInsideTheTables()
    {
        // Angle 125 tenths, radius 22, retrograde: 12.5 - (25/22 * 11) lands a
        // hair below zero, which used to wrap to exactly 360 and crash.
        var angle = 125 * 0.1;
        var speed = -(25.0 / 22);
        var wrapped = SystemView.Wrap(angle + (speed * 11));
        Assert.InRange((int)wrapped, 0, 359);
    }

    [Fact]
    public void EveryGeneratedMoonStaysInsideTheTablesAsItTurns()
    {
        for (var radius = 20; radius < 25; radius++)
        {
            foreach (var speed in new[] { 25.0 / radius, -(25.0 / radius) })
            {
                for (var tenths = 0; tenths < 3600; tenths++)
                {
                    for (var steps = 0L; steps < 400; steps++)
                    {
                        var wrapped = (int)SystemView.Wrap((tenths * 0.1) + (speed * steps));
                        if (wrapped is < 0 or > 359)
                        {
                            Assert.Fail($"radius {radius}, speed {speed}, angle {tenths * 0.1}, step {steps}: {wrapped}");
                        }
                    }
                }
            }
        }
    }
}
