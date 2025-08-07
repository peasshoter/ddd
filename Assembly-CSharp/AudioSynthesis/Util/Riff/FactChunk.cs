using System;
using System.IO;
using Il2CppDummyDll;

namespace AudioSynthesis.Util.Riff
{
	// Token: 0x02000200 RID: 512
	[Token(Token = "0x2000200")]
	public class FactChunk : Chunk
	{
		// Token: 0x17000105 RID: 261
		// (get) Token: 0x06000C1F RID: 3103 RVA: 0x00004488 File Offset: 0x00002688
		[Token(Token = "0x17000105")]
		public int SampleCount
		{
			[Token(Token = "0x6000C1F")]
			[Address(RVA = "0x1C7EB0", Offset = "0x1C6EB0", VA = "0x101C7EB0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000C20 RID: 3104 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C20")]
		[Address(RVA = "0x2CDBE0", Offset = "0x2CCBE0", VA = "0x102CDBE0")]
		public FactChunk(string id, int size, System.IO.BinaryReader reader)
		{
		}

		// Token: 0x04000B4F RID: 2895
		[Token(Token = "0x4000B4F")]
		[FieldOffset(Offset = "0x10")]
		private int factSampleCount;
	}
}
