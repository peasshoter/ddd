using System;
using AudioSynthesis.Bank.Components;
using AudioSynthesis.Bank.Components.Generators;
using Il2CppDummyDll;

namespace AudioSynthesis.Synthesis
{
	// Token: 0x0200021C RID: 540
	[Token(Token = "0x200021C")]
	public class VoiceParameters
	{
		// Token: 0x1700014B RID: 331
		// (get) Token: 0x06000CC6 RID: 3270 RVA: 0x00004B78 File Offset: 0x00002D78
		[Token(Token = "0x1700014B")]
		public float CombinedVolume
		{
			[Token(Token = "0x6000CC6")]
			[Address(RVA = "0x2D91F0", Offset = "0x2D81F0", VA = "0x102D91F0")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x06000CC7 RID: 3271 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000CC7")]
		[Address(RVA = "0x2D8F80", Offset = "0x2D7F80", VA = "0x102D8F80")]
		public VoiceParameters()
		{
		}

		// Token: 0x06000CC8 RID: 3272 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000CC8")]
		[Address(RVA = "0x2D8D60", Offset = "0x2D7D60", VA = "0x102D8D60")]
		public void Reset()
		{
		}

		// Token: 0x06000CC9 RID: 3273 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000CC9")]
		[Address(RVA = "0x2D8A10", Offset = "0x2D7A10", VA = "0x102D8A10")]
		public void MixMonoToMonoInterp(int startIndex, float volume)
		{
		}

		// Token: 0x06000CCA RID: 3274 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000CCA")]
		[Address(RVA = "0x2D8AC0", Offset = "0x2D7AC0", VA = "0x102D8AC0")]
		public void MixMonoToStereoInterp(int startIndex, float leftVol, float rightVol)
		{
		}

		// Token: 0x06000CCB RID: 3275 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000CCB")]
		[Address(RVA = "0x2D8C10", Offset = "0x2D7C10", VA = "0x102D8C10")]
		public void MixStereoToStereoInterp(int startIndex, float leftVol, float rightVol)
		{
		}

		// Token: 0x06000CCC RID: 3276 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000CCC")]
		[Address(RVA = "0x2D8DB0", Offset = "0x2D7DB0", VA = "0x102D8DB0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x04000BE8 RID: 3048
		[Token(Token = "0x4000BE8")]
		[FieldOffset(Offset = "0x8")]
		public int channel;

		// Token: 0x04000BE9 RID: 3049
		[Token(Token = "0x4000BE9")]
		[FieldOffset(Offset = "0xC")]
		public int note;

		// Token: 0x04000BEA RID: 3050
		[Token(Token = "0x4000BEA")]
		[FieldOffset(Offset = "0x10")]
		public int velocity;

		// Token: 0x04000BEB RID: 3051
		[Token(Token = "0x4000BEB")]
		[FieldOffset(Offset = "0x14")]
		public bool noteOffPending;

		// Token: 0x04000BEC RID: 3052
		[Token(Token = "0x4000BEC")]
		[FieldOffset(Offset = "0x18")]
		public VoiceStateEnum state;

		// Token: 0x04000BED RID: 3053
		[Token(Token = "0x4000BED")]
		[FieldOffset(Offset = "0x1C")]
		public int pitchOffset;

		// Token: 0x04000BEE RID: 3054
		[Token(Token = "0x4000BEE")]
		[FieldOffset(Offset = "0x20")]
		public float volOffset;

		// Token: 0x04000BEF RID: 3055
		[Token(Token = "0x4000BEF")]
		[FieldOffset(Offset = "0x24")]
		public float[] blockBuffer;

		// Token: 0x04000BF0 RID: 3056
		[Token(Token = "0x4000BF0")]
		[FieldOffset(Offset = "0x28")]
		public UnionData[] pData;

		// Token: 0x04000BF1 RID: 3057
		[Token(Token = "0x4000BF1")]
		[FieldOffset(Offset = "0x2C")]
		public SynthParameters synthParams;

		// Token: 0x04000BF2 RID: 3058
		[Token(Token = "0x4000BF2")]
		[FieldOffset(Offset = "0x30")]
		public GeneratorParameters[] generatorParams;

		// Token: 0x04000BF3 RID: 3059
		[Token(Token = "0x4000BF3")]
		[FieldOffset(Offset = "0x34")]
		public Envelope[] envelopes;

		// Token: 0x04000BF4 RID: 3060
		[Token(Token = "0x4000BF4")]
		[FieldOffset(Offset = "0x38")]
		public Filter[] filters;

		// Token: 0x04000BF5 RID: 3061
		[Token(Token = "0x4000BF5")]
		[FieldOffset(Offset = "0x3C")]
		public Lfo[] lfos;

		// Token: 0x04000BF6 RID: 3062
		[Token(Token = "0x4000BF6")]
		[FieldOffset(Offset = "0x40")]
		private float mix1;

		// Token: 0x04000BF7 RID: 3063
		[Token(Token = "0x4000BF7")]
		[FieldOffset(Offset = "0x44")]
		private float mix2;
	}
}
