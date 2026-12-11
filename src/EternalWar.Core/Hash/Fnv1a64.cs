using System;

namespace EternalWar.Core.Hash;

public struct Fnv1a64
{
    public const ulong OffsetBasis = 14695981039346656037UL;
    public const ulong Prime = 1099511628211UL;

    private ulong _hash;

    public Fnv1a64()
    {
        _hash = OffsetBasis;
    }

    public void Add(byte value)
    {
        _hash ^= value;
        _hash *= Prime;
    }

    public void AddInt64(long value)
    {
        ulong bits = (ulong)value;
        Add((byte)bits);
        Add((byte)(bits >> 8));
        Add((byte)(bits >> 16));
        Add((byte)(bits >> 24));
        Add((byte)(bits >> 32));
        Add((byte)(bits >> 40));
        Add((byte)(bits >> 48));
        Add((byte)(bits >> 56));
    }

    public void AddUInt64(ulong bits)
    {
        Add((byte)bits);
        Add((byte)(bits >> 8));
        Add((byte)(bits >> 16));
        Add((byte)(bits >> 24));
        Add((byte)(bits >> 32));
        Add((byte)(bits >> 40));
        Add((byte)(bits >> 48));
        Add((byte)(bits >> 56));
    }

    public void AddInt32(int value)
    {
        uint bits = (uint)value;
        Add((byte)bits);
        Add((byte)(bits >> 8));
        Add((byte)(bits >> 16));
        Add((byte)(bits >> 24));
    }

    public void AddString(string value)
    {
        AddInt32(value.Length);
        foreach (char ch in value)
        {
            Add((byte)ch);
            Add((byte)(ch >> 8));
        }
    }

    public ulong Finish() => _hash;

    public static ulong Hash(ReadOnlySpan<byte> bytes)
    {
        Fnv1a64 hash = new();
        for (int i = 0; i < bytes.Length; i++)
        {
            hash.Add(bytes[i]);
        }

        return hash.Finish();
    }
}
