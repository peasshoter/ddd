using System;
using AudioSynthesis.Bank.Descriptors;
using Il2CppDummyDll;

namespace AudioSynthesis.Bank.Components.Generators
{
	// Token: 0x02000273 RID: 627
	[Token(Token = "0x2000273")]
	public class SquareGenerator : Generator
	{
		// Token: 0x06000E8D RID: 3725 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E8D")]
		[Address(RVA = "0x20ADB0", Offset = "0x209DB0", VA = "0x1020ADB0")]
		public SquareGenerator(GeneratorDescriptor description)
		{
		}

		// Token: 0x06000E8E RID: 3726 RVA: 0x000057F0 File Offset: 0x000039F0
		[Token(Token = "0x6000E8E")]
		[Address(RVA = "0x20AB30", Offset = "0x209B30", VA = "0x1020AB30", Slot = "4")]
		public override float GetValue(double phase)
		{
			return 0f;
		}

		// Token: 0x06000E8F RID: 3727 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E8F")]
		[Address(RVA = "0x20ABA0", Offset = "0x209BA0", VA = "0x1020ABA0", Slot = "5")]
		public override void GetValues(GeneratorParameters generatorParams, float[] blockBuffer, double increment)
		{
		}
	}
}
