using System;
using System.IO;
using Il2CppDummyDll;

namespace AudioSynthesis.Util.Riff
{
	// Token: 0x020001FF RID: 511
	[Token(Token = "0x20001FF")]
	public class DataChunk : Chunk
	{
		// Token: 0x17000104 RID: 260
		// (get) Token: 0x06000C1D RID: 3101 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000104")]
		public byte[] RawSampleData
		{
			[Token(Token = "0x6000C1D")]
			[Address(RVA = "0x1C7EB0", Offset = "0x1C6EB0", VA = "0x101C7EB0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000C1E RID: 3102 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C1E")]
		[Address(RVA = "0x2CDB50", Offset = "0x2CCB50", VA = "0x102CDB50")]
		public DataChunk(string id, int size, System.IO.BinaryReader reader)
		{
		}

		// Token: 0x04000B4E RID: 2894
		[Token(Token = "0x4000B4E")]
		[FieldOffset(Offset = "0x10")]
		private byte[] rawData;
	}
}
