using System;
using System.IO;
using AudioSynthesis.Util.Riff;
using Il2CppDummyDll;

namespace AudioSynthesis.Sf2.Chunks
{
	// Token: 0x02000239 RID: 569
	[Token(Token = "0x2000239")]
	public class SampleHeaderChunk : Chunk
	{
		// Token: 0x17000180 RID: 384
		// (get) Token: 0x06000D3F RID: 3391 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000D40 RID: 3392 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000180")]
		public SampleHeader[] SampleHeaders
		{
			[Token(Token = "0x6000D3F")]
			[Address(RVA = "0x1C7EB0", Offset = "0x1C6EB0", VA = "0x101C7EB0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000D40")]
			[Address(RVA = "0x1C7F50", Offset = "0x1C6F50", VA = "0x101C7F50")]
			set
			{
			}
		}

		// Token: 0x06000D41 RID: 3393 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D41")]
		[Address(RVA = "0x1F8D30", Offset = "0x1F7D30", VA = "0x101F8D30")]
		public SampleHeaderChunk(string id, int size, System.IO.BinaryReader reader)
		{
		}

		// Token: 0x04000CFC RID: 3324
		[Token(Token = "0x4000CFC")]
		[FieldOffset(Offset = "0x10")]
		private SampleHeader[] sampleHeaders;
	}
}
