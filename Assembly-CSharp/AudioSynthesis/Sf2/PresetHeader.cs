using System;
using Il2CppDummyDll;

namespace AudioSynthesis.Sf2
{
	// Token: 0x0200022B RID: 555
	[Token(Token = "0x200022B")]
	public class PresetHeader
	{
		// Token: 0x17000157 RID: 343
		// (get) Token: 0x06000CF5 RID: 3317 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000CF6 RID: 3318 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000157")]
		public string Name
		{
			[Token(Token = "0x6000CF5")]
			[Address(RVA = "0x1BF240", Offset = "0x1BE240", VA = "0x101BF240")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000CF6")]
			[Address(RVA = "0x1C7F40", Offset = "0x1C6F40", VA = "0x101C7F40")]
			set
			{
			}
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x06000CF7 RID: 3319 RVA: 0x00004C98 File Offset: 0x00002E98
		// (set) Token: 0x06000CF8 RID: 3320 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000158")]
		public int PatchNumber
		{
			[Token(Token = "0x6000CF7")]
			[Address(RVA = "0x1F87C0", Offset = "0x1F77C0", VA = "0x101F87C0")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000CF8")]
			[Address(RVA = "0x1F0410", Offset = "0x1EF410", VA = "0x101F0410")]
			set
			{
			}
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x06000CF9 RID: 3321 RVA: 0x00004CB0 File Offset: 0x00002EB0
		// (set) Token: 0x06000CFA RID: 3322 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000159")]
		public int BankNumber
		{
			[Token(Token = "0x6000CF9")]
			[Address(RVA = "0x1F87B0", Offset = "0x1F77B0", VA = "0x101F87B0")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000CFA")]
			[Address(RVA = "0x1F87D0", Offset = "0x1F77D0", VA = "0x101F87D0")]
			set
			{
			}
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x06000CFB RID: 3323 RVA: 0x00004CC8 File Offset: 0x00002EC8
		// (set) Token: 0x06000CFC RID: 3324 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700015A")]
		public int Library
		{
			[Token(Token = "0x6000CFB")]
			[Address(RVA = "0x1C7EB0", Offset = "0x1C6EB0", VA = "0x101C7EB0")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000CFC")]
			[Address(RVA = "0x1C7F50", Offset = "0x1C6F50", VA = "0x101C7F50")]
			set
			{
			}
		}

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x06000CFD RID: 3325 RVA: 0x00004CE0 File Offset: 0x00002EE0
		// (set) Token: 0x06000CFE RID: 3326 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700015B")]
		public int Genre
		{
			[Token(Token = "0x6000CFD")]
			[Address(RVA = "0x1F0110", Offset = "0x1EF110", VA = "0x101F0110")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000CFE")]
			[Address(RVA = "0x1F4300", Offset = "0x1F3300", VA = "0x101F4300")]
			set
			{
			}
		}

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x06000CFF RID: 3327 RVA: 0x00004CF8 File Offset: 0x00002EF8
		// (set) Token: 0x06000D00 RID: 3328 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700015C")]
		public int Morphology
		{
			[Token(Token = "0x6000CFF")]
			[Address(RVA = "0x1F3D60", Offset = "0x1F2D60", VA = "0x101F3D60")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000D00")]
			[Address(RVA = "0x1F87E0", Offset = "0x1F77E0", VA = "0x101F87E0")]
			set
			{
			}
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x06000D01 RID: 3329 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000D02 RID: 3330 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700015D")]
		public Zone[] Zones
		{
			[Token(Token = "0x6000D01")]
			[Address(RVA = "0x1F3D70", Offset = "0x1F2D70", VA = "0x101F3D70")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000D02")]
			[Address(RVA = "0x1F87F0", Offset = "0x1F77F0", VA = "0x101F87F0")]
			set
			{
			}
		}

		// Token: 0x06000D03 RID: 3331 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000D03")]
		[Address(RVA = "0x1F8730", Offset = "0x1F7730", VA = "0x101F8730", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x06000D04 RID: 3332 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D04")]
		[Address(RVA = "0x1BFE80", Offset = "0x1BEE80", VA = "0x101BFE80")]
		public PresetHeader()
		{
		}

		// Token: 0x04000CC4 RID: 3268
		[Token(Token = "0x4000CC4")]
		[FieldOffset(Offset = "0x8")]
		private string name;

		// Token: 0x04000CC5 RID: 3269
		[Token(Token = "0x4000CC5")]
		[FieldOffset(Offset = "0xC")]
		private ushort patchNumber;

		// Token: 0x04000CC6 RID: 3270
		[Token(Token = "0x4000CC6")]
		[FieldOffset(Offset = "0xE")]
		private ushort bankNumber;

		// Token: 0x04000CC7 RID: 3271
		[Token(Token = "0x4000CC7")]
		[FieldOffset(Offset = "0x10")]
		private int library;

		// Token: 0x04000CC8 RID: 3272
		[Token(Token = "0x4000CC8")]
		[FieldOffset(Offset = "0x14")]
		private int genre;

		// Token: 0x04000CC9 RID: 3273
		[Token(Token = "0x4000CC9")]
		[FieldOffset(Offset = "0x18")]
		private int morphology;

		// Token: 0x04000CCA RID: 3274
		[Token(Token = "0x4000CCA")]
		[FieldOffset(Offset = "0x1C")]
		private Zone[] zones;
	}
}
