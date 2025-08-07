using System;
using System.IO;
using AudioSynthesis.Util.Riff;
using Il2CppDummyDll;

namespace AudioSynthesis.Sf2.Chunks
{
	// Token: 0x02000236 RID: 566
	[Token(Token = "0x2000236")]
	public class ModulatorChunk : Chunk
	{
		// Token: 0x1700017F RID: 383
		// (get) Token: 0x06000D3A RID: 3386 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700017F")]
		public Modulator[] Modulators
		{
			[Token(Token = "0x6000D3A")]
			[Address(RVA = "0x1C7EB0", Offset = "0x1C6EB0", VA = "0x101C7EB0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000D3B RID: 3387 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D3B")]
		[Address(RVA = "0x1F3DA0", Offset = "0x1F2DA0", VA = "0x101F3DA0")]
		public ModulatorChunk(string id, int size, System.IO.BinaryReader reader)
		{
		}

		// Token: 0x04000CF2 RID: 3314
		[Token(Token = "0x4000CF2")]
		[FieldOffset(Offset = "0x10")]
		private Modulator[] modulators;
	}
}
