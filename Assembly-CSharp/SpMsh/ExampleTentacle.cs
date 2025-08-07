using System;
using Il2CppDummyDll;
using UnityEngine;

namespace SpMsh
{
	// Token: 0x0200016F RID: 367
	[Token(Token = "0x200016F")]
	[DisallowMultipleComponent]
	public class ExampleTentacle : MonoBehaviour
	{
		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x06000968 RID: 2408 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170000C3")]
		private Spl spline
		{
			[Token(Token = "0x6000968")]
			[Address(RVA = "0x2BC170", Offset = "0x2BB170", VA = "0x102BC170")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000969 RID: 2409 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000969")]
		[Address(RVA = "0x2BBBA0", Offset = "0x2BABA0", VA = "0x102BBBA0")]
		private void OnValidate()
		{
		}

		// Token: 0x0600096A RID: 2410 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600096A")]
		[Address(RVA = "0x2BC140", Offset = "0x2BB140", VA = "0x102BC140")]
		public ExampleTentacle()
		{
		}

		// Token: 0x0400095A RID: 2394
		[Token(Token = "0x400095A")]
		[FieldOffset(Offset = "0xC")]
		public float startScale;

		// Token: 0x0400095B RID: 2395
		[Token(Token = "0x400095B")]
		[FieldOffset(Offset = "0x10")]
		public float endScale;

		// Token: 0x0400095C RID: 2396
		[Token(Token = "0x400095C")]
		[FieldOffset(Offset = "0x14")]
		public float startRoll;

		// Token: 0x0400095D RID: 2397
		[Token(Token = "0x400095D")]
		[FieldOffset(Offset = "0x18")]
		public float endRoll;
	}
}
