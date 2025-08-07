using System;
using System.IO;
using Il2CppDummyDll;

namespace AudioSynthesis.Sf2
{
	// Token: 0x02000231 RID: 561
	[Token(Token = "0x2000231")]
	public class SoundFontSampleData
	{
		// Token: 0x1700017A RID: 378
		// (get) Token: 0x06000D2B RID: 3371 RVA: 0x00004E18 File Offset: 0x00003018
		[Token(Token = "0x1700017A")]
		public int BitsPerSample
		{
			[Token(Token = "0x6000D2B")]
			[Address(RVA = "0x1D0AB0", Offset = "0x1CFAB0", VA = "0x101D0AB0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x06000D2C RID: 3372 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700017B")]
		public byte[] SampleData
		{
			[Token(Token = "0x6000D2C")]
			[Address(RVA = "0x1BF240", Offset = "0x1BE240", VA = "0x101BF240")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000D2D RID: 3373 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D2D")]
		[Address(RVA = "0x1FC5B0", Offset = "0x1FB5B0", VA = "0x101FC5B0")]
		public SoundFontSampleData(System.IO.BinaryReader reader)
		{
		}

		// Token: 0x04000CE9 RID: 3305
		[Token(Token = "0x4000CE9")]
		[FieldOffset(Offset = "0x8")]
		private byte[] samples;

		// Token: 0x04000CEA RID: 3306
		[Token(Token = "0x4000CEA")]
		[FieldOffset(Offset = "0xC")]
		private int bitsPerSample;
	}
}
