using System;
using AudioSynthesis.Bank.Components.Generators;
using AudioSynthesis.Bank.Descriptors;
using AudioSynthesis.Synthesis;
using Il2CppDummyDll;

namespace AudioSynthesis.Bank.Patches
{
	// Token: 0x02000254 RID: 596
	[Token(Token = "0x2000254")]
	public class BasicPatch : Patch
	{
		// Token: 0x06000DD2 RID: 3538 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DD2")]
		[Address(RVA = "0x1ECAD0", Offset = "0x1EBAD0", VA = "0x101ECAD0")]
		public BasicPatch(string name)
		{
		}

		// Token: 0x06000DD3 RID: 3539 RVA: 0x00005220 File Offset: 0x00003420
		[Token(Token = "0x6000DD3")]
		[Address(RVA = "0x1EC800", Offset = "0x1EB800", VA = "0x101EC800", Slot = "5")]
		public override bool Start(VoiceParameters voiceparams)
		{
			return default(bool);
		}

		// Token: 0x06000DD4 RID: 3540 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DD4")]
		[Address(RVA = "0x1ECA10", Offset = "0x1EBA10", VA = "0x101ECA10", Slot = "6")]
		public override void Stop(VoiceParameters voiceparams)
		{
		}

		// Token: 0x06000DD5 RID: 3541 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DD5")]
		[Address(RVA = "0x1EC550", Offset = "0x1EB550", VA = "0x101EC550", Slot = "4")]
		public override void Process(VoiceParameters voiceparams, int startIndex, int endIndex)
		{
		}

		// Token: 0x06000DD6 RID: 3542 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DD6")]
		[Address(RVA = "0x1EC4E0", Offset = "0x1EB4E0", VA = "0x101EC4E0", Slot = "7")]
		public override void Load(DescriptorList description, AssetManager assets)
		{
		}

		// Token: 0x06000DD7 RID: 3543 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000DD7")]
		[Address(RVA = "0x1ECA90", Offset = "0x1EBA90", VA = "0x101ECA90", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x04000DA4 RID: 3492
		[Token(Token = "0x4000DA4")]
		[FieldOffset(Offset = "0x14")]
		private Generator gen;

		// Token: 0x04000DA5 RID: 3493
		[Token(Token = "0x4000DA5")]
		[FieldOffset(Offset = "0x18")]
		private EnvelopeDescriptor env;

		// Token: 0x04000DA6 RID: 3494
		[Token(Token = "0x4000DA6")]
		[FieldOffset(Offset = "0x1C")]
		private LfoDescriptor lfo;
	}
}
