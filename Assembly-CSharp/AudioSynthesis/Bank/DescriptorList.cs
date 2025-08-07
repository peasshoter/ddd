using System;
using System.Collections.Generic;
using System.IO;
using AudioSynthesis.Bank.Descriptors;
using AudioSynthesis.Sfz;
using Il2CppDummyDll;

namespace AudioSynthesis.Bank
{
	// Token: 0x02000250 RID: 592
	[Token(Token = "0x2000250")]
	public class DescriptorList
	{
		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x06000D9F RID: 3487 RVA: 0x00005130 File Offset: 0x00003330
		[Token(Token = "0x170001A5")]
		public int DescriptorCount
		{
			[Token(Token = "0x6000D9F")]
			[Address(RVA = "0x1EF1D0", Offset = "0x1EE1D0", VA = "0x101EF1D0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000DA0 RID: 3488 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DA0")]
		[Address(RVA = "0x1EE790", Offset = "0x1ED790", VA = "0x101EE790")]
		public DescriptorList()
		{
		}

		// Token: 0x06000DA1 RID: 3489 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DA1")]
		[Address(RVA = "0x1EE840", Offset = "0x1ED840", VA = "0x101EE840")]
		public DescriptorList(System.IO.StreamReader reader)
		{
		}

		// Token: 0x06000DA2 RID: 3490 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DA2")]
		[Address(RVA = "0x1EED50", Offset = "0x1EDD50", VA = "0x101EED50")]
		public DescriptorList(System.IO.BinaryReader reader)
		{
		}

		// Token: 0x06000DA3 RID: 3491 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DA3")]
		[Address(RVA = "0x1EE740", Offset = "0x1ED740", VA = "0x101EE740")]
		public DescriptorList(SfzRegion region)
		{
		}

		// Token: 0x06000DA4 RID: 3492 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000DA4")]
		[Address(RVA = "0x1ECB00", Offset = "0x1EBB00", VA = "0x101ECB00")]
		public CustomDescriptor FindCustomDescriptor(string name)
		{
			return null;
		}

		// Token: 0x06000DA5 RID: 3493 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DA5")]
		[Address(RVA = "0x1EE3E0", Offset = "0x1ED3E0", VA = "0x101EE3E0")]
		public void Write(System.IO.BinaryWriter writer)
		{
		}

		// Token: 0x06000DA6 RID: 3494 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DA6")]
		[Address(RVA = "0x1ECEF0", Offset = "0x1EBEF0", VA = "0x101ECEF0")]
		private void LoadSfzEnvelopes(SfzRegion region)
		{
		}

		// Token: 0x06000DA7 RID: 3495 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DA7")]
		[Address(RVA = "0x1ED7D0", Offset = "0x1EC7D0", VA = "0x101ED7D0")]
		private void LoadSfzFilters(SfzRegion region)
		{
		}

		// Token: 0x06000DA8 RID: 3496 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DA8")]
		[Address(RVA = "0x1EDCC0", Offset = "0x1ECCC0", VA = "0x101EDCC0")]
		private void LoadSfzLfos(SfzRegion region)
		{
		}

		// Token: 0x06000DA9 RID: 3497 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DA9")]
		[Address(RVA = "0x1ED9A0", Offset = "0x1EC9A0", VA = "0x101ED9A0")]
		private void LoadSfzGens(SfzRegion region)
		{
		}

		// Token: 0x06000DAA RID: 3498 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DAA")]
		[Address(RVA = "0x1ECB80", Offset = "0x1EBB80", VA = "0x101ECB80")]
		private void LoadSfzCustom(SfzRegion region)
		{
		}

		// Token: 0x06000DAB RID: 3499 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000DAB")]
		[Address(RVA = "0x1EE000", Offset = "0x1ED000", VA = "0x101EE000")]
		private static string ReadNextTag(System.IO.StreamReader reader, System.Collections.Generic.List<string> descList)
		{
			return null;
		}

		// Token: 0x04000D8B RID: 3467
		[Token(Token = "0x4000D8B")]
		[FieldOffset(Offset = "0x8")]
		public EnvelopeDescriptor[] EnvelopeDescriptions;

		// Token: 0x04000D8C RID: 3468
		[Token(Token = "0x4000D8C")]
		[FieldOffset(Offset = "0xC")]
		public FilterDescriptor[] FilterDescriptions;

		// Token: 0x04000D8D RID: 3469
		[Token(Token = "0x4000D8D")]
		[FieldOffset(Offset = "0x10")]
		public LfoDescriptor[] LfoDescriptions;

		// Token: 0x04000D8E RID: 3470
		[Token(Token = "0x4000D8E")]
		[FieldOffset(Offset = "0x14")]
		public GeneratorDescriptor[] GenDescriptions;

		// Token: 0x04000D8F RID: 3471
		[Token(Token = "0x4000D8F")]
		[FieldOffset(Offset = "0x18")]
		public CustomDescriptor[] CustomDescriptions;
	}
}
