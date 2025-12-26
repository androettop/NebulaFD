using Nebula.Core.Memory;
using Nebula.Core.Utilities;

namespace Nebula.Core.Data.Chunks.ObjectChunks.ObjectCommon
{
    public class ObjectAlterableNames : Chunk
    {
        public override void ReadCCN(ByteReader reader, params object[] extraInfo)
        {
            ObjectCommon oC = (ObjectCommon)extraInfo[0];

            long baseOffset = reader.Tell();
            long headerEnd = baseOffset + 12; // 6 ushorts read below
            reader.ReadUShort();
            ushort altValOffset = reader.ReadUShort();
            reader.ReadUShort();
            ushort altFlgOffset = reader.ReadUShort();
            reader.ReadUShort();
            ushort altStrOffset = reader.ReadUShort();
            reader.ReadUShort();

            // Read alterable values
            if (altValOffset > 0 && baseOffset + altValOffset < reader.Size())
            {
                reader.Seek(baseOffset + altValOffset);
                short altValCnt = reader.ReadShort();
                if (altValCnt < 0 || altValCnt > 1024) // sanity to avoid corrupt offsets
                {
                    Logger.LogType(typeof(ObjectAlterableNames), $"Invalid altValCnt={altValCnt} at offset={baseOffset + altValOffset}, handle maybe?" , NebulaCore.ColorRules[0]);
                    altValCnt = 0;
                }
                List<ushort> altValOffsets = new();
                for (int i = 0; i < altValCnt; i++)
                    altValOffsets.Add(reader.ReadUShort());
                for (int i = 0; i < altValCnt; i++)
                {
                    long target = baseOffset + altValOffset + altValOffsets[i];
                    if (target < reader.Size() && i < oC.ObjectAlterableValues.Names.Length)
                    {
                        reader.Seek(target);
                        oC.ObjectAlterableValues.Names[i] = reader.ReadYuniversal();
                    }
                    else
                    {
                        Logger.LogType(typeof(ObjectAlterableNames), $"Skipped altVal i={i} target={target} size={reader.Size()} namesLen={oC.ObjectAlterableValues.Names.Length}", NebulaCore.ColorRules[0]);
                    }
                }
            }
            else
            {
                Logger.LogType(typeof(ObjectAlterableNames), $"altValOffset invalid: {altValOffset} base={baseOffset} size={reader.Size()}", NebulaCore.ColorRules[0]);
            }

            // Read alterable flags
            if (altFlgOffset > 0 && baseOffset + altFlgOffset < reader.Size())
            {
                reader.Seek(baseOffset + altFlgOffset);
                short altFlgCnt = reader.ReadShort();
                if (altFlgCnt < 0 || altFlgCnt > 1024)
                {
                    Logger.LogType(typeof(ObjectAlterableNames), $"Invalid altFlgCnt={altFlgCnt} at offset={baseOffset + altFlgOffset}", NebulaCore.ColorRules[0]);
                    altFlgCnt = 0;
                }
                List<ushort> altFlgOffsets = new();
                for (int i = 0; i < altFlgCnt; i++)
                    altFlgOffsets.Add(reader.ReadUShort());
                for (int i = 0; i < altFlgCnt; i++)
                {
                    long target = baseOffset + altFlgOffset + altFlgOffsets[i];
                    if (target < reader.Size() && i < oC.ObjectAlterableValues.FlagNames.Length)
                    {
                        reader.Seek(target);
                        oC.ObjectAlterableValues.FlagNames[i] = reader.ReadYuniversal();
                    }
                    else
                    {
                        Logger.LogType(typeof(ObjectAlterableNames), $"Skipped altFlag i={i} target={target} size={reader.Size()} flagsLen={oC.ObjectAlterableValues.FlagNames.Length}", NebulaCore.ColorRules[0]);
                    }
                }
            }
            else
            {
                Logger.LogType(typeof(ObjectAlterableNames), $"altFlgOffset invalid: {altFlgOffset} base={baseOffset} size={reader.Size()}", NebulaCore.ColorRules[0]);
            }

            // Read alterable strings
            if (altStrOffset > 0 && baseOffset + altStrOffset < reader.Size())
            {
                reader.Seek(baseOffset + altStrOffset);
                short altStrCnt = reader.ReadShort();
                if (altStrCnt < 0 || altStrCnt > 1024)
                {
                    Logger.LogType(typeof(ObjectAlterableNames), $"Invalid altStrCnt={altStrCnt} at offset={baseOffset + altStrOffset}", NebulaCore.ColorRules[0]);
                    altStrCnt = 0;
                }
                List<ushort> altStrOffsets = new();
                for (int i = 0; i < altStrCnt; i++)
                    altStrOffsets.Add(reader.ReadUShort());
                for (int i = 0; i < altStrCnt; i++)
                {
                    long target = baseOffset + altStrOffset + altStrOffsets[i];
                    if (target < reader.Size() && i < oC.ObjectAlterableStrings.Names.Length)
                    {
                        reader.Seek(target);
                        oC.ObjectAlterableStrings.Names[i] = reader.ReadYuniversal();
                    }
                    else
                    {
                        Logger.LogType(typeof(ObjectAlterableNames), $"Skipped altStr i={i} target={target} size={reader.Size()} strsLen={oC.ObjectAlterableStrings.Names.Length}", NebulaCore.ColorRules[0]);
                    }
                }
            }
            else
            {
                Logger.LogType(typeof(ObjectAlterableNames), $"altStrOffset invalid: {altStrOffset} base={baseOffset} size={reader.Size()}", NebulaCore.ColorRules[0]);
            }

            // Ensure caller continues from the header end, regardless of jumps above.
            reader.Seek(headerEnd);
        }

        public override void ReadMFA(ByteReader reader, params object[] extraInfo)
        {

        }

        public override void WriteCCN(ByteWriter writer, params object[] extraInfo)
        {

        }

        public override void WriteMFA(ByteWriter writer, params object[] extraInfo)
        {

        }
    }
}
