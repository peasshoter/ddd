using System;
using System.IO;
using Il2CppDummyDll;

namespace AudioSynthesis.Bank.Descriptors
{
	// Token: 0x0200025E RID: 606
	[Token(Token = "0x200025E")]
	public class EnvelopeDescriptor : IDescriptor
	{
		// Token: 0x06000E15 RID: 3605 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E15")]
		[Address(RVA = "0x203240", Offset = "0x202240", VA = "0x10203240")]
		public EnvelopeDescriptor()
		{
		}

		// Token: 0x06000E16 RID: 3606 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E16")]
		[Address(RVA = "0x202850", Offset = "0x201850", VA = "0x10202850", Slot = "4")]
		public void Read(string[] description)
		{
		}

		// Token: 0x06000E17 RID: 3607 RVA: 0x00005400 File Offset: 0x00003600
		[Token(Token = "0x6000E17")]
		[Address(RVA = "0x202640", Offset = "0x201640", VA = "0x10202640", Slot = "5")]
		public int Read(System.IO.BinaryReader reader)
		{
			return 0;
		}

		// Token: 0x06000E18 RID: 3608 RVA: 0x00005418 File Offset: 0x00003618
		[Token(Token = "0x6000E18")]
		[Address(RVA = "0x202FD0", Offset = "0x201FD0", VA = "0x10202FD0", Slot = "6")]
		public int Write(System.IO.BinaryWriter writer)
		{
			return 0;
		}

		// Token: 0x06000E19 RID: 3609 RVA: 0x00005430 File Offset: 0x00003630
		[Token(Token = "0x6000E19")]
		[Address(RVA = "0x202480", Offset = "0x201480", VA = "0x10202480")]
		private static short GetGraphID(string value)
		{
			return 0;
		}

		// Token: 0x06000E1A RID: 3610 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E1A")]
		[Address(RVA = "0x202230", Offset = "0x201230", VA = "0x10202230")]
		private void ApplyDefault()
		{
		}

		// Token: 0x06000E1B RID: 3611 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E1B")]
		[Address(RVA = "0x2022C0", Offset = "0x2012C0", VA = "0x102022C0")]
		private void CheckValidParameters()
		{
		}

		// Token: 0x04000DEA RID: 3562
		[Token(Token = "0x4000DEA")]
		public const string ID = "envp";

		// Token: 0x04000DEB RID: 3563
		[Token(Token = "0x4000DEB")]
		public const int SIZE = 74;

		// Token: 0x04000DEC RID: 3564
		[Token(Token = "0x4000DEC")]
		[FieldOffset(Offset = "0x8")]
		public float DelayTime;

		// Token: 0x04000DED RID: 3565
		[Token(Token = "0x4000DED")]
		[FieldOffset(Offset = "0xC")]
		public float AttackTime;

		// Token: 0x04000DEE RID: 3566
		[Token(Token = "0x4000DEE")]
		[FieldOffset(Offset = "0x10")]
		public short AttackGraph;

		// Token: 0x04000DEF RID: 3567
		[Token(Token = "0x4000DEF")]
		[FieldOffset(Offset = "0x14")]
		public float HoldTime;

		// Token: 0x04000DF0 RID: 3568
		[Token(Token = "0x4000DF0")]
		[FieldOffset(Offset = "0x18")]
		public float DecayTime;

		// Token: 0x04000DF1 RID: 3569
		[Token(Token = "0x4000DF1")]
		[FieldOffset(Offset = "0x1C")]
		public short DecayGraph;

		// Token: 0x04000DF2 RID: 3570
		[Token(Token = "0x4000DF2")]
		[FieldOffset(Offset = "0x20")]
		public float SustainTime;

		// Token: 0x04000DF3 RID: 3571
		[Token(Token = "0x4000DF3")]
		[FieldOffset(Offset = "0x24")]
		public float ReleaseTime;

		// Token: 0x04000DF4 RID: 3572
		[Token(Token = "0x4000DF4")]
		[FieldOffset(Offset = "0x28")]
		public short ReleaseGraph;

		// Token: 0x04000DF5 RID: 3573
		[Token(Token = "0x4000DF5")]
		[FieldOffset(Offset = "0x2C")]
		public float SustainLevel;

		// Token: 0x04000DF6 RID: 3574
		[Token(Token = "0x4000DF6")]
		[FieldOffset(Offset = "0x30")]
		public float PeakLevel;

		// Token: 0x04000DF7 RID: 3575
		[Token(Token = "0x4000DF7")]
		[FieldOffset(Offset = "0x34")]
		public float StartLevel;

		// Token: 0x04000DF8 RID: 3576
		[Token(Token = "0x4000DF8")]
		[FieldOffset(Offset = "0x38")]
		public float Depth;

		// Token: 0x04000DF9 RID: 3577
		[Token(Token = "0x4000DF9")]
		[FieldOffset(Offset = "0x3C")]
		public float Vel2Delay;

		// Token: 0x04000DFA RID: 3578
		[Token(Token = "0x4000DFA")]
		[FieldOffset(Offset = "0x40")]
		public float Vel2Attack;

		// Token: 0x04000DFB RID: 3579
		[Token(Token = "0x4000DFB")]
		[FieldOffset(Offset = "0x44")]
		public float Vel2Hold;

		// Token: 0x04000DFC RID: 3580
		[Token(Token = "0x4000DFC")]
		[FieldOffset(Offset = "0x48")]
		public float Vel2Decay;

		// Token: 0x04000DFD RID: 3581
		[Token(Token = "0x4000DFD")]
		[FieldOffset(Offset = "0x4C")]
		public float Vel2Sustain;

		// Token: 0x04000DFE RID: 3582
		[Token(Token = "0x4000DFE")]
		[FieldOffset(Offset = "0x50")]
		public float Vel2Release;

		// Token: 0x04000DFF RID: 3583
		[Token(Token = "0x4000DFF")]
		[FieldOffset(Offset = "0x54")]
		public float Vel2Depth;
	}
}
