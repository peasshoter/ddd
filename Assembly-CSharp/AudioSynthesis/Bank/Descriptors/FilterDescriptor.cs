using System;
using System.IO;
using AudioSynthesis.Bank.Components;
using Il2CppDummyDll;

namespace AudioSynthesis.Bank.Descriptors
{
	// Token: 0x0200025F RID: 607
	[Token(Token = "0x200025F")]
	public class FilterDescriptor : IDescriptor
	{
		// Token: 0x06000E1C RID: 3612 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E1C")]
		[Address(RVA = "0x204B90", Offset = "0x203B90", VA = "0x10204B90")]
		public FilterDescriptor()
		{
		}

		// Token: 0x06000E1D RID: 3613 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E1D")]
		[Address(RVA = "0x204810", Offset = "0x203810", VA = "0x10204810", Slot = "4")]
		public void Read(string[] description)
		{
		}

		// Token: 0x06000E1E RID: 3614 RVA: 0x00005448 File Offset: 0x00003648
		[Token(Token = "0x6000E1E")]
		[Address(RVA = "0x204750", Offset = "0x203750", VA = "0x10204750", Slot = "5")]
		public int Read(System.IO.BinaryReader reader)
		{
			return 0;
		}

		// Token: 0x06000E1F RID: 3615 RVA: 0x00005460 File Offset: 0x00003660
		[Token(Token = "0x6000E1F")]
		[Address(RVA = "0x204AD0", Offset = "0x203AD0", VA = "0x10204AD0", Slot = "6")]
		public int Write(System.IO.BinaryWriter writer)
		{
			return 0;
		}

		// Token: 0x06000E20 RID: 3616 RVA: 0x00005478 File Offset: 0x00003678
		[Token(Token = "0x6000E20")]
		[Address(RVA = "0x204610", Offset = "0x203610", VA = "0x10204610")]
		private static FilterTypeEnum GetFilterType(string value)
		{
			return FilterTypeEnum.None;
		}

		// Token: 0x06000E21 RID: 3617 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E21")]
		[Address(RVA = "0x204570", Offset = "0x203570", VA = "0x10204570")]
		private void ApplyDefault()
		{
		}

		// Token: 0x06000E22 RID: 3618 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E22")]
		[Address(RVA = "0x2045A0", Offset = "0x2035A0", VA = "0x102045A0")]
		private void CheckValidParameters()
		{
		}

		// Token: 0x04000E00 RID: 3584
		[Token(Token = "0x4000E00")]
		public const string ID = "fltr";

		// Token: 0x04000E01 RID: 3585
		[Token(Token = "0x4000E01")]
		public const int SIZE = 16;

		// Token: 0x04000E02 RID: 3586
		[Token(Token = "0x4000E02")]
		[FieldOffset(Offset = "0x8")]
		public FilterTypeEnum FilterMethod;

		// Token: 0x04000E03 RID: 3587
		[Token(Token = "0x4000E03")]
		[FieldOffset(Offset = "0xC")]
		public float CutOff;

		// Token: 0x04000E04 RID: 3588
		[Token(Token = "0x4000E04")]
		[FieldOffset(Offset = "0x10")]
		public float Resonance;

		// Token: 0x04000E05 RID: 3589
		[Token(Token = "0x4000E05")]
		[FieldOffset(Offset = "0x14")]
		public short RootKey;

		// Token: 0x04000E06 RID: 3590
		[Token(Token = "0x4000E06")]
		[FieldOffset(Offset = "0x16")]
		public short KeyTrack;

		// Token: 0x04000E07 RID: 3591
		[Token(Token = "0x4000E07")]
		[FieldOffset(Offset = "0x18")]
		public short VelTrack;
	}
}
