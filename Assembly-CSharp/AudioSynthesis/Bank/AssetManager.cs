using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace AudioSynthesis.Bank
{
	// Token: 0x0200024F RID: 591
	[Token(Token = "0x200024F")]
	public class AssetManager
	{
		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x06000D9A RID: 3482 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170001A3")]
		public System.Collections.Generic.List<PatchAsset> PatchAssetList
		{
			[Token(Token = "0x6000D9A")]
			[Address(RVA = "0x1BF240", Offset = "0x1BE240", VA = "0x101BF240")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x06000D9B RID: 3483 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170001A4")]
		public System.Collections.Generic.List<SampleDataAsset> SampleAssetList
		{
			[Token(Token = "0x6000D9B")]
			[Address(RVA = "0x1D0AB0", Offset = "0x1CFAB0", VA = "0x101D0AB0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000D9C RID: 3484 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D9C")]
		[Address(RVA = "0x1EC440", Offset = "0x1EB440", VA = "0x101EC440")]
		public AssetManager()
		{
		}

		// Token: 0x06000D9D RID: 3485 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000D9D")]
		[Address(RVA = "0x1EC2E0", Offset = "0x1EB2E0", VA = "0x101EC2E0")]
		public PatchAsset FindPatch(string name)
		{
			return null;
		}

		// Token: 0x06000D9E RID: 3486 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000D9E")]
		[Address(RVA = "0x1EC390", Offset = "0x1EB390", VA = "0x101EC390")]
		public SampleDataAsset FindSample(string name)
		{
			return null;
		}

		// Token: 0x04000D89 RID: 3465
		[Token(Token = "0x4000D89")]
		[FieldOffset(Offset = "0x8")]
		private System.Collections.Generic.List<PatchAsset> patchAssets;

		// Token: 0x04000D8A RID: 3466
		[Token(Token = "0x4000D8A")]
		[FieldOffset(Offset = "0xC")]
		private System.Collections.Generic.List<SampleDataAsset> sampleAssets;
	}
}
