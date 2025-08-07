using System;
using AudioSynthesis.Bank.Components.Generators;
using AudioSynthesis.Bank.Descriptors;
using Il2CppDummyDll;

namespace AudioSynthesis.Bank.Components
{
	// Token: 0x0200026D RID: 621
	[Token(Token = "0x200026D")]
	public class Lfo
	{
		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x06000E51 RID: 3665 RVA: 0x000055E0 File Offset: 0x000037E0
		[Token(Token = "0x170001C5")]
		public double Frequency
		{
			[Token(Token = "0x6000E51")]
			[Address(RVA = "0x1F8CF0", Offset = "0x1F7CF0", VA = "0x101F8CF0")]
			get
			{
				return 0.0;
			}
		}

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x06000E52 RID: 3666 RVA: 0x000055F8 File Offset: 0x000037F8
		[Token(Token = "0x170001C6")]
		public LfoStateEnum CurrentState
		{
			[Token(Token = "0x6000E52")]
			[Address(RVA = "0x1BF240", Offset = "0x1BE240", VA = "0x101BF240")]
			get
			{
				return LfoStateEnum.Delay;
			}
		}

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x06000E53 RID: 3667 RVA: 0x00005610 File Offset: 0x00003810
		// (set) Token: 0x06000E54 RID: 3668 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001C7")]
		public double Value
		{
			[Token(Token = "0x6000E53")]
			[Address(RVA = "0x1F0100", Offset = "0x1EF100", VA = "0x101F0100")]
			get
			{
				return 0.0;
			}
			[Token(Token = "0x6000E54")]
			[Address(RVA = "0x207510", Offset = "0x206510", VA = "0x10207510")]
			set
			{
			}
		}

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x06000E55 RID: 3669 RVA: 0x00005628 File Offset: 0x00003828
		// (set) Token: 0x06000E56 RID: 3670 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001C8")]
		public double Depth
		{
			[Token(Token = "0x6000E55")]
			[Address(RVA = "0x1F8CE0", Offset = "0x1F7CE0", VA = "0x101F8CE0")]
			get
			{
				return 0.0;
			}
			[Token(Token = "0x6000E56")]
			[Address(RVA = "0x207550", Offset = "0x206550", VA = "0x10207550")]
			set
			{
			}
		}

		// Token: 0x06000E57 RID: 3671 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E57")]
		[Address(RVA = "0x207F00", Offset = "0x206F00", VA = "0x10207F00")]
		public void QuickSetup(int sampleRate, LfoDescriptor lfoInfo)
		{
		}

		// Token: 0x06000E58 RID: 3672 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E58")]
		[Address(RVA = "0x207DD0", Offset = "0x206DD0", VA = "0x10207DD0")]
		public void Increment(int amount)
		{
		}

		// Token: 0x06000E59 RID: 3673 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E59")]
		[Address(RVA = "0x207FB0", Offset = "0x206FB0", VA = "0x10207FB0")]
		public void Reset()
		{
		}

		// Token: 0x06000E5A RID: 3674 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000E5A")]
		[Address(RVA = "0x208000", Offset = "0x207000", VA = "0x10208000", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x06000E5B RID: 3675 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E5B")]
		[Address(RVA = "0x1BFE80", Offset = "0x1BEE80", VA = "0x101BFE80")]
		public Lfo()
		{
		}

		// Token: 0x04000E59 RID: 3673
		[Token(Token = "0x4000E59")]
		[FieldOffset(Offset = "0x8")]
		private LfoStateEnum lfoState;

		// Token: 0x04000E5A RID: 3674
		[Token(Token = "0x4000E5A")]
		[FieldOffset(Offset = "0x10")]
		private double phase;

		// Token: 0x04000E5B RID: 3675
		[Token(Token = "0x4000E5B")]
		[FieldOffset(Offset = "0x18")]
		private double value;

		// Token: 0x04000E5C RID: 3676
		[Token(Token = "0x4000E5C")]
		[FieldOffset(Offset = "0x20")]
		private double increment;

		// Token: 0x04000E5D RID: 3677
		[Token(Token = "0x4000E5D")]
		[FieldOffset(Offset = "0x28")]
		private double frequency;

		// Token: 0x04000E5E RID: 3678
		[Token(Token = "0x4000E5E")]
		[FieldOffset(Offset = "0x30")]
		private double depth;

		// Token: 0x04000E5F RID: 3679
		[Token(Token = "0x4000E5F")]
		[FieldOffset(Offset = "0x38")]
		private int delayTime;

		// Token: 0x04000E60 RID: 3680
		[Token(Token = "0x4000E60")]
		[FieldOffset(Offset = "0x3C")]
		private Generator generator;
	}
}
