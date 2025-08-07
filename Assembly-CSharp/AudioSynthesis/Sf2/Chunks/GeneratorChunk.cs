using System;
using System.IO;
using AudioSynthesis.Util.Riff;
using Il2CppDummyDll;

namespace AudioSynthesis.Sf2.Chunks
{
	// Token: 0x02000233 RID: 563
	[Token(Token = "0x2000233")]
	public class GeneratorChunk : Chunk
	{
		// Token: 0x1700017E RID: 382
		// (get) Token: 0x06000D34 RID: 3380 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000D35 RID: 3381 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700017E")]
		public Generator[] Generators
		{
			[Token(Token = "0x6000D34")]
			[Address(RVA = "0x1C7EB0", Offset = "0x1C6EB0", VA = "0x101C7EB0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000D35")]
			[Address(RVA = "0x1C7F50", Offset = "0x1C6F50", VA = "0x101C7F50")]
			set
			{
			}
		}

		// Token: 0x06000D36 RID: 3382 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D36")]
		[Address(RVA = "0x1F0120", Offset = "0x1EF120", VA = "0x101F0120")]
		public GeneratorChunk(string id, int size, System.IO.BinaryReader reader)
		{
		}

		// Token: 0x04000CED RID: 3309
		[Token(Token = "0x4000CED")]
		[FieldOffset(Offset = "0x10")]
		private Generator[] generators;
	}
}
