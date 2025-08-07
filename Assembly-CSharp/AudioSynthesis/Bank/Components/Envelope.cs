using System;
using AudioSynthesis.Bank.Descriptors;
using Il2CppDummyDll;

namespace AudioSynthesis.Bank.Components
{
	// Token: 0x0200026A RID: 618
	[Token(Token = "0x200026A")]
	public class Envelope
	{
		// Token: 0x170001BD RID: 445
		// (get) Token: 0x06000E34 RID: 3636 RVA: 0x00005508 File Offset: 0x00003708
		// (set) Token: 0x06000E35 RID: 3637 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001BD")]
		public float Value
		{
			[Token(Token = "0x6000E34")]
			[Address(RVA = "0x204520", Offset = "0x203520", VA = "0x10204520")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000E35")]
			[Address(RVA = "0x204550", Offset = "0x203550", VA = "0x10204550")]
			set
			{
			}
		}

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x06000E36 RID: 3638 RVA: 0x00005520 File Offset: 0x00003720
		[Token(Token = "0x170001BE")]
		public EnvelopeStateEnum CurrentState
		{
			[Token(Token = "0x6000E36")]
			[Address(RVA = "0x1BF240", Offset = "0x1BE240", VA = "0x101BF240")]
			get
			{
				return EnvelopeStateEnum.Delay;
			}
		}

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x06000E37 RID: 3639 RVA: 0x00005538 File Offset: 0x00003738
		// (set) Token: 0x06000E38 RID: 3640 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001BF")]
		public float Depth
		{
			[Token(Token = "0x6000E37")]
			[Address(RVA = "0x204510", Offset = "0x203510", VA = "0x10204510")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000E38")]
			[Address(RVA = "0x204530", Offset = "0x203530", VA = "0x10204530")]
			set
			{
			}
		}

		// Token: 0x06000E39 RID: 3641 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E39")]
		[Address(RVA = "0x204320", Offset = "0x203320", VA = "0x10204320")]
		public Envelope()
		{
		}

		// Token: 0x06000E3A RID: 3642 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E3A")]
		[Address(RVA = "0x203B00", Offset = "0x202B00", VA = "0x10203B00")]
		public void QuickSetup(int sampleRate, float velocity, EnvelopeDescriptor envelopeInfo)
		{
		}

		// Token: 0x06000E3B RID: 3643 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E3B")]
		[Address(RVA = "0x2033C0", Offset = "0x2023C0", VA = "0x102033C0")]
		public void QuickSetupSf2(int sampleRate, int note, short keyNumToHold, short keyNumToDecay, bool isVolumeEnvelope, EnvelopeDescriptor envelopeInfo)
		{
		}

		// Token: 0x06000E3C RID: 3644 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E3C")]
		[Address(RVA = "0x2032A0", Offset = "0x2022A0", VA = "0x102032A0")]
		public void Increment(int samples)
		{
		}

		// Token: 0x06000E3D RID: 3645 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E3D")]
		[Address(RVA = "0x2041C0", Offset = "0x2031C0", VA = "0x102041C0")]
		public void Release(float lowerLimit)
		{
		}

		// Token: 0x06000E3E RID: 3646 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E3E")]
		[Address(RVA = "0x204130", Offset = "0x203130", VA = "0x10204130")]
		public void ReleaseSf2VolumeEnvelope()
		{
		}

		// Token: 0x06000E3F RID: 3647 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000E3F")]
		[Address(RVA = "0x204240", Offset = "0x203240", VA = "0x10204240", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x04000E43 RID: 3651
		[Token(Token = "0x4000E43")]
		[FieldOffset(Offset = "0x8")]
		private EnvelopeStateEnum envState;

		// Token: 0x04000E44 RID: 3652
		[Token(Token = "0x4000E44")]
		[FieldOffset(Offset = "0xC")]
		private Envelope.EnvelopeStage[] stages;

		// Token: 0x04000E45 RID: 3653
		[Token(Token = "0x4000E45")]
		[FieldOffset(Offset = "0x10")]
		private Envelope.EnvelopeStage stage;

		// Token: 0x04000E46 RID: 3654
		[Token(Token = "0x4000E46")]
		[FieldOffset(Offset = "0x14")]
		private int index;

		// Token: 0x04000E47 RID: 3655
		[Token(Token = "0x4000E47")]
		[FieldOffset(Offset = "0x18")]
		private float value;

		// Token: 0x04000E48 RID: 3656
		[Token(Token = "0x4000E48")]
		[FieldOffset(Offset = "0x1C")]
		private float depth;

		// Token: 0x0200026B RID: 619
		[Token(Token = "0x200026B")]
		private class EnvelopeStage
		{
			// Token: 0x06000E40 RID: 3648 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000E40")]
			[Address(RVA = "0x203260", Offset = "0x202260", VA = "0x10203260")]
			public EnvelopeStage()
			{
			}

			// Token: 0x04000E49 RID: 3657
			[Token(Token = "0x4000E49")]
			[FieldOffset(Offset = "0x8")]
			public int time;

			// Token: 0x04000E4A RID: 3658
			[Token(Token = "0x4000E4A")]
			[FieldOffset(Offset = "0xC")]
			public float[] graph;

			// Token: 0x04000E4B RID: 3659
			[Token(Token = "0x4000E4B")]
			[FieldOffset(Offset = "0x10")]
			public float scale;

			// Token: 0x04000E4C RID: 3660
			[Token(Token = "0x4000E4C")]
			[FieldOffset(Offset = "0x14")]
			public float offset;

			// Token: 0x04000E4D RID: 3661
			[Token(Token = "0x4000E4D")]
			[FieldOffset(Offset = "0x18")]
			public bool reverse;
		}
	}
}
