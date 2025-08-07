using System;
using Il2CppDummyDll;

namespace AudioSynthesis.Wave
{
	// Token: 0x020001F7 RID: 503
	[Token(Token = "0x20001F7")]
	public static class WaveHelper
	{
		// Token: 0x06000BD8 RID: 3032 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000BD8")]
		[Address(RVA = "0x2DB520", Offset = "0x2DA520", VA = "0x102DB520")]
		public static float[] GetSampleDataInterleaved(WaveFile wave, int expectedChannels)
		{
			return null;
		}

		// Token: 0x06000BD9 RID: 3033 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000BD9")]
		[Address(RVA = "0x2DB610", Offset = "0x2DA610", VA = "0x102DB610")]
		public static float[] GetSampleDataInterleaved(byte[] pcmData, int bitsPerSample, int channelCount, int expectedChannels)
		{
			return null;
		}

		// Token: 0x06000BDA RID: 3034 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000BDA")]
		[Address(RVA = "0x2DB3A0", Offset = "0x2DA3A0", VA = "0x102DB3A0")]
		public static float[][] GetSampleDataDeinterleaved(WaveFile wave, int expectedChannels)
		{
			return null;
		}

		// Token: 0x06000BDB RID: 3035 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000BDB")]
		[Address(RVA = "0x2DB250", Offset = "0x2DA250", VA = "0x102DB250")]
		public static float[][] GetSampleDataDeinterleaved(byte[] pcmData, int bitsPerSample, int channelCount, int expectedChannels)
		{
			return null;
		}

		// Token: 0x06000BDC RID: 3036 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000BDC")]
		[Address(RVA = "0x2DAFC0", Offset = "0x2D9FC0", VA = "0x102DAFC0")]
		public static float[][] Deinterleave(float[] data, int channelCount)
		{
			return null;
		}

		// Token: 0x06000BDD RID: 3037 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000BDD")]
		[Address(RVA = "0x2DB6D0", Offset = "0x2DA6D0", VA = "0x102DB6D0")]
		public static float[] Interleave(float[][] data)
		{
			return null;
		}

		// Token: 0x06000BDE RID: 3038 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000BDE")]
		[Address(RVA = "0x2DAEB0", Offset = "0x2D9EB0", VA = "0x102DAEB0")]
		public static byte[] ConvertToPcm(float[][] buffer, int bitsPerSample)
		{
			return null;
		}

		// Token: 0x06000BDF RID: 3039 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000BDF")]
		[Address(RVA = "0x2DAE40", Offset = "0x2D9E40", VA = "0x102DAE40")]
		public static byte[] ConvertToPcm(float[] buffer, int bitsPerSample)
		{
			return null;
		}

		// Token: 0x06000BE0 RID: 3040 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000BE0")]
		[Address(RVA = "0x2DB180", Offset = "0x2DA180", VA = "0x102DB180")]
		public static byte[] GetChannelPcmData(byte[] pcmData, int bits, int channelCount, int expectedChannels)
		{
			return null;
		}

		// Token: 0x06000BE1 RID: 3041 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BE1")]
		[Address(RVA = "0x2DB810", Offset = "0x2DA810", VA = "0x102DB810")]
		public static void SwapEndianess(byte[] data, int bits)
		{
		}

		// Token: 0x06000BE2 RID: 3042 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BE2")]
		[Address(RVA = "0x2DB8B0", Offset = "0x2DA8B0", VA = "0x102DB8B0")]
		private static void ToPcmFromSamples(float[] input, int bitsPerSample, int channels, byte[] output, int index)
		{
		}

		// Token: 0x06000BE3 RID: 3043 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BE3")]
		[Address(RVA = "0x2DBE30", Offset = "0x2DAE30", VA = "0x102DBE30")]
		private static void ToSamplesFromPcm(byte[] input, int bitsPerSample, int channelCount, float[] output, int channel, bool interleaved)
		{
		}

		// Token: 0x06000BE4 RID: 3044 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BE4")]
		[Address(RVA = "0x2DBBE0", Offset = "0x2DABE0", VA = "0x102DBBE0")]
		private static void ToSamplesFromFloat(byte[] input, int bitsPerSample, int channelCount, float[] output, int channel)
		{
		}
	}
}
