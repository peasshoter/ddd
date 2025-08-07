using System;
using Il2CppDummyDll;

namespace AudioSynthesis.Synthesis
{
	// Token: 0x02000217 RID: 535
	[Token(Token = "0x2000217")]
	public static class SynthHelper
	{
		// Token: 0x06000C9E RID: 3230 RVA: 0x00004A28 File Offset: 0x00002C28
		[Token(Token = "0x6000C9E")]
		[Address(RVA = "0x2D3BE0", Offset = "0x2D2BE0", VA = "0x102D3BE0")]
		public static double Clamp(double value, double min, double max)
		{
			return 0.0;
		}

		// Token: 0x06000C9F RID: 3231 RVA: 0x00004A40 File Offset: 0x00002C40
		[Token(Token = "0x6000C9F")]
		[Address(RVA = "0x2D3BB0", Offset = "0x2D2BB0", VA = "0x102D3BB0")]
		public static float Clamp(float value, float min, float max)
		{
			return 0f;
		}

		// Token: 0x06000CA0 RID: 3232 RVA: 0x00004A58 File Offset: 0x00002C58
		[Token(Token = "0x6000CA0")]
		[Address(RVA = "0x2D3C40", Offset = "0x2D2C40", VA = "0x102D3C40")]
		public static int Clamp(int value, int min, int max)
		{
			return 0;
		}

		// Token: 0x06000CA1 RID: 3233 RVA: 0x00004A70 File Offset: 0x00002C70
		[Token(Token = "0x6000CA1")]
		[Address(RVA = "0x2D3C10", Offset = "0x2D2C10", VA = "0x102D3C10")]
		public static short Clamp(short value, short min, short max)
		{
			return 0;
		}

		// Token: 0x06000CA2 RID: 3234 RVA: 0x00004A88 File Offset: 0x00002C88
		[Token(Token = "0x6000CA2")]
		[Address(RVA = "0x2D3E20", Offset = "0x2D2E20", VA = "0x102D3E20")]
		public static double NearestPowerOfTwo(double value)
		{
			return 0.0;
		}

		// Token: 0x06000CA3 RID: 3235 RVA: 0x00004AA0 File Offset: 0x00002CA0
		[Token(Token = "0x6000CA3")]
		[Address(RVA = "0x2D3FA0", Offset = "0x2D2FA0", VA = "0x102D3FA0")]
		public static double SamplesFromTime(int sampleRate, double seconds)
		{
			return 0.0;
		}

		// Token: 0x06000CA4 RID: 3236 RVA: 0x00004AB8 File Offset: 0x00002CB8
		[Token(Token = "0x6000CA4")]
		[Address(RVA = "0x2D4040", Offset = "0x2D3040", VA = "0x102D4040")]
		public static double TimeFromSamples(int sampleRate, int samples)
		{
			return 0.0;
		}

		// Token: 0x06000CA5 RID: 3237 RVA: 0x00004AD0 File Offset: 0x00002CD0
		[Token(Token = "0x6000CA5")]
		[Address(RVA = "0x2D3C60", Offset = "0x2D2C60", VA = "0x102D3C60")]
		public static double DBtoLinear(double dBvalue)
		{
			return 0.0;
		}

		// Token: 0x06000CA6 RID: 3238 RVA: 0x00004AE8 File Offset: 0x00002CE8
		[Token(Token = "0x6000CA6")]
		[Address(RVA = "0x2D3DD0", Offset = "0x2D2DD0", VA = "0x102D3DD0")]
		public static double LineartoDB(double linearvalue)
		{
			return 0.0;
		}

		// Token: 0x06000CA7 RID: 3239 RVA: 0x00004B00 File Offset: 0x00002D00
		[Token(Token = "0x6000CA7")]
		[Address(RVA = "0x2D3A10", Offset = "0x2D2A10", VA = "0x102D3A10")]
		public static double CalculateRMS(float[] data, int start, int length)
		{
			return 0.0;
		}

		// Token: 0x06000CA8 RID: 3240 RVA: 0x00004B18 File Offset: 0x00002D18
		[Token(Token = "0x6000CA8")]
		[Address(RVA = "0x2D3CD0", Offset = "0x2D2CD0", VA = "0x102D3CD0")]
		public static double FrequencyToKey(double frequency, int rootkey)
		{
			return 0.0;
		}

		// Token: 0x06000CA9 RID: 3241 RVA: 0x00004B30 File Offset: 0x00002D30
		[Token(Token = "0x6000CA9")]
		[Address(RVA = "0x2D3D50", Offset = "0x2D2D50", VA = "0x102D3D50")]
		public static double KeyToFrequency(double key, int rootkey)
		{
			return 0.0;
		}

		// Token: 0x06000CAA RID: 3242 RVA: 0x00004B48 File Offset: 0x00002D48
		[Token(Token = "0x6000CAA")]
		[Address(RVA = "0x2D3FC0", Offset = "0x2D2FC0", VA = "0x102D3FC0")]
		public static double SemitoneToPitch(int key)
		{
			return 0.0;
		}

		// Token: 0x06000CAB RID: 3243 RVA: 0x00004B60 File Offset: 0x00002D60
		[Token(Token = "0x6000CAB")]
		[Address(RVA = "0x2D3AF0", Offset = "0x2D2AF0", VA = "0x102D3AF0")]
		public static double CentsToPitch(int cents)
		{
			return 0.0;
		}
	}
}
