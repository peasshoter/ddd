using System;
using Il2CppDummyDll;
using UnityEngine;

namespace SpMsh
{
	// Token: 0x0200017B RID: 379
	[Token(Token = "0x200017B")]
	[System.Serializable]
	public class MeshVertex
	{
		// Token: 0x060009AE RID: 2478 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009AE")]
		[Address(RVA = "0x2C0F10", Offset = "0x2BFF10", VA = "0x102C0F10")]
		public MeshVertex(Vector3 position, Vector3 normal, Vector2 uv)
		{
		}

		// Token: 0x060009AF RID: 2479 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009AF")]
		[Address(RVA = "0x2C0F60", Offset = "0x2BFF60", VA = "0x102C0F60")]
		public MeshVertex(Vector3 position, Vector3 normal)
		{
		}

		// Token: 0x0400099C RID: 2460
		[Token(Token = "0x400099C")]
		[FieldOffset(Offset = "0x8")]
		public Vector3 position;

		// Token: 0x0400099D RID: 2461
		[Token(Token = "0x400099D")]
		[FieldOffset(Offset = "0x14")]
		public Vector3 normal;

		// Token: 0x0400099E RID: 2462
		[Token(Token = "0x400099E")]
		[FieldOffset(Offset = "0x20")]
		public Vector2 uv;
	}
}
