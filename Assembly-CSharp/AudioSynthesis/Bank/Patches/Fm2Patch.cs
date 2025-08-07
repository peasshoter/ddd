using System;
using AudioSynthesis.Bank.Components.Generators;
using AudioSynthesis.Bank.Descriptors;
using AudioSynthesis.Synthesis;
using Il2CppDummyDll;

namespace AudioSynthesis.Bank.Patches
{
	// Token: 0x02000255 RID: 597
	[Token(Token = "0x2000255")]
	public class Fm2Patch : Patch
	{
		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x06000DD8 RID: 3544 RVA: 0x00005238 File Offset: 0x00003438
		[Token(Token = "0x170001B4")]
		public Fm2Patch.SyncMode SynchronizationMethod
		{
			[Token(Token = "0x6000DD8")]
			[Address(RVA = "0x1F0110", Offset = "0x1EF110", VA = "0x101F0110")]
			get
			{
				return Fm2Patch.SyncMode.Soft;
			}
		}

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x06000DD9 RID: 3545 RVA: 0x00005250 File Offset: 0x00003450
		[Token(Token = "0x170001B5")]
		public double ModulationIndex
		{
			[Token(Token = "0x6000DD9")]
			[Address(RVA = "0x1F0100", Offset = "0x1EF100", VA = "0x101F0100")]
			get
			{
				return 0.0;
			}
		}

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x06000DDA RID: 3546 RVA: 0x00005268 File Offset: 0x00003468
		[Token(Token = "0x170001B6")]
		public double CarrierIndex
		{
			[Token(Token = "0x6000DDA")]
			[Address(RVA = "0x1F00F0", Offset = "0x1EF0F0", VA = "0x101F00F0")]
			get
			{
				return 0.0;
			}
		}

		// Token: 0x06000DDB RID: 3547 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DDB")]
		[Address(RVA = "0x1ECAD0", Offset = "0x1EBAD0", VA = "0x101ECAD0")]
		public Fm2Patch(string name)
		{
		}

		// Token: 0x06000DDC RID: 3548 RVA: 0x00005280 File Offset: 0x00003480
		[Token(Token = "0x6000DDC")]
		[Address(RVA = "0x1EFDF0", Offset = "0x1EEDF0", VA = "0x101EFDF0", Slot = "5")]
		public override bool Start(VoiceParameters voiceparams)
		{
			return default(bool);
		}

		// Token: 0x06000DDD RID: 3549 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DDD")]
		[Address(RVA = "0x1F0020", Offset = "0x1EF020", VA = "0x101F0020", Slot = "6")]
		public override void Stop(VoiceParameters voiceparams)
		{
		}

		// Token: 0x06000DDE RID: 3550 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DDE")]
		[Address(RVA = "0x1EF6A0", Offset = "0x1EE6A0", VA = "0x101EF6A0", Slot = "4")]
		public override void Process(VoiceParameters voiceparams, int startIndex, int endIndex)
		{
		}

		// Token: 0x06000DDF RID: 3551 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DDF")]
		[Address(RVA = "0x1EF2E0", Offset = "0x1EE2E0", VA = "0x101EF2E0", Slot = "7")]
		public override void Load(DescriptorList description, AssetManager assets)
		{
		}

		// Token: 0x06000DE0 RID: 3552 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000DE0")]
		[Address(RVA = "0x1F0090", Offset = "0x1EF090", VA = "0x101F0090", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x06000DE1 RID: 3553 RVA: 0x00005298 File Offset: 0x00003498
		[Token(Token = "0x6000DE1")]
		[Address(RVA = "0x1EF220", Offset = "0x1EE220", VA = "0x101EF220")]
		public static Fm2Patch.SyncMode GetSyncModeFromString(string value)
		{
			return Fm2Patch.SyncMode.Soft;
		}

		// Token: 0x04000DA7 RID: 3495
		[Token(Token = "0x4000DA7")]
		[FieldOffset(Offset = "0x14")]
		private Fm2Patch.SyncMode sync;

		// Token: 0x04000DA8 RID: 3496
		[Token(Token = "0x4000DA8")]
		[FieldOffset(Offset = "0x18")]
		private double mIndex;

		// Token: 0x04000DA9 RID: 3497
		[Token(Token = "0x4000DA9")]
		[FieldOffset(Offset = "0x20")]
		private double cIndex;

		// Token: 0x04000DAA RID: 3498
		[Token(Token = "0x4000DAA")]
		[FieldOffset(Offset = "0x28")]
		private double feedBack;

		// Token: 0x04000DAB RID: 3499
		[Token(Token = "0x4000DAB")]
		[FieldOffset(Offset = "0x30")]
		private Generator cGen;

		// Token: 0x04000DAC RID: 3500
		[Token(Token = "0x4000DAC")]
		[FieldOffset(Offset = "0x34")]
		private Generator mGen;

		// Token: 0x04000DAD RID: 3501
		[Token(Token = "0x4000DAD")]
		[FieldOffset(Offset = "0x38")]
		private EnvelopeDescriptor cEnv;

		// Token: 0x04000DAE RID: 3502
		[Token(Token = "0x4000DAE")]
		[FieldOffset(Offset = "0x3C")]
		private EnvelopeDescriptor mEnv;

		// Token: 0x04000DAF RID: 3503
		[Token(Token = "0x4000DAF")]
		[FieldOffset(Offset = "0x40")]
		private LfoDescriptor lfo;

		// Token: 0x02000256 RID: 598
		[Token(Token = "0x2000256")]
		public enum SyncMode
		{
			// Token: 0x04000DB1 RID: 3505
			[Token(Token = "0x4000DB1")]
			Soft,
			// Token: 0x04000DB2 RID: 3506
			[Token(Token = "0x4000DB2")]
			Hard
		}
	}
}
