using System;
using AudioSynthesis.Bank.Components.Generators;
using AudioSynthesis.Bank.Descriptors;
using AudioSynthesis.Synthesis;
using Il2CppDummyDll;

namespace AudioSynthesis.Bank.Patches
{
	// Token: 0x0200025C RID: 604
	[Token(Token = "0x200025C")]
	public class SfzPatch : Patch
	{
		// Token: 0x06000E08 RID: 3592 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E08")]
		[Address(RVA = "0x20A7B0", Offset = "0x2097B0", VA = "0x1020A7B0")]
		public SfzPatch(string name)
		{
		}

		// Token: 0x06000E09 RID: 3593 RVA: 0x000053A0 File Offset: 0x000035A0
		[Token(Token = "0x6000E09")]
		[Address(RVA = "0x209E60", Offset = "0x208E60", VA = "0x10209E60", Slot = "5")]
		public override bool Start(VoiceParameters voiceparams)
		{
			return default(bool);
		}

		// Token: 0x06000E0A RID: 3594 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E0A")]
		[Address(RVA = "0x20A6C0", Offset = "0x2096C0", VA = "0x1020A6C0", Slot = "6")]
		public override void Stop(VoiceParameters voiceparams)
		{
		}

		// Token: 0x06000E0B RID: 3595 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E0B")]
		[Address(RVA = "0x209830", Offset = "0x208830", VA = "0x10209830", Slot = "4")]
		public override void Process(VoiceParameters voiceparams, int startIndex, int endIndex)
		{
		}

		// Token: 0x06000E0C RID: 3596 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E0C")]
		[Address(RVA = "0x2094A0", Offset = "0x2084A0", VA = "0x102094A0", Slot = "7")]
		public override void Load(DescriptorList description, AssetManager assets)
		{
		}

		// Token: 0x04000DDA RID: 3546
		[Token(Token = "0x4000DDA")]
		[FieldOffset(Offset = "0x14")]
		private float sfzVolume;

		// Token: 0x04000DDB RID: 3547
		[Token(Token = "0x4000DDB")]
		[FieldOffset(Offset = "0x18")]
		private float ampKeyTrack;

		// Token: 0x04000DDC RID: 3548
		[Token(Token = "0x4000DDC")]
		[FieldOffset(Offset = "0x1C")]
		private float ampVelTrack;

		// Token: 0x04000DDD RID: 3549
		[Token(Token = "0x4000DDD")]
		[FieldOffset(Offset = "0x20")]
		private PanComponent sfzPan;

		// Token: 0x04000DDE RID: 3550
		[Token(Token = "0x4000DDE")]
		[FieldOffset(Offset = "0x28")]
		private short ampRootKey;

		// Token: 0x04000DDF RID: 3551
		[Token(Token = "0x4000DDF")]
		[FieldOffset(Offset = "0x2C")]
		private Generator gen;

		// Token: 0x04000DE0 RID: 3552
		[Token(Token = "0x4000DE0")]
		[FieldOffset(Offset = "0x30")]
		private EnvelopeDescriptor ptch_env;

		// Token: 0x04000DE1 RID: 3553
		[Token(Token = "0x4000DE1")]
		[FieldOffset(Offset = "0x34")]
		private EnvelopeDescriptor fltr_env;

		// Token: 0x04000DE2 RID: 3554
		[Token(Token = "0x4000DE2")]
		[FieldOffset(Offset = "0x38")]
		private EnvelopeDescriptor amp_env;

		// Token: 0x04000DE3 RID: 3555
		[Token(Token = "0x4000DE3")]
		[FieldOffset(Offset = "0x3C")]
		private LfoDescriptor ptch_lfo;

		// Token: 0x04000DE4 RID: 3556
		[Token(Token = "0x4000DE4")]
		[FieldOffset(Offset = "0x40")]
		private LfoDescriptor fltr_lfo;

		// Token: 0x04000DE5 RID: 3557
		[Token(Token = "0x4000DE5")]
		[FieldOffset(Offset = "0x44")]
		private LfoDescriptor amp_lfo;

		// Token: 0x04000DE6 RID: 3558
		[Token(Token = "0x4000DE6")]
		[FieldOffset(Offset = "0x48")]
		private FilterDescriptor fltr;
	}
}
