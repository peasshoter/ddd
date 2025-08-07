using System;
using Il2CppDummyDll;

namespace AudioSynthesis.Bank.Components.Effects
{
	// Token: 0x02000277 RID: 631
	[Token(Token = "0x2000277")]
	public class Delay : IAudioEffect
	{
		// Token: 0x06000E98 RID: 3736 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E98")]
		[Address(RVA = "0x2021D0", Offset = "0x2011D0", VA = "0x102021D0")]
		public Delay(int sampleRate, double delay)
		{
		}

		// Token: 0x06000E99 RID: 3737 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E99")]
		[Address(RVA = "0x202140", Offset = "0x201140", VA = "0x10202140")]
		public Delay(int sampleRate, double delay1, double delay2)
		{
		}

		// Token: 0x06000E9A RID: 3738 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E9A")]
		[Address(RVA = "0x201C40", Offset = "0x200C40", VA = "0x10201C40", Slot = "4")]
		public void ApplyEffect(float[] source)
		{
		}

		// Token: 0x06000E9B RID: 3739 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E9B")]
		[Address(RVA = "0x201DC0", Offset = "0x200DC0", VA = "0x10201DC0", Slot = "5")]
		public void ApplyEffect(float[] source1, float[] source2)
		{
		}

		// Token: 0x06000E9C RID: 3740 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E9C")]
		[Address(RVA = "0x2020F0", Offset = "0x2010F0", VA = "0x102020F0", Slot = "6")]
		public void Reset()
		{
		}

		// Token: 0x04000E77 RID: 3703
		[Token(Token = "0x4000E77")]
		[FieldOffset(Offset = "0x8")]
		private float[] buffer1;

		// Token: 0x04000E78 RID: 3704
		[Token(Token = "0x4000E78")]
		[FieldOffset(Offset = "0xC")]
		private float[] buffer2;

		// Token: 0x04000E79 RID: 3705
		[Token(Token = "0x4000E79")]
		[FieldOffset(Offset = "0x10")]
		private int position1;

		// Token: 0x04000E7A RID: 3706
		[Token(Token = "0x4000E7A")]
		[FieldOffset(Offset = "0x14")]
		private int position2;
	}
}
