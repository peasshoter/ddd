using System;
using Il2CppDummyDll;
using UnityEngine;

namespace SpMsh
{
	// Token: 0x02000173 RID: 371
	[Token(Token = "0x2000173")]
	[System.Serializable]
	public class TransformedMesh
	{
		// Token: 0x06000975 RID: 2421 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000975")]
		[Address(RVA = "0x2CB1B0", Offset = "0x2CA1B0", VA = "0x102CB1B0")]
		public TransformedMesh()
		{
		}

		// Token: 0x04000966 RID: 2406
		[Token(Token = "0x4000966")]
		[FieldOffset(Offset = "0x8")]
		public Mesh mesh;

		// Token: 0x04000967 RID: 2407
		[Token(Token = "0x4000967")]
		[FieldOffset(Offset = "0xC")]
		public Material material;

		// Token: 0x04000968 RID: 2408
		[Token(Token = "0x4000968")]
		[FieldOffset(Offset = "0x10")]
		public PhysicMaterial physicMaterial;

		// Token: 0x04000969 RID: 2409
		[Token(Token = "0x4000969")]
		[FieldOffset(Offset = "0x14")]
		public Vector3 translation;

		// Token: 0x0400096A RID: 2410
		[Token(Token = "0x400096A")]
		[FieldOffset(Offset = "0x20")]
		public Vector3 rotation;

		// Token: 0x0400096B RID: 2411
		[Token(Token = "0x400096B")]
		[FieldOffset(Offset = "0x2C")]
		public Vector3 scale;
	}
}
