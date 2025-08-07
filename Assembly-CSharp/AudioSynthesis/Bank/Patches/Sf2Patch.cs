using System;
using AudioSynthesis.Bank.Components.Generators;
using AudioSynthesis.Bank.Descriptors;
using AudioSynthesis.Sf2;
using AudioSynthesis.Synthesis;
using Il2CppDummyDll;

namespace AudioSynthesis.Bank.Patches
{
	// Token: 0x0200025B RID: 603
	[Token(Token = "0x200025B")]
	public class Sf2Patch : Patch
	{
		// Token: 0x06000DFD RID: 3581 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DFD")]
		[Address(RVA = "0x1ECAD0", Offset = "0x1EBAD0", VA = "0x101ECAD0")]
		public Sf2Patch(string name)
		{
		}

		// Token: 0x06000DFE RID: 3582 RVA: 0x00005370 File Offset: 0x00003570
		[Token(Token = "0x6000DFE")]
		[Address(RVA = "0x1FAA20", Offset = "0x1F9A20", VA = "0x101FAA20", Slot = "5")]
		public override bool Start(VoiceParameters voiceparams)
		{
			return default(bool);
		}

		// Token: 0x06000DFF RID: 3583 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DFF")]
		[Address(RVA = "0x1FADB0", Offset = "0x1F9DB0", VA = "0x101FADB0", Slot = "6")]
		public override void Stop(VoiceParameters voiceparams)
		{
		}

		// Token: 0x06000E00 RID: 3584 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E00")]
		[Address(RVA = "0x1FA4A0", Offset = "0x1F94A0", VA = "0x101FA4A0", Slot = "4")]
		public override void Process(VoiceParameters voiceparams, int startIndex, int endIndex)
		{
		}

		// Token: 0x06000E01 RID: 3585 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E01")]
		[Address(RVA = "0x1FA0A0", Offset = "0x1F90A0", VA = "0x101FA0A0", Slot = "7")]
		public override void Load(DescriptorList description, AssetManager assets)
		{
		}

		// Token: 0x06000E02 RID: 3586 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E02")]
		[Address(RVA = "0x1FA0F0", Offset = "0x1F90F0", VA = "0x101FA0F0")]
		public void Load(Sf2Region region, AssetManager assets)
		{
		}

		// Token: 0x06000E03 RID: 3587 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E03")]
		[Address(RVA = "0x1F9A70", Offset = "0x1F8A70", VA = "0x101F9A70")]
		private void LoadGen(Sf2Region region, AssetManager assets)
		{
		}

		// Token: 0x06000E04 RID: 3588 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E04")]
		[Address(RVA = "0x1F9190", Offset = "0x1F8190", VA = "0x101F9190")]
		private void LoadEnvelopes(Sf2Region region)
		{
		}

		// Token: 0x06000E05 RID: 3589 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E05")]
		[Address(RVA = "0x1F9E10", Offset = "0x1F8E10", VA = "0x101F9E10")]
		private void LoadLfos(Sf2Region region)
		{
		}

		// Token: 0x06000E06 RID: 3590 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E06")]
		[Address(RVA = "0x1F9950", Offset = "0x1F8950", VA = "0x101F9950")]
		private void LoadFilter(Sf2Region region)
		{
		}

		// Token: 0x06000E07 RID: 3591 RVA: 0x00005388 File Offset: 0x00003588
		[Token(Token = "0x6000E07")]
		[Address(RVA = "0x1F8FF0", Offset = "0x1F7FF0", VA = "0x101F8FF0")]
		private static double CalculateModulator(SourceTypeEnum s, TransformEnum t, DirectionEnum d, PolarityEnum p, int value, int min, int max)
		{
			return 0.0;
		}

		// Token: 0x04000DC4 RID: 3524
		[Token(Token = "0x4000DC4")]
		[FieldOffset(Offset = "0x14")]
		private int iniFilterFc;

