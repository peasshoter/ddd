using System;
using System.IO;
using Il2CppDummyDll;

namespace AudioSynthesis.Util.Riff
{
	// Token: 0x0200020E RID: 526
	[Token(Token = "0x200020E")]
	public class UnknownChunk : Chunk
	{
		// Token: 0x17000136 RID: 310
		// (get) Token: 0x06000C5C RID: 3164 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000136")]
		public byte[] Data
		{
			[Token(Token = "0x6000C5C")]
			[Address(RVA = "0x1C7EB0", Offset = "0x1C6EB0", VA = "0x101C7EB0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000C5D RID: 3165 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C5D")]
		[Address(RVA = "0x2CDB50", Offset = "0x2CCB50", VA = "0x102CDB50")]
		public UnknownChunk(string id, int size, System.IO.BinaryReader reader)
		{
		}

		// Token: 0x04000B8E RID: 2958
		[Token(Token = "0x4000B8E")]
		[FieldOffset(Offset = "0x10")]
		private byte[] data;
	}
}
