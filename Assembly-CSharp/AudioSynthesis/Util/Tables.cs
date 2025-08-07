using System;
using AudioSynthesis.Bank.Components;
using Il2CppDummyDll;

namespace AudioSynthesis.Util
{
	// Token: 0x020001FB RID: 507
	[Token(Token = "0x20001FB")]
	public static class Tables
	{
		// Token: 0x06000C06 RID: 3078 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000C06")]
		[Address(RVA = "0x2D6DD0", Offset = "0x2D5DD0", VA = "0x102D6DD0")]
		public static float[] CreateTable(int size, WaveformEnum type)
		{
			return null;
		}

		// Token: 0x06000C07 RID: 3079 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000C07")]
		[Address(RVA = "0x2D6970", Offset = "0x2D5970", VA = "0x102D6970")]
		public static double[] CreateCentTable()
		{
			return null;
		}

		// Token: 0x06000C08 RID: 3080 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000C08")]
		[Address(RVA = "0x2D6C90", Offset = "0x2D5C90", VA = "0x102D6C90")]
		public static double[] CreateSemitoneTable()
		{
			return null;
		}

		// Token: 0x06000C09 RID: 3081 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000C09")]
		[Address(RVA = "0x2D6D60", Offset = "0x2D5D60", VA = "0x102D6D60")]
		public static float[] CreateSustainTable(int size)
		{
			return null;
		}

		// Token: 0x06000C0A RID: 3082 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000C0A")]
		[Address(RVA = "0x2D6C10", Offset = "0x2D5C10", VA = "0x102D6C10")]
		public static float[] CreateLinearTable(int size)
		{
			return null;
		}

		// Token: 0x06000C0B RID: 3083 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000C0B")]
		[Address(RVA = "0x2D6A40", Offset = "0x2D5A40", VA = "0x102D6A40")]
		public static float[] CreateConcaveTable(int size)
		{
			return null;
		}

		// Token: 0x06000C0C RID: 3084 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000C0C")]
		[Address(RVA = "0x2D6B30", Offset = "0x2D5B30", VA = "0x102D6B30")]
		public static float[] CreateConvexTable(int size)
		{
			return null;
		}

		// Token: 0x06000C0D RID: 3085 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000C0D")]
		[Address(RVA = "0x2D7100", Offset = "0x2D6100", VA = "0x102D7100")]
		private static float[] RemoveDenormals(float[] data)
		{
			return null;
		}

		// Token: 0x06000C0E RID: 3086 RVA: 0x000043B0 File Offset: 0x000025B0
		[Token(Token = "0x6000C0E")]
		[Address(RVA = "0x2D71B0", Offset = "0x2D61B0", VA = "0x102D71B0")]
		public static double VonHannWindow(double i, int size)
		{
			return 0.0;
		}

		// Token: 0x06000C0F RID: 3087 RVA: 0x000043C8 File Offset: 0x000025C8
		[Token(Token = "0x6000C0F")]
		[Address(RVA = "0x2D7080", Offset = "0x2D6080", VA = "0x102D7080")]
		public static double HammingWindow(double i, int size)
		{
			return 0.0;
		}

		// Token: 0x06000C10 RID: 3088 RVA: 0x000043E0 File Offset: 0x000025E0
		[Token(Token = "0x6000C10")]
		[Address(RVA = "0x2D68B0", Offset = "0x2D58B0", VA = "0x102D68B0")]
		public static double BlackmanWindow(double i, int size)
		{
			return 0.0;
		}

		// Token: 0x04000B42 RID: 2882
		[Token(Token = "0x4000B42")]
		[FieldOffset(Offset = "0x0")]
		internal static readonly float[][] EnvelopeTables;

		// Token: 0x04000B43 RID: 2883
		[Token(Token = "0x4000B43")]
		[FieldOffset(Offset = "0x4")]
		internal static readonly double[] SemitoneTable;

		// Token: 0x04000B44 RID: 2884
		[Token(Token = "0x4000B44")]
		[FieldOffset(Offset = "0x8")]
		internal static readonly double[] CentTable;
	}
}
