using System;
using AudioSynthesis.Bank.Descriptors;
using Il2CppDummyDll;

namespace AudioSynthesis.Bank.Components.Generators
{
	// Token: 0x02000272 RID: 626
	[Token(Token = "0x2000272")]
	public class SineGenerator : Generator
	{
		// Token: 0x06000E8A RID: 3722 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E8A")]
		[Address(RVA = "0x20AA00", Offset = "0x209A00", VA = "0x1020AA00")]
		public SineGenerator(GeneratorDescriptor description)
		{
		}

		// Token: 0x06000E8B RID: 3723 RVA: 0x000057D8 File Offset: 0x000039D8
		[Token(Token = "0x6000E8B")]
		[Address(RVA = "0x20A7C0", Offset = "0x2097C0", VA = "0x1020A7C0", Slot = "4")]
		public override float GetValue(double phase)
		{
			return 0f;
		}

		// Token: 0x06000E8C RID: 3724 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E8C")]
		[Address(RVA = "0x20A810", Offset = "0x209810", VA = "0x1020A810", Slot = "5")]
		public override void GetValues(GeneratorParameters generatorParams, float[] blockBuffer, double increment)
		{
		}
	}
}
