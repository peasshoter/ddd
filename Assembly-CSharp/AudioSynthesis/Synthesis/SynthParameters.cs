using System;
using Il2CppDummyDll;

namespace AudioSynthesis.Synthesis
{
	// Token: 0x02000218 RID: 536
	[Token(Token = "0x2000218")]
	public class SynthParameters
	{
		// Token: 0x06000CAC RID: 3244 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000CAC")]
		[Address(RVA = "0x2D4340", Offset = "0x2D3340", VA = "0x102D4340")]
		public SynthParameters(Synthesizer synth)
		{
		}

		// Token: 0x06000CAD RID: 3245 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000CAD")]
		[Address(RVA = "0x2D4070", Offset = "0x2D3070", VA = "0x102D4070")]
		public void ResetControllers()
		{
		}

		// Token: 0x06000CAE RID: 3246 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000CAE")]
		[Address(RVA = "0x2D4310", Offset = "0x2D3310", VA = "0x102D4310")]
		internal void UpdateCurrentVolume()
		{
		}

		// Token: 0x06000CAF RID: 3247 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000CAF")]
		[Address(RVA = "0x2D42C0", Offset = "0x2D32C0", VA = "0x102D42C0")]
		internal void UpdateCurrentPitch()
		{
		}

		// Token: 0x06000CB0 RID: 3248 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000CB0")]
		[Address(RVA = "0x2D4200", Offset = "0x2D3200", VA = "0x102D4200")]
		internal void UpdateCurrentMod()
		{
		}

		// Token: 0x06000CB1 RID: 3249 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000CB1")]
		[Address(RVA = "0x2D4230", Offset = "0x2D3230", VA = "0x102D4230")]
		internal void UpdateCurrentPan()
		{
		}

		// Token: 0x04000BC9 RID: 3017
		[Token(Token = "0x4000BC9")]
		[FieldOffset(Offset = "0x8")]
		public byte program;

		// Token: 0x04000BCA RID: 3018
		[Token(Token = "0x4000BCA")]
		[FieldOffset(Offset = "0x9")]
		public byte bankSelect;

		// Token: 0x04000BCB RID: 3019
		[Token(Token = "0x4000BCB")]
		[FieldOffset(Offset = "0xA")]
		public byte channelAfterTouch;

		// Token: 0x04000BCC RID: 3020
		[Token(Token = "0x4000BCC")]
		[FieldOffset(Offset = "0xC")]
		public CCValue pan;

		// Token: 0x04000BCD RID: 3021
		[Token(Token = "0x4000BCD")]
		[FieldOffset(Offset = "0x10")]
		public CCValue volume;

		// Token: 0x04000BCE RID: 3022
		[Token(Token = "0x4000BCE")]
		[FieldOffset(Offset = "0x14")]
		public CCValue expression;

		// Token: 0x04000BCF RID: 3023
		[Token(Token = "0x4000BCF")]
		[FieldOffset(Offset = "0x18")]
		public CCValue modRange;

		// Token: 0x04000BD0 RID: 3024
		[Token(Token = "0x4000BD0")]
		[FieldOffset(Offset = "0x1C")]
		public CCValue pitchBend;

		// Token: 0x04000BD1 RID: 3025
		[Token(Token = "0x4000BD1")]
		[FieldOffset(Offset = "0x20")]
		public byte pitchBendRangeCoarse;

		// Token: 0x04000BD2 RID: 3026
		[Token(Token = "0x4000BD2")]
		[FieldOffset(Offset = "0x21")]
		public byte pitchBendRangeFine;

		// Token: 0x04000BD3 RID: 3027
		[Token(Token = "0x4000BD3")]
		[FieldOffset(Offset = "0x22")]
		public short masterCoarseTune;

		// Token: 0x04000BD4 RID: 3028
		[Token(Token = "0x4000BD4")]
		[FieldOffset(Offset = "0x24")]
		public CCValue masterFineTune;

		// Token: 0x04000BD5 RID: 3029
		[Token(Token = "0x4000BD5")]
		[FieldOffset(Offset = "0x28")]
		public bool holdPedal;

		// Token: 0x04000BD6 RID: 3030
		[Token(Token = "0x4000BD6")]
		[FieldOffset(Offset = "0x29")]
		public bool legatoPedal;

		// Token: 0x04000BD7 RID: 3031
		[Token(Token = "0x4000BD7")]
		[FieldOffset(Offset = "0x2A")]
		public CCValue rpn;

		// Token: 0x04000BD8 RID: 3032
		[Token(Token = "0x4000BD8")]
		[FieldOffset(Offset = "0x30")]
		internal Synthesizer synth;

		// Token: 0x04000BD9 RID: 3033
		[Token(Token = "0x4000BD9")]
		[FieldOffset(Offset = "0x34")]
		public float currentVolume;

		// Token: 0x04000BDA RID: 3034
		[Token(Token = "0x4000BDA")]
		[FieldOffset(Offset = "0x38")]
		public int currentPitch;

		// Token: 0x04000BDB RID: 3035
		[Token(Token = "0x4000BDB")]
		[FieldOffset(Offset = "0x3C")]
		public int currentMod;

		// Token: 0x04000BDC RID: 3036
		[Token(Token = "0x4000BDC")]
		[FieldOffset(Offset = "0x40")]
		public PanComponent currentPan;
	}
}
