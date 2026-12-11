using System;

namespace EternalWar.Core.Combat;

public static class FixedMath
{
    public const long Scale = 10_000L;

    public static long Mul(long a, long b) => (long)(((Int128)a * b) / Scale);

    public static long Div(long a, long b) => b == 0 ? 0 : (long)(((Int128)a * Scale) / b);

    public static long Clamp(long v, long min, long max) => v < min ? min : (v > max ? max : v);

    // visibilityScaled and speedScaled use Scale. See docs/spec/02-numeric-foundation.md.
    public static long ComputeHitProfileFactor(long visibilityScaled, long speedScaled, long gunProfileScaled)
    {
        if (speedScaled <= 0 || gunProfileScaled <= 0)
        {
            return Scale;
        }

        long shipProfileScaled = Div(visibilityScaled * 100L, speedScaled);
        long ratioScaled = Div(shipProfileScaled, gunProfileScaled);
        long squaredScaled = Mul(ratioScaled, ratioScaled);
        return Clamp(squaredScaled, 0L, Scale);
    }
}
