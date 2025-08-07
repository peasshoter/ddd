using System;
using AudioSynthesis.Bank.Descriptors;
using AudioSynthesis.Wave;
using Il2CppDummyDll;

namespace AudioSynthesis.Bank.Components.Generators
{
	// Token: 0x02000270 RID: 624
	[Token(Token = "0x2000270")]
	public class SampleGenerator : Generator
	{
		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x06000E80 RID: 3712 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000E81 RID: 3713 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001D5")]
		public PcmData Samples
		{
			[Token(Token = "0x6000E80")]
			[Address(RVA = "0x209080", Offset = "0x208080", VA = "0x10209080")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000E81")]
			[Address(RVA = "0x209090", Offset = "0x208090", VA = "0x10209090")]
			set
			{
			}
		}

		// Token: 0x06000E82 RID: 3714 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E82")]
		[Address(RVA = "0x208D70", Offset = "0x207D70", VA = "0x10208D70")]
		public SampleGenerator()
		{
		}

		// Token: 0x06000E83 RID: 3715 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E83")]
		[Address(RVA = "0x208E50", Offset = "0x207E50", VA = "0x10208E50")]
		public SampleGenerator(GeneratorDescriptor description, AssetManager assets)
		{
		}

		// Token: 0x06000E84 RID: 3716 RVA: 0x000057A8 File Offset: 0x000039A8
		[Token(Token = "0x6000E84")]
		[Address(RVA = "0x2080B0", Offset = "0x2070B0", VA = "0x102080B0", Slot = "4")]
		public override float GetValue(double phase)
		{
			return 0f;
		}

		// Token: 0x06000E85 RID: 3717 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E85")]
		[Address(RVA = "0x2080F0", Offset = "0x2070F0", VA = "0x102080F0", Slot = "5")]
		public override void GetValues(GeneratorParameters generatorParams, float[] blockBuffer, double increment)
		{
		}

		// Token: 0x06000E86 RID: 3718 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E86")]
		[Address(RVA = "0x208260", Offset = "0x207260", VA = "0x10208260")]
		private void Interpolate(GeneratorParameters generatorParams, float[] blockBuffer, double increment, int start, int end)
		{
		}

		// Token: 0x04000E75 RID: 3701
		[Token(Token = "0x4000E75")]
		[FieldOffset(Offset = "0x50")]
		private PcmData data;
	}
}
