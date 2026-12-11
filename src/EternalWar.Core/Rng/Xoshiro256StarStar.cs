namespace EternalWar.Core.Rng;

public struct Xoshiro256StarStar
{
    public ulong S0;
    public ulong S1;
    public ulong S2;
    public ulong S3;

    public Xoshiro256StarStar(ulong s0, ulong s1, ulong s2, ulong s3)
    {
        S0 = s0;
        S1 = s1;
        S2 = s2;
        S3 = s3;
    }

    public static Xoshiro256StarStar CreateStream(ulong masterSeed, int streamId)
    {
        ulong state = masterSeed ^ ((ulong)streamId * SplitMix64.Gamma);
        return new Xoshiro256StarStar(
            SplitMix64.Next(ref state),
            SplitMix64.Next(ref state),
            SplitMix64.Next(ref state),
            SplitMix64.Next(ref state));
    }

    public ulong Next()
    {
        ulong result = Rotl(S1 * 5UL, 7) * 9UL;
        ulong t = S1 << 17;
        S2 ^= S0;
        S3 ^= S1;
        S1 ^= S2;
        S0 ^= S3;
        S2 ^= t;
        S3 = Rotl(S3, 45);
        return result;
    }

    private static ulong Rotl(ulong x, int k) => (x << k) | (x >> (64 - k));
}
