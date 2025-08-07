using System;
using System.IO;
using Il2CppDummyDll;

namespace AudioSynthesis.Util.Riff
{
	// Token: 0x02000207 RID: 519
	[Token(Token = "0x2000207")]
	public class NoteChunk : Chunk
	{
		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000C40 RID: 3136 RVA: 0x00004698 File Offset: 0x00002898
		[Token(Token = "0x17000120")]
		public int CuePointId
		{
			[Token(Token = "0x6000C40")]
			[Address(RVA = "0x1C7EB0", Offset = "0x1C6EB0", VA = "0x101C7EB0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06000C41 RID: 3137 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000121")]
		public string Text
		{
			[Token(Token = "0x6000C41")]
			[Address(RVA = "0x1F0110", Offset = "0x1EF110", VA = "0x101F0110")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000C42 RID: 3138 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C42")]
		[Address(RVA = "0x2CE460", Offset = "0x2CD460", VA = "0x102CE460")]
		public NoteChunk(string id, int size, System.IO.BinaryReader reader)
		{
		}

		// Token: 0x04000B73 RID: 2931
		[Token(Token = "0x4000B73")]
		[FieldOffset(Offset = "0x10")]
		private int noteCuePointId;

		// Token: 0x04000B74 RID: 2932
		[Token(Token = "0x4000B74")]
		[FieldOffset(Offset = "0x14")]
		private string noteText;
	}
}
