using System;
using System.Globalization;
using System.Text;
using System.Text.Json;

namespace EternalWar.Core.Replay;

public static class ReplayJson
{
    public static string Write(ReplayDocument document)
    {
        StringBuilder builder = new();
        builder.Append("{\"formatVersion\":");
        builder.Append(document.FormatVersion.ToString(CultureInfo.InvariantCulture));
        builder.Append(",\"masterSeed\":\"");
        builder.Append(document.MasterSeed.ToString(CultureInfo.InvariantCulture));
        builder.Append("\",\"dataHash\":\"");
        builder.Append(document.DataHash.ToString("x16", CultureInfo.InvariantCulture));
        builder.Append("\",\"checkpointEveryTicks\":");
        builder.Append(document.CheckpointEveryTicks.ToString(CultureInfo.InvariantCulture));
        builder.Append(",\"commands\":[");
        for (int i = 0; i < document.Commands.Count; i++)
        {
            if (i > 0)
            {
                builder.Append(',');
            }

            ReplayCommand command = document.Commands[i];
            builder.Append("{\"tick\":");
            builder.Append(command.Tick.ToString(CultureInfo.InvariantCulture));
            builder.Append(",\"issuer\":");
            builder.Append(command.Issuer.ToString(CultureInfo.InvariantCulture));
            builder.Append(",\"sequence\":");
            builder.Append(command.Sequence.ToString(CultureInfo.InvariantCulture));
            builder.Append(",\"kind\":\"");
            builder.Append(Escape(command.Kind));
            builder.Append("\",\"delta\":");
            builder.Append(command.Delta.ToString(CultureInfo.InvariantCulture));
            builder.Append('}');
        }

        builder.Append("],\"checkpoints\":[");
        for (int i = 0; i < document.Checkpoints.Count; i++)
        {
            if (i > 0)
            {
                builder.Append(',');
            }

            ReplayCheckpoint checkpoint = document.Checkpoints[i];
            builder.Append("{\"tick\":");
            builder.Append(checkpoint.Tick.ToString(CultureInfo.InvariantCulture));
            builder.Append(",\"hash\":\"");
            builder.Append(checkpoint.Hash.ToString("x16", CultureInfo.InvariantCulture));
            builder.Append("\"}");
        }

        builder.Append("]}");
        return builder.ToString();
    }

    public static ReplayDocument Read(string json)
    {
        using JsonDocument parsed = JsonDocument.Parse(json);
        JsonElement root = parsed.RootElement;
        ReplayDocument document = new()
        {
            FormatVersion = root.GetProperty("formatVersion").GetInt32(),
            MasterSeed = ulong.Parse(root.GetProperty("masterSeed").GetString()!, CultureInfo.InvariantCulture),
            DataHash = ulong.Parse(root.GetProperty("dataHash").GetString()!, NumberStyles.HexNumber, CultureInfo.InvariantCulture),
            CheckpointEveryTicks = root.GetProperty("checkpointEveryTicks").GetInt32(),
        };

        foreach (JsonElement command in root.GetProperty("commands").EnumerateArray())
        {
            document.Commands.Add(new ReplayCommand
            {
                Tick = command.GetProperty("tick").GetInt64(),
                Issuer = command.GetProperty("issuer").GetInt32(),
                Sequence = command.GetProperty("sequence").GetInt32(),
                Kind = command.GetProperty("kind").GetString() ?? "",
                Delta = command.GetProperty("delta").GetInt64(),
            });
        }

        foreach (JsonElement checkpoint in root.GetProperty("checkpoints").EnumerateArray())
        {
            document.Checkpoints.Add(new ReplayCheckpoint
            {
                Tick = checkpoint.GetProperty("tick").GetInt64(),
                Hash = ulong.Parse(checkpoint.GetProperty("hash").GetString()!, NumberStyles.HexNumber, CultureInfo.InvariantCulture),
            });
        }

        return document;
    }

    private static string Escape(string value)
    {
        return value.Replace("\\", "\\\\", StringComparison.Ordinal).Replace("\"", "\\\"", StringComparison.Ordinal);
    }
}
