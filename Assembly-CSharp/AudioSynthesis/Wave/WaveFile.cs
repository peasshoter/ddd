using System;
using AudioSynthesis.Util.Riff;
using Il2CppDummyDll;

namespace AudioSynthesis.Wave
{
	// Token: 0x020001F4 RID: 500
	[Token(Token = "0x20001F4")]
	public class WaveFile
	{
		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x06000BC3 RID: 3011 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170000F8")]
		public DataChunk Data
		{
			[Token(Token = "0x6000BC3")]
			[Address(RVA = "0x1D0AB0", Offset = "0x1CFAB0", VA = "0x101D0AB0")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x06000BC4 RID: 3012 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170000F9")]
		public FormatChunk Format
		{
			[Token(Token = "0x6000BC4")]
			[Address(RVA = "0x1C7EB0", Offset = "0x1C6EB0", VA = "0x101C7EB0")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x06000BC5 RID: 3013 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170000FA")]
		public Chunk[] Chunks
		{
			[Token(Token = "0x6000BC5")]
			[Address(RVA = "0x1BF240", Offset = "0x1BE240", VA = "0x101BF240")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000BC6 RID: 3014 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BC6")]
		[Address(RVA = "0x2DADD0", Offset = "0x2D9DD0", VA = "0x102DADD0")]
		public WaveFile(Chunk[] chunks)
		{
		}

		// Token: 0x06000BC7 RID: 3015 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000BC7")]
		public T FindChunk<T>(int startIndex = 0) where T : Chunk
		{
			return null;
		}

		// Token: 0x04000B37 RID: 2871
		[Token(Token = "0x4000B37")]
		[FieldOffset(Offset = "0x8")]
		private Chunk[] chks;

		// Token: 0x04000B38 RID: 2872
		[Token(Token = "0x4000B38")]
		[FieldOffset(Offset = "0xC")]
		private DataChunk dataChk;

		// Token: 0x04000B39 RID: 2873
		[Token(Token = "0x4000B39")]
		[FieldOffset(Offset = "0x10")]
		private FormatChunk fmtChk;
	}
}
