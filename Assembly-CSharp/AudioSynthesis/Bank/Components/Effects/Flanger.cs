using System;
using Il2CppDummyDll;

namespace AudioSynthesis.Bank.Components.Effects
{
	// Token: 0x02000278 RID: 632
	[Token(Token = "0x2000278")]
	public class Flanger : IAudioEffect
	{
		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x06000E9D RID: 3741 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000E9E RID: 3742 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001D6")]
		public Lfo Lfo
		{
			[Token(Token = "0x6000E9D")]
			[Address(RVA = "0x1BF240", Offset = "0x1BE240", VA = "0x101BF240")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000E9E")]
			[Address(RVA = "0x1C7F40", Offset = "0x1C6F40", VA = "0x101C7F40")]
			set
			{
			}
		}

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x06000E9F RID: 3743 RVA: 0x00005838 File Offset: 0x00003A38
		// (set) Token: 0x06000EA0 RID: 3744 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001D7")]
		public float FeedBack
		{
			[Token(Token = "0x6000E9F")]
			[Address(RVA = "0x205D90", Offset = "0x204D90", VA = "0x10205D90")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000EA0")]
			[Address(RVA = "0x205DD0", Offset = "0x204DD0", VA = "0x10205DD0")]
			set
			{
			}
		}

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x06000EA1 RID: 3745 RVA: 0x00005850 File Offset: 0x00003A50
		// (set) Token: 0x06000EA2 RID: 3746 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001D8")]
		public float WetMix
		{
			[Token(Token = "0x6000EA1")]
			[Address(RVA = "0x205DA0", Offset = "0x204DA0", VA = "0x10205DA0")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000EA2")]
			[Address(RVA = "0x205DF0", Offset = "0x204DF0", VA = "0x10205DF0")]
			set
			{
			}
		}

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x06000EA3 RID: 3747 RVA: 0x00005868 File Offset: 0x00003A68
		// (set) Token: 0x06000EA4 RID: 3748 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001D9")]
		public float DryMix
		{
			[Token(Token = "0x6000EA3")]
			[Address(RVA = "0x205D80", Offset = "0x204D80", VA = "0x10205D80")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000EA4")]
			[Address(RVA = "0x205DB0", Offset = "0x204DB0", VA = "0x10205DB0")]
			set
			{
			}
		}

		// Token: 0x06000EA5 RID: 3749 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EA5")]
		[Address(RVA = "0x205B80", Offset = "0x204B80", VA = "0x10205B80")]
		public Flanger(int sampleRate, double minDelay, double maxDelay)
		{
		}

		// Token: 0x06000EA6 RID: 3750 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EA6")]
		[Address(RVA = "0x205620", Offset = "0x204620", VA = "0x10205620", Slot = "4")]
		public void ApplyEffect(float[] source)
		{
		}

		// Token: 0x06000EA7 RID: 3751 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EA7")]
		[Address(RVA = "0x2057D0", Offset = "0x2047D0", VA = "0x102057D0", Slot = "5")]
		public void ApplyEffect(float[] source1, float[] source2)
		{
		}

		// Token: 0x06000EA8 RID: 3752 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EA8")]
		[Address(RVA = "0x205AC0", Offset = "0x204AC0", VA = "0x10205AC0", Slot = "6")]
		public void Reset()
		{
		}

		// Token: 0x04000E7B RID: 3707
		[Token(Token = "0x4000E7B")]
		[FieldOffset(Offset = "0x8")]
		private Lfo lfo;

		// Token: 0x04000E7C RID: 3708
		[Token(Token = "0x4000E7C")]
		[FieldOffset(Offset = "0xC")]
		private float fBack;

		// Token: 0x04000E7D RID: 3709
		[Token(Token = "0x4000E7D")]
		[FieldOffset(Offset = "0x10")]
		private float wMix;

		// Token: 0x04000E7E RID: 3710
		[Token(Token = "0x4000E7E")]
		[FieldOffset(Offset = "0x14")]
		private float dMix;

		// Token: 0x04000E7F RID: 3711
		[Token(Token = "0x4000E7F")]
		[FieldOffset(Offset = "0x18")]
		private int baseDelay;

		// Token: 0x04000E80 RID: 3712
		[Token(Token = "0x4000E80")]
		[FieldOffset(Offset = "0x1C")]
		private int minDelay;

		// Token: 0x04000E81 RID: 3713
		[Token(Token = "0x4000E81")]
		[FieldOffset(Offset = "0x20")]
		private float[] inputBuffer1;

		// Token: 0x04000E82 RID: 3714
		[Token(Token = "0x4000E82")]
		[FieldOffset(Offset = "0x24")]
		private float[] outputBuffer1;

		// Token: 0x04000E83 RID: 3715
		[Token(Token = "0x4000E83")]
		[FieldOffset(Offset = "0x28")]
		private int position1;

		// Token: 0x04000E84 RID: 3716
		[Token(Token = "0x4000E84")]
		[FieldOffset(Offset = "0x2C")]
		private float[] inputBuffer2;

		// Token: 0x04000E85 RID: 3717
		[Token(Token = "0x4000E85")]
		[FieldOffset(Offset = "0x30")]
		private float[] outputBuffer2;

		// Token: 0x04000E86 RID: 3718
		[Token(Token = "0x4000E86")]
		[FieldOffset(Offset = "0x34")]
		private int position2;
	}
}
