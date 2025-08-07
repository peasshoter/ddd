using System;
using AudioSynthesis.Bank.Descriptors;
using Il2CppDummyDll;

namespace AudioSynthesis.Bank.Components.Generators
{
	// Token: 0x02000274 RID: 628
	[Token(Token = "0x2000274")]
	public class TriangleGenerator : Generator
	{
		// Token: 0x06000E90 RID: 3728 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E90")]
		[Address(RVA = "0x20B200", Offset = "0x20A200", VA = "0x1020B200")]
		public TriangleGenerator(GeneratorDescriptor description)
		{
		}

		// Token: 0x06000E91 RID: 3729 RVA: 0x00005808 File Offset: 0x00003A08
		[Token(Token = "0x6000E91")]
		[Address(RVA = "0x20AEE0", Offset = "0x209EE0", VA = "0x1020AEE0", Slot = "4")]
		public override float GetValue(double phase)
		{
			return 0f;
		}

		// Token: 0x06000E92 RID: 3730 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E92")]
		[Address(RVA = "0x20AF80", Offset = "0x209F80", VA = "0x1020AF80", Slot = "5")]
		public override void GetValues(GeneratorParameters generatorParams, float[] blockBuffer, double increment)
		{
		}
	}
}
