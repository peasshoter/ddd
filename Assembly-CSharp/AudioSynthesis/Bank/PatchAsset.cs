using System;
using AudioSynthesis.Bank.Patches;
using Il2CppDummyDll;

namespace AudioSynthesis.Bank
{
	// Token: 0x02000251 RID: 593
	[Token(Token = "0x2000251")]
	public class PatchAsset
	{
		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x06000DAC RID: 3500 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170001A6")]
		public string Name
		{
			[Token(Token = "0x6000DAC")]
			[Address(RVA = "0x1BF240", Offset = "0x1BE240", VA = "0x101BF240")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x06000DAD RID: 3501 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170001A7")]
		public Patch Patch
		{
			[Token(Token = "0x6000DAD")]
			[Address(RVA = "0x1D0AB0", Offset = "0x1CFAB0", VA = "0x101D0AB0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000DAE RID: 3502 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DAE")]
		[Address(RVA = "0x1F52A0", Offset = "0x1F42A0", VA = "0x101F52A0")]
		public PatchAsset(string name, Patch patch)
		{
		}

		// Token: 0x06000DAF RID: 3503 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000DAF")]
		[Address(RVA = "0x1F5250", Offset = "0x1F4250", VA = "0x101F5250", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x04000D90 RID: 3472
		[Token(Token = "0x4000D90")]
		[FieldOffset(Offset = "0x8")]
		private string assetName;

		// Token: 0x04000D91 RID: 3473
		[Token(Token = "0x4000D91")]
		[FieldOffset(Offset = "0xC")]
		private Patch patch;
	}
}
