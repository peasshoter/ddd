using System;
using System.IO;
using Il2CppDummyDll;

namespace AudioSynthesis.Sf2
{
	// Token: 0x0200022E RID: 558
	[Token(Token = "0x200022E")]
	public class SoundFont
	{
		// Token: 0x17000167 RID: 359
		// (get) Token: 0x06000D12 RID: 3346 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000167")]
		public SoundFontInfo Info
		{
			[Token(Token = "0x6000D12")]
			[Address(RVA = "0x1BF240", Offset = "0x1BE240", VA = "0x101BF240")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x06000D13 RID: 3347 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000168")]
		public SoundFontSampleData SampleData
		{
			[Token(Token = "0x6000D13")]
			[Address(RVA = "0x1D0AB0", Offset = "0x1CFAB0", VA = "0x101D0AB0")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x06000D14 RID: 3348 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000169")]
		public SoundFontPresets Presets
		{
			[Token(Token = "0x6000D14")]
			[Address(RVA = "0x1C7EB0", Offset = "0x1C6EB0", VA = "0x101C7EB0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000D15 RID: 3349 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D15")]
		[Address(RVA = "0x1FCDD0", Offset = "0x1FBDD0", VA = "0x101FCDD0")]
		public SoundFont(IResource soundFont)
		{
		}

		// Token: 0x06000D16 RID: 3350 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D16")]
		[Address(RVA = "0x1FCDB0", Offset = "0x1FBDB0", VA = "0x101FCDB0")]
		public SoundFont(System.IO.Stream stream)
		{
		}

		// Token: 0x06000D17 RID: 3351 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D17")]
		[Address(RVA = "0x1FCAC0", Offset = "0x1FBAC0", VA = "0x101FCAC0")]
		private void Load(System.IO.Stream stream)
		{
		}

		// Token: 0x04000CD6 RID: 3286
		[Token(Token = "0x4000CD6")]
		[FieldOffset(Offset = "0x8")]
		private SoundFontInfo info;

		// Token: 0x04000CD7 RID: 3287
		[Token(Token = "0x4000CD7")]
		[FieldOffset(Offset = "0xC")]
		private SoundFontSampleData data;

		// Token: 0x04000CD8 RID: 3288
		[Token(Token = "0x4000CD8")]
		[FieldOffset(Offset = "0x10")]
		private SoundFontPresets presets;
	}
}
