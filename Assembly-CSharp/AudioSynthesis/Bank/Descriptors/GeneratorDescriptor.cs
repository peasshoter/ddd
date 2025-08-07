using System;
using System.IO;
using AudioSynthesis.Bank.Components;
using AudioSynthesis.Bank.Components.Generators;
using Il2CppDummyDll;

namespace AudioSynthesis.Bank.Descriptors
{
	// Token: 0x02000260 RID: 608
	[Token(Token = "0x2000260")]
	public class GeneratorDescriptor : IDescriptor
	{
		// Token: 0x06000E23 RID: 3619 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E23")]
		[Address(RVA = "0x206990", Offset = "0x205990", VA = "0x10206990")]
		public GeneratorDescriptor()
		{
		}

		// Token: 0x06000E24 RID: 3620 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E24")]
		[Address(RVA = "0x205FD0", Offset = "0x204FD0", VA = "0x10205FD0", Slot = "4")]
		public void Read(string[] description)
		{
		}

		// Token: 0x06000E25 RID: 3621 RVA: 0x00005490 File Offset: 0x00003690
		[Token(Token = "0x6000E25")]
		[Address(RVA = "0x205E80", Offset = "0x204E80", VA = "0x10205E80", Slot = "5")]
		public int Read(System.IO.BinaryReader reader)
		{
			return 0;
		}

		// Token: 0x06000E26 RID: 3622 RVA: 0x000054A8 File Offset: 0x000036A8
		[Token(Token = "0x6000E26")]
		[Address(RVA = "0x206810", Offset = "0x205810", VA = "0x10206810", Slot = "6")]
		public int Write(System.IO.BinaryWriter writer)
		{
			return 0;
		}

		// Token: 0x06000E27 RID: 3623 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000E27")]
		[Address(RVA = "0x206520", Offset = "0x205520", VA = "0x10206520")]
		public Generator ToGenerator(AssetManager assets)
		{
			return null;
		}

		// Token: 0x06000E28 RID: 3624 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E28")]
		[Address(RVA = "0x205E10", Offset = "0x204E10", VA = "0x10205E10")]
		private void ApplyDefault()
		{
		}

		// Token: 0x04000E08 RID: 3592
		[Token(Token = "0x4000E08")]
		public const string ID = "gen ";

		// Token: 0x04000E09 RID: 3593
		[Token(Token = "0x4000E09")]
		public const int SIZE = 80;

		// Token: 0x04000E0A RID: 3594
		[Token(Token = "0x4000E0A")]
		[FieldOffset(Offset = "0x8")]
		public LoopModeEnum LoopMethod;

		// Token: 0x04000E0B RID: 3595
		[Token(Token = "0x4000E0B")]
		[FieldOffset(Offset = "0xC")]
		public WaveformEnum SamplerType;

		// Token: 0x04000E0C RID: 3596
		[Token(Token = "0x4000E0C")]
		[FieldOffset(Offset = "0x10")]
		public string AssetName;

		// Token: 0x04000E0D RID: 3597
		[Token(Token = "0x4000E0D")]
		[FieldOffset(Offset = "0x18")]
		public double EndPhase;

		// Token: 0x04000E0E RID: 3598
		[Token(Token = "0x4000E0E")]
		[FieldOffset(Offset = "0x20")]
		public double StartPhase;

		// Token: 0x04000E0F RID: 3599
		[Token(Token = "0x4000E0F")]
		[FieldOffset(Offset = "0x28")]
		public double LoopEndPhase;

		// Token: 0x04000E10 RID: 3600
		[Token(Token = "0x4000E10")]
		[FieldOffset(Offset = "0x30")]
		public double LoopStartPhase;

		// Token: 0x04000E11 RID: 3601
		[Token(Token = "0x4000E11")]
		[FieldOffset(Offset = "0x38")]
		public double Offset;

		// Token: 0x04000E12 RID: 3602
		[Token(Token = "0x4000E12")]
		[FieldOffset(Offset = "0x40")]
		public double Period;

		// Token: 0x04000E13 RID: 3603
		[Token(Token = "0x4000E13")]
		[FieldOffset(Offset = "0x48")]
		public short Rootkey;

		// Token: 0x04000E14 RID: 3604
		[Token(Token = "0x4000E14")]
		[FieldOffset(Offset = "0x4A")]
		public short KeyTrack;

		// Token: 0x04000E15 RID: 3605
		[Token(Token = "0x4000E15")]
		[FieldOffset(Offset = "0x4C")]
		public short VelTrack;

		// Token: 0x04000E16 RID: 3606
		[Token(Token = "0x4000E16")]
		[FieldOffset(Offset = "0x4E")]
		public short Tune;
	}
}