		// Token: 0x04000DC5 RID: 3525
		[Token(Token = "0x4000DC5")]
		[FieldOffset(Offset = "0x18")]
		private double filterQ;

		// Token: 0x04000DC6 RID: 3526
		[Token(Token = "0x4000DC6")]
		[FieldOffset(Offset = "0x20")]
		private float initialAttn;

		// Token: 0x04000DC7 RID: 3527
		[Token(Token = "0x4000DC7")]
		[FieldOffset(Offset = "0x24")]
		private short keyOverride;

		// Token: 0x04000DC8 RID: 3528
		[Token(Token = "0x4000DC8")]
		[FieldOffset(Offset = "0x26")]
		private short velOverride;

		// Token: 0x04000DC9 RID: 3529
		[Token(Token = "0x4000DC9")]
		[FieldOffset(Offset = "0x28")]
		private short keynumToModEnvHold;

		// Token: 0x04000DCA RID: 3530
		[Token(Token = "0x4000DCA")]
		[FieldOffset(Offset = "0x2A")]
		private short keynumToModEnvDecay;

		// Token: 0x04000DCB RID: 3531
		[Token(Token = "0x4000DCB")]
		[FieldOffset(Offset = "0x2C")]
		private short keynumToVolEnvHold;

		// Token: 0x04000DCC RID: 3532
		[Token(Token = "0x4000DCC")]
		[FieldOffset(Offset = "0x2E")]
		private short keynumToVolEnvDecay;

		// Token: 0x04000DCD RID: 3533
		[Token(Token = "0x4000DCD")]
		[FieldOffset(Offset = "0x30")]
		private PanComponent pan;

		// Token: 0x04000DCE RID: 3534
		[Token(Token = "0x4000DCE")]
		[FieldOffset(Offset = "0x38")]
		private short modLfoToPitch;

		// Token: 0x04000DCF RID: 3535
		[Token(Token = "0x4000DCF")]
		[FieldOffset(Offset = "0x3A")]
		private short vibLfoToPitch;

		// Token: 0x04000DD0 RID: 3536
		[Token(Token = "0x4000DD0")]
		[FieldOffset(Offset = "0x3C")]
		private short modEnvToPitch;

		// Token: 0x04000DD1 RID: 3537
		[Token(Token = "0x4000DD1")]
		[FieldOffset(Offset = "0x3E")]
		private short modLfoToFilterFc;

		// Token: 0x04000DD2 RID: 3538
		[Token(Token = "0x4000DD2")]
		[FieldOffset(Offset = "0x40")]
		private short modEnvToFilterFc;

		// Token: 0x04000DD3 RID: 3539
		[Token(Token = "0x4000DD3")]
		[FieldOffset(Offset = "0x44")]
		private float modLfoToVolume;

		// Token: 0x04000DD4 RID: 3540
		[Token(Token = "0x4000DD4")]
		[FieldOffset(Offset = "0x48")]
		private AudioSynthesis.Bank.Components.Generators.Generator gen;

		// Token: 0x04000DD5 RID: 3541
		[Token(Token = "0x4000DD5")]
		[FieldOffset(Offset = "0x4C")]
		private EnvelopeDescriptor mod_env;

		// Token: 0x04000DD6 RID: 3542
		[Token(Token = "0x4000DD6")]
		[FieldOffset(Offset = "0x50")]
		private EnvelopeDescriptor vel_env;

		// Token: 0x04000DD7 RID: 3543
		[Token(Token = "0x4000DD7")]
		[FieldOffset(Offset = "0x54")]
		private LfoDescriptor mod_lfo;

		// Token: 0x04000DD8 RID: 3544
		[Token(Token = "0x4000DD8")]
		[FieldOffset(Offset = "0x58")]
		private LfoDescriptor vib_lfo;

		// Token: 0x04000DD9 RID: 3545
		[Token(Token = "0x4000DD9")]
		[FieldOffset(Offset = "0x5C")]
		private FilterDescriptor fltr;
	}
}
