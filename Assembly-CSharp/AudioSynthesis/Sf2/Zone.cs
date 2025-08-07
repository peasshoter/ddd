using System;
using Il2CppDummyDll;

namespace AudioSynthesis.Sf2
{
	// Token: 0x02000232 RID: 562
	[Token(Token = "0x2000232")]
	public class Zone
	{
		// Token: 0x1700017C RID: 380
		// (get) Token: 0x06000D2E RID: 3374 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000D2F RID: 3375 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700017C")]
		public Modulator[] Modulators
		{
			[Token(Token = "0x6000D2E")]
			[Address(RVA = "0x1BF240", Offset = "0x1BE240", VA = "0x101BF240")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000D2F")]
			[Address(RVA = "0x1C7F40", Offset = "0x1C6F40", VA = "0x101C7F40")]
			set
			{
			}
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x06000D30 RID: 3376 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000D31 RID: 3377 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700017D")]
		public Generator[] Generators
		{
			[Token(Token = "0x6000D30")]
			[Address(RVA = "0x1D0AB0", Offset = "0x1CFAB0", VA = "0x101D0AB0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000D31")]
			[Address(RVA = "0x1F0760", Offset = "0x1EF760", VA = "0x101F0760")]
			set
			{
			}
		}

		// Token: 0x06000D32 RID: 3378 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000D32")]
		[Address(RVA = "0x1FD2F0", Offset = "0x1FC2F0", VA = "0x101FD2F0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x06000D33 RID: 3379 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D33")]
		[Address(RVA = "0x1BFE80", Offset = "0x1BEE80", VA = "0x101BFE80")]
		public Zone()
		{
		}

		// Token: 0x04000CEB RID: 3307
		[Token(Token = "0x4000CEB")]
		[FieldOffset(Offset = "0x8")]
		private Modulator[] modulators;

		// Token: 0x04000CEC RID: 3308
		[Token(Token = "0x4000CEC")]
		[FieldOffset(Offset = "0xC")]
		private Generator[] generators;
	}
}
