using System;
using System.IO;
using Il2CppDummyDll;

namespace AudioSynthesis.Util.Riff
{
	// Token: 0x02000204 RID: 516
	[Token(Token = "0x2000204")]
	public class LabelChunk : Chunk
	{
		// Token: 0x17000114 RID: 276
		// (get) Token: 0x06000C31 RID: 3121 RVA: 0x000045D8 File Offset: 0x000027D8
		[Token(Token = "0x17000114")]
		public int CuePointId
		{
			[Token(Token = "0x6000C31")]
			[Address(RVA = "0x1C7EB0", Offset = "0x1C6EB0", VA = "0x101C7EB0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x06000C32 RID: 3122 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000115")]
		public string Text
		{
			[Token(Token = "0x6000C32")]
			[Address(RVA = "0x1F0110", Offset = "0x1EF110", VA = "0x101F0110")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000C33 RID: 3123 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C33")]
		[Address(RVA = "0x2CE460", Offset = "0x2CD460", VA = "0x102CE460")]
		public LabelChunk(string id, int size, System.IO.BinaryReader reader)
		{
		}

		// Token: 0x04000B67 RID: 2919
		[Token(Token = "0x4000B67")]
		[FieldOffset(Offset = "0x10")]
		private int lblCuePointId;

		// Token: 0x04000B68 RID: 2920
		[Token(Token = "0x4000B68")]
		[FieldOffset(Offset = "0x14")]
		private string lblText;
	}
}
