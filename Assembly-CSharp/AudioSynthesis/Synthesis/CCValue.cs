using System;
using Il2CppDummyDll;

namespace AudioSynthesis.Synthesis
{
	// Token: 0x02000215 RID: 533
	[Token(Token = "0x2000215")]
	public struct CCValue
	{
		// Token: 0x17000146 RID: 326
		// (get) Token: 0x06000C94 RID: 3220 RVA: 0x000049E0 File Offset: 0x00002BE0
		// (set) Token: 0x06000C95 RID: 3221 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000146")]
		public byte Coarse
		{
			[Token(Token = "0x6000C94")]
			[Address(RVA = "0x2CD140", Offset = "0x2CC140", VA = "0x102CD140")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000C95")]
			[Address(RVA = "0x2CD170", Offset = "0x2CC170", VA = "0x102CD170")]
			set
			{
			}
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x06000C96 RID: 3222 RVA: 0x000049F8 File Offset: 0x00002BF8
		// (set) Token: 0x06000C97 RID: 3223 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000147")]
		public byte Fine
		{
			[Token(Token = "0x6000C96")]
			[Address(RVA = "0x2CD160", Offset = "0x2CC160", VA = "0x102CD160")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000C97")]
			[Address(RVA = "0x2CD1B0", Offset = "0x2CC1B0", VA = "0x102CD1B0")]
			set
			{
			}
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x06000C98 RID: 3224 RVA: 0x00004A10 File Offset: 0x00002C10
		// (set) Token: 0x06000C99 RID: 3225 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000148")]
		public short Combined
		{
			[Token(Token = "0x6000C98")]
			[Address(RVA = "0x2CD150", Offset = "0x2CC150", VA = "0x102CD150")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000C99")]
			[Address(RVA = "0x2CD190", Offset = "0x2CC190", VA = "0x102CD190")]
			set
			{
			}
		}

		// Token: 0x06000C9A RID: 3226 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C9A")]
		[Address(RVA = "0x2CD110", Offset = "0x2CC110", VA = "0x102CD110")]
		public CCValue(byte coarse, byte fine)
		{
		}

		// Token: 0x06000C9B RID: 3227 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000C9B")]
		[Address(RVA = "0x2CCFB0", Offset = "0x2CBFB0", VA = "0x102CCFB0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x06000C9C RID: 3228 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C9C")]
		[Address(RVA = "0x2CD0A0", Offset = "0x2CC0A0", VA = "0x102CD0A0")]
		private void UpdateCombined()
		{
		}

		// Token: 0x06000C9D RID: 3229 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C9D")]
		[Address(RVA = "0x2CD030", Offset = "0x2CC030", VA = "0x102CD030")]
		private void UpdateCoarseFinePair()
		{
		}

		// Token: 0x04000BC1 RID: 3009
		[Token(Token = "0x4000BC1")]
		[FieldOffset(Offset = "0x0")]
		private byte coarseValue;

		// Token: 0x04000BC2 RID: 3010
		[Token(Token = "0x4000BC2")]
		[FieldOffset(Offset = "0x1")]
		private byte fineValue;

		// Token: 0x04000BC3 RID: 3011
		[Token(Token = "0x4000BC3")]
		[FieldOffset(Offset = "0x2")]
		private short combined;
	}
}
