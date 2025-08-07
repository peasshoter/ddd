using System;
using AudioSynthesis.Bank.Descriptors;
using Il2CppDummyDll;

namespace AudioSynthesis.Bank.Components
{
	// Token: 0x0200026C RID: 620
	[Token(Token = "0x200026C")]
	public class Filter
	{
		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x06000E41 RID: 3649 RVA: 0x00005550 File Offset: 0x00003750
		[Token(Token = "0x170001C0")]
		public FilterTypeEnum FilterMethod
		{
			[Token(Token = "0x6000E41")]
			[Address(RVA = "0x1BF240", Offset = "0x1BE240", VA = "0x101BF240")]
			get
			{
				return FilterTypeEnum.None;
			}
		}

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x06000E42 RID: 3650 RVA: 0x00005568 File Offset: 0x00003768
		// (set) Token: 0x06000E43 RID: 3651 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001C1")]
		public double Cutoff
		{
			[Token(Token = "0x6000E42")]
			[Address(RVA = "0x1F8CF0", Offset = "0x1F7CF0", VA = "0x101F8CF0")]
			get
			{
				return 0.0;
			}
			[Token(Token = "0x6000E43")]
			[Address(RVA = "0x2055C0", Offset = "0x2045C0", VA = "0x102055C0")]
			set
			{
			}
		}

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x06000E44 RID: 3652 RVA: 0x00005580 File Offset: 0x00003780
		// (set) Token: 0x06000E45 RID: 3653 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001C2")]
		public double Resonance
		{
			[Token(Token = "0x6000E44")]
			[Address(RVA = "0x1F8CE0", Offset = "0x1F7CE0", VA = "0x101F8CE0")]
			get
			{
				return 0.0;
			}
			[Token(Token = "0x6000E45")]
			[Address(RVA = "0x2055F0", Offset = "0x2045F0", VA = "0x102055F0")]
			set
			{
			}
		}

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x06000E46 RID: 3654 RVA: 0x00005598 File Offset: 0x00003798
		[Token(Token = "0x170001C3")]
		public bool CoeffNeedsUpdating
		{
			[Token(Token = "0x6000E46")]
			[Address(RVA = "0x2055A0", Offset = "0x2045A0", VA = "0x102055A0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x06000E47 RID: 3655 RVA: 0x000055B0 File Offset: 0x000037B0
		[Token(Token = "0x170001C4")]
		public bool Enabled
		{
			[Token(Token = "0x6000E47")]
			[Address(RVA = "0x2055B0", Offset = "0x2045B0", VA = "0x102055B0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000E48 RID: 3656 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E48")]
		[Address(RVA = "0x204FA0", Offset = "0x203FA0", VA = "0x10204FA0")]
		public void Disable()
		{
		}

		// Token: 0x06000E49 RID: 3657 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E49")]
		[Address(RVA = "0x205300", Offset = "0x204300", VA = "0x10205300")]
		public void QuickSetup(int sampleRate, int note, float velocity, FilterDescriptor filterInfo)
		{
		}

		// Token: 0x06000E4A RID: 3658 RVA: 0x000055C8 File Offset: 0x000037C8
		[Token(Token = "0x6000E4A")]
		[Address(RVA = "0x204E10", Offset = "0x203E10", VA = "0x10204E10")]
		public float ApplyFilter(float sample)
		{
			return 0f;
		}

		// Token: 0x06000E4B RID: 3659 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E4B")]
		[Address(RVA = "0x204EB0", Offset = "0x203EB0", VA = "0x10204EB0")]
		public void ApplyFilter(float[] data)
		{
		}

		// Token: 0x06000E4C RID: 3660 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E4C")]
		[Address(RVA = "0x204BD0", Offset = "0x203BD0", VA = "0x10204BD0")]
		public void ApplyFilterInterp(float[] data, int sampleRate)
		{
		}

		// Token: 0x06000E4D RID: 3661 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E4D")]
		[Address(RVA = "0x205520", Offset = "0x204520", VA = "0x10205520")]
		public void UpdateCoeff(int sampleRate)
		{
		}

		// Token: 0x06000E4E RID: 3662 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000E4E")]
		[Address(RVA = "0x205460", Offset = "0x204460", VA = "0x10205460", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x06000E4F RID: 3663 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000E4F")]
		[Address(RVA = "0x204FB0", Offset = "0x203FB0", VA = "0x10204FB0")]
		private float[] GenerateFilterCoeff(double fc, double q)
		{
			return null;
		}

		// Token: 0x06000E50 RID: 3664 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E50")]
		[Address(RVA = "0x1BFE80", Offset = "0x1BEE80", VA = "0x101BFE80")]
		public Filter()
		{
		}

		// Token: 0x04000E4E RID: 3662
		[Token(Token = "0x4000E4E")]
		[FieldOffset(Offset = "0x8")]
		private FilterTypeEnum filterType;

		// Token: 0x04000E4F RID: 3663
		[Token(Token = "0x4000E4F")]
		[FieldOffset(Offset = "0xC")]
		private float a1;

		// Token: 0x04000E50 RID: 3664
		[Token(Token = "0x4000E50")]
		[FieldOffset(Offset = "0x10")]
		private float a2;

		// Token: 0x04000E51 RID: 3665
		[Token(Token = "0x4000E51")]
		[FieldOffset(Offset = "0x14")]
		private float b1;

		// Token: 0x04000E52 RID: 3666
		[Token(Token = "0x4000E52")]
		[FieldOffset(Offset = "0x18")]
		private float b2;

		// Token: 0x04000E53 RID: 3667
		[Token(Token = "0x4000E53")]
		[FieldOffset(Offset = "0x1C")]
		private float m1;

		// Token: 0x04000E54 RID: 3668
		[Token(Token = "0x4000E54")]
		[FieldOffset(Offset = "0x20")]
		private float m2;

		// Token: 0x04000E55 RID: 3669
		[Token(Token = "0x4000E55")]
		[FieldOffset(Offset = "0x24")]
		private float m3;

		// Token: 0x04000E56 RID: 3670
		[Token(Token = "0x4000E56")]
		[FieldOffset(Offset = "0x28")]
		private double cutOff;

		// Token: 0x04000E57 RID: 3671
		[Token(Token = "0x4000E57")]
		[FieldOffset(Offset = "0x30")]
		private double resonance;

		// Token: 0x04000E58 RID: 3672
		[Token(Token = "0x4000E58")]
		[FieldOffset(Offset = "0x38")]
		private bool coeffUpdateRequired;
	}
}
