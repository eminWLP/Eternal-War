using System;
using System.Runtime.InteropServices;

namespace EternalWar.Contracts.Rendering;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public readonly record struct UnitRenderRecord(
    int EntityId,
    int ProvinceId,
    int MapXScaled,
    int MapYScaled,
    ushort CountryIndex,
    ushort IconAtlasIndex,
    byte OrganizationRatioByte,
    byte StrengthRatioByte,
    byte Flags);

public interface ISnapshotReader
{
    ulong CurrentTick { get; }
    ReadOnlySpan<UnitRenderRecord> GetUnitRenderSpan();
    ReadOnlySpan<ushort> GetProvinceOwnerSpan();
}
