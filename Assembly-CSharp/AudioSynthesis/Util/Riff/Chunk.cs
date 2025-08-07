using System;
using Il2CppDummyDll;

namespace AudioSynthesis.Util.Riff
{
	// Token: 0x020001FC RID: 508
	[Token(Token = "0x20001FC")]
	public abstract class Chunk
	{
		// Token: 0x170000FB RID: 251
		// (get) Token: 0x06000C11 RID: 3089 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170000FB")]
		public string ChunkId
		{
			[Token(Token = "0x6000C11")]
			[Address(RVA = "0x1BF240", Offset = "0x1BE240", VA = "0x101BF240")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x06000C12 RID: 3090 RVA: 0x000043F8 File Offset: 0x000025F8
		[Token(Token = "0x170000FC")]
		public int ChunkSize
		{
			[Token(Token = "0x6000C12")]
			[Address(RVA = "0x1D0AB0", Offset = "0x1CFAB0", VA = "0x101D0AB0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000C13 RID: 3091 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C13")]
		[Address(RVA = "0x201C10", Offset = "0x200C10", VA = "0x10201C10")]
		public Chunk(string id, int size)
		{
		}

		// Token: 0x04000B45 RID: 2885
		[Token(Token = "0x4000B45")]
		[FieldOffset(Offset = "0x8")]
		protected string id;

		// Token: 0x04000B46 RID: 2886
		[Token(Token = "0x4000B46")]
		[FieldOffset(Offset = "0xC")]
		protected int size;
	}
}
