using Nebula.Core.Data.Chunks.BankChunks.Fonts;
using Nebula.Core.Memory;
using Nebula.Core.Utilities;

namespace Nebula.Core.Data.Chunks.BankChunks.Sounds
{
    public class SoundOffsets : Chunk
    {
        public int[] Offsets = new int[0];
        public List<int> SortedOffsets = new List<int>();

        public SoundOffsets()
        {
            ChunkName = "SoundOffsets";
            ChunkID = 0x5557;
        }

        public override void ReadCCN(ByteReader reader, params object[] extraInfo)
        {
            Offsets = new int[reader.Size() / 4];
            for (int i = 0; i < Offsets.Length; i++)
                Offsets[i] = reader.ReadInt();

            SortedOffsets = Offsets.ToList();
            SortedOffsets.RemoveAll(x => x == 0);
            SortedOffsets.Sort();

            NebulaCore.PackageData.SoundOffsets = this;
            if (NebulaCore.Fusion == 1.5f)
            {
                SoundBank bnk = NebulaCore.PackageData.SoundBank;
                ByteReader bnkReader = new ByteReader(bnk.ChunkData);
                int count = Offsets.Length > 0 ? Math.Min(Offsets.Length, bnk.Count) : bnk.Count;
                for (int i = 0; i < count; i++)
                {
                    if (Offsets.Length > 0)
                    {
                        int off = Offsets[i];
                        if (off == 0)
                            continue; // empty slot
                        if (off < 4 || off >= bnkReader.Size())
                        {
                            Logger.LogType(typeof(SoundOffsets), $"Invalid sound offset index={i} off={off} size={bnkReader.Size()}", NebulaCore.ColorRules[0]);
                            continue;
                        }
                        bnkReader.Seek(off - 4);
                    }

                    try
                    {
                        Sound snd = new Sound();
                        snd.ReadCCN(bnkReader);
                        bnk[snd.Handle] = snd;
                    }
                    catch (Exception ex)
                    {
                        Logger.LogType(typeof(SoundOffsets), $"Failed to read sound index={i}: {ex.Message}", NebulaCore.ColorRules[0]);
                    }
                }
            }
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
