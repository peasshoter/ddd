using System;
using AudioSynthesis.Bank.Descriptors;
using Il2CppDummyDll;

namespace AudioSynthesis.Bank.Components.Generators
{
	// Token: 0x02000271 RID: 625
	[Token(Token = "0x2000271")]
	public class SawGenerator : Generator
	{
		// Token: 0x06000E87 RID: 3719 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E87")]
		[Address(RVA = "0x209370", Offset = "0x208370", VA = "0x10209370")]
		public SawGenerator(GeneratorDescriptor description)
		{
		}

		// Token: 0x06000E88 RID: 3720 RVA: 0x000057C0 File Offset: 0x000039C0
		[Token(Token = "0x6000E88")]
		[Address(RVA = "0x2090A0", Offset = "0x2080A0", VA = "0x102090A0", Slot = "4")]
		public override float GetValue(double phase)
		{
			return 0f;
		}

		// Token: 0x06000E89 RID: 3721 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E89")]
		[Address(RVA = "0x209120", Offset = "0x208120", VA = "0x10209120", Slot = "5")]
		public override void GetValues(GeneratorParameters generatorParams, float[] blockBuffer, double increment)
		{
		}
	}
}
