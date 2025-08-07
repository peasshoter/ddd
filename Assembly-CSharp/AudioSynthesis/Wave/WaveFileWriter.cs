using System;
using System.IO;
using Il2CppDummyDll;

namespace AudioSynthesis.Wave
{
	// Token: 0x020001F6 RID: 502
	[Token(Token = "0x20001F6")]
	public sealed class WaveFileWriter : System.IDisposable
	{
		// Token: 0x06000BD2 RID: 3026 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BD2")]
		[Address(RVA = "0x2DAC40", Offset = "0x2D9C40", VA = "0x102DAC40")]
		public WaveFileWriter(int sampleRate, int channels, int bitsPerSample, IResource tempFile, IResource waveFile)
		{
		}

		// Token: 0x06000BD3 RID: 3027 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BD3")]
		[Address(RVA = "0x2DAC00", Offset = "0x2D9C00", VA = "0x102DAC00")]
		public void Write(byte[] buffer)
		{
		}

		// Token: 0x06000BD4 RID: 3028 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BD4")]
		[Address(RVA = "0x2DAB60", Offset = "0x2D9B60", VA = "0x102DAB60")]
		public void Write(float[] buffer)
		{
		}

		// Token: 0x06000BD5 RID: 3029 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BD5")]
		[Address(RVA = "0x2DAA30", Offset = "0x2D9A30", VA = "0x102DAA30")]
		public void Write(float[][] buffer)
		{
		}

		// Token: 0x06000BD6 RID: 3030 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BD6")]
		[Address(RVA = "0x2DA570", Offset = "0x2D9570", VA = "0x102DA570")]
		public void Close()
		{
		}

		// Token: 0x06000BD7 RID: 3031 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BD7")]
		[Address(RVA = "0x2DAA10", Offset = "0x2D9A10", VA = "0x102DAA10", Slot = "4")]
		public void Dispose()
		{
		}

		// Token: 0x04000B3B RID: 2875
		[Token(Token = "0x4000B3B")]
		[FieldOffset(Offset = "0x8")]
		private int length;

		// Token: 0x04000B3C RID: 2876
		[Token(Token = "0x4000B3C")]
		[FieldOffset(Offset = "0xC")]
		private int sRate;

		// Token: 0x04000B3D RID: 2877
		[Token(Token = "0x4000B3D")]
		[FieldOffset(Offset = "0x10")]
		private int channels;

		// Token: 0x04000B3E RID: 2878
		[Token(Token = "0x4000B3E")]
		[FieldOffset(Offset = "0x14")]
		private int bits;

		// Token: 0x04000B3F RID: 2879
		[Token(Token = "0x4000B3F")]
		[FieldOffset(Offset = "0x18")]
		private IResource tempR;

		// Token: 0x04000B40 RID: 2880
		[Token(Token = "0x4000B40")]
		[FieldOffset(Offset = "0x1C")]
		private System.IO.BinaryWriter writer;

		// Token: 0x04000B41 RID: 2881
		[Token(Token = "0x4000B41")]
		[FieldOffset(Offset = "0x20")]
		private IResource wavR;
	}
}
