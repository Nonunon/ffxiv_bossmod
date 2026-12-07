using System.IO;
using System.Text;

namespace BossMod;

// Reader side of Boss Mod Reborn's compact binary log format (their version 32, from 2026-11-21, ReplayBinaryCodec.cs).
// Local tooling only (dtcheck, harness), not for upstream.
// Records start with a one-byte opcode instead of a FourCC (0xFF escapes to a raw FourCC); ids, counts and deltas are varints;
// moves, HP/MP, frame fields and sequence numbers are written as changes from the previous value.
static class RebornCompactCodec
{
    public const byte FourCCEscape = 0xFF;

    public readonly record struct QuantizedPosRot(int X, int Y, int Z, int Rot);

    // index = opcode
    private static readonly string[] _tags =
    [
        "", "VER ", "FRAM", "UMRK", "RSV ", "ZONE", "PVP+", "PVP-", "DIRU", "ENVC",
        "LEME", "SLOG", "WAY+", "WAY-", "SGN+", "SGN-", "ACT+", "ACT-", "NAME", "CLSR",
        "MOVE", "ACSZ", "HP  ", "ATG+", "ATG-", "ALLY", "DIE+", "DIE-", "COM+", "COM-",
        "NENP", "MDLS", "EVTS", "TARG", "MNTD", "FORA", "TETH", "TET+", "TET-", "CST+",
        "CST-", "CST!", "ER  ", "STA+", "STA-", "STA!", "AIE+", "AIE-", "ICON", "VFX ",
        "ESTA", "EANM", "PATE", "PATS", "NYEL", "OPNT", "AVIS", "RFLG", "PAR ", "PAR+",
        "PAR-", "PAR!", "LB  ", "CLAR", "CLRJ", "CDN+", "CDN-", "CLAL", "CLCB", "CLST",
        "CLMV", "FLY+", "FLY-", "CLCD", "CLDA", "CLBH", "CBLU", "CBST", "CLVL", "CLAF",
        "CPET", "CHOC", "CLFT", "CLFD", "CLKV", "FATE", "HATE", "CLPR", "INVT", "FLOS",
        "DDPG", "DDMP", "DDPT", "DDIT", "DDCT", "DDMG", "IPCI", "IPCX", "IPCS",
    ];

    public static FourCC GetFourCC(byte op)
    {
        if (op >= _tags.Length || _tags[op].Length != 4)
            return default;
        var t = _tags[op];
        return new([(byte)t[0], (byte)t[1], (byte)t[2], (byte)t[3]]);
    }

    public static ulong ReadVarUInt(BinaryReader r)
    {
        ulong res = 0;
        var shift = 0;
        while (true)
        {
            var b = r.ReadByte();
            if (shift > 63 || shift == 63 && b > 1)
                throw new InvalidDataException("Corrupt varint in replay stream");
            res |= (ulong)(b & 0x7Fu) << shift;
            if ((b & 0x80u) == 0)
                return res;
            shift += 7;
        }
    }

    public static long ReadVarSInt(BinaryReader r)
    {
        var u = ReadVarUInt(r);
        return (long)((u >> 1) ^ (ulong)-(long)(u & 1u));
    }

    public static ulong ReadActorId(BinaryReader r)
    {
        var lo = r.ReadUInt32();
        return lo != 0xFFFFFFFFu ? lo : r.ReadUInt64();
    }

    public static ActionEffects ReadSparseActionEffects(BinaryReader r)
    {
        var effects = new ActionEffects();
        var mask = r.ReadByte();
        for (var i = 0; i < ActionEffects.MaxCount; ++i)
            if ((mask & (1 << i)) != 0)
                effects[i] = r.ReadUInt64();
        return effects;
    }

    public static bool TryQuantize(Vector4 v, out QuantizedPosRot q)
    {
        if (!float.IsFinite(v.X) || !float.IsFinite(v.Y) || !float.IsFinite(v.Z) || !float.IsFinite(v.W) ||
            MathF.Abs(v.X) > 2_000_000f || MathF.Abs(v.Y) > 2_000_000f || MathF.Abs(v.Z) > 2_000_000f || MathF.Abs(v.W) > 2_000_000f)
        {
            q = default;
            return false;
        }
        q = new((int)MathF.Round(v.X * 1000f), (int)MathF.Round(v.Y * 1000f), (int)MathF.Round(v.Z * 1000f), (int)MathF.Round(v.W * 1000f));
        return true;
    }

    public static Vector4 Dequantize(in QuantizedPosRot q) => new(q.X * 0.001f, q.Y * 0.001f, q.Z * 0.001f, q.Rot * 0.001f);

    // AIE+ records may point back at the effects of a recent CST! instead of repeating them
    public sealed class RecentEffectsCache
    {
        private readonly (uint GlobalSeq, int TargetIndex, ActionEffects Effects)[] _entries = new (uint, int, ActionEffects)[256];

        private static int Slot(uint globalSeq, int targetIndex) => (int)((globalSeq * 31u + (uint)targetIndex) & 255u);

        public void Record(uint globalSeq, int targetIndex, in ActionEffects effects)
        {
            if (globalSeq != 0)
                _entries[Slot(globalSeq, targetIndex)] = (globalSeq, targetIndex, effects);
        }

        public bool TryGet(uint globalSeq, int targetIndex, out ActionEffects effects)
        {
            if (globalSeq != 0)
            {
                ref readonly var e = ref _entries[Slot(globalSeq, targetIndex)];
                if (e.GlobalSeq == globalSeq && e.TargetIndex == targetIndex)
                {
                    effects = e.Effects;
                    return true;
                }
            }
            effects = default;
            return false;
        }
    }

    // Reborn v32 text logs escape '\', '|', CR and LF inside fields
    public static string[] SplitEscaped(string line)
    {
        List<string> res = [];
        var sb = new StringBuilder();
        for (var i = 0; i < line.Length; ++i)
        {
            var c = line[i];
            if (c == '\\' && i + 1 < line.Length)
            {
                var n = line[++i];
                sb.Append(n switch { 'r' => '\r', 'n' => '\n', _ => n });
            }
            else if (c == '|')
            {
                res.Add(sb.ToString());
                sb.Clear();
            }
            else
            {
                sb.Append(c);
            }
        }
        res.Add(sb.ToString());
        return [.. res];
    }
}
