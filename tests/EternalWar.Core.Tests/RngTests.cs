using EternalWar.Core.Rng;
using Xunit;

namespace EternalWar.Core.Tests;

public sealed class RngTests
{
    [Fact]
    public void G15a_SplitMix64_from_zero_first_output()
    {
        ulong state = 0UL;
        Assert.Equal(0xE220A8397B1DCDAFUL, SplitMix64.Next(ref state));
    }

    [Fact]
    public void G15b_SplitMix64_from_zero_first_three_outputs()
    {
        ulong state = 0UL;
        Assert.Equal(0xE220A8397B1DCDAFUL, SplitMix64.Next(ref state));
        Assert.Equal(0x6E789E6AA1B965F4UL, SplitMix64.Next(ref state));
        Assert.Equal(0x06C45D188009454FUL, SplitMix64.Next(ref state));
    }

    [Fact]
    public void G16_xoshiro256_starstar_known_state()
    {
        Xoshiro256StarStar rng = new(1UL, 2UL, 3UL, 4UL);
        Assert.Equal(11520UL, rng.Next());
        Assert.Equal(0UL, rng.Next());
        Assert.Equal(1509978240UL, rng.Next());
        Assert.Equal(1215971899390074240UL, rng.Next());
    }

    [Fact]
    public void G17_stream_master_12345_id_1()
    {
        Xoshiro256StarStar rng = Xoshiro256StarStar.CreateStream(12_345UL, 1);
        Assert.Equal(15644863824077923962UL, rng.Next());
        Assert.Equal(11347426106432351635UL, rng.Next());
        Assert.Equal(13107477737336794434UL, rng.Next());
    }

    [Fact]
    public void Distinct_stream_ids_do_not_share_the_first_output()
    {
        ulong first = Xoshiro256StarStar.CreateStream(12_345UL, 1).Next();
        ulong other = Xoshiro256StarStar.CreateStream(12_345UL, 2).Next();
        Assert.NotEqual(first, other);
    }
}
