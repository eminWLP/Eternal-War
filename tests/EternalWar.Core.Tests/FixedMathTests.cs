using EternalWar.Core.Combat;
using Xunit;

namespace EternalWar.Core.Tests;

public sealed class FixedMathTests
{
    [Fact]
    public void G01_Mul_one_point_five_times_two()
    {
        Assert.Equal(30_000L, FixedMath.Mul(15_000L, 20_000L));
    }

    [Fact]
    public void G02_Div_one_point_five_by_two()
    {
        Assert.Equal(7_500L, FixedMath.Div(15_000L, 20_000L));
    }

    [Fact]
    public void G03_Div_one_by_three_truncates()
    {
        Assert.Equal(3_333L, FixedMath.Div(10_000L, 30_000L));
    }

    [Fact]
    public void G04_Mul_negative_truncates_toward_zero()
    {
        Assert.Equal(0L, FixedMath.Mul(-1L, 5_000L));
    }

    [Fact]
    public void Div_by_zero_returns_zero()
    {
        Assert.Equal(0L, FixedMath.Div(10_000L, 0L));
    }

    [Fact]
    public void Div_negative_truncates_toward_zero()
    {
        Assert.Equal(-3_333L, FixedMath.Div(-10_000L, 30_000L));
    }

    [Theory]
    [InlineData(5L, 0L, 10L, 5L)]
    [InlineData(-1L, 0L, 10L, 0L)]
    [InlineData(11L, 0L, 10L, 10L)]
    public void Clamp_keeps_value_inside_bounds(long value, long low, long high, long expected)
    {
        Assert.Equal(expected, FixedMath.Clamp(value, low, high));
    }

    [Fact]
    public void G12_hit_profile_visibility_10_speed_30_gun_50()
    {
        long scale = FixedMath.Scale;
        Assert.Equal(4_443L, FixedMath.ComputeHitProfileFactor(10L * scale, 30L * scale, 50L * scale));
    }

    [Fact]
    public void G13_hit_profile_clamps_to_one()
    {
        long scale = FixedMath.Scale;
        Assert.Equal(10_000L, FixedMath.ComputeHitProfileFactor(120L * scale, 8L * scale, 30L * scale));
    }

    [Fact]
    public void Hit_profile_non_positive_speed_or_gun_returns_scale()
    {
        Assert.Equal(FixedMath.Scale, FixedMath.ComputeHitProfileFactor(10_000L, 0L, 10_000L));
        Assert.Equal(FixedMath.Scale, FixedMath.ComputeHitProfileFactor(10_000L, 10_000L, -1L));
    }
}
