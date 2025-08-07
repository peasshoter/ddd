using System;
using Il2CppDummyDll;
using UnityEngine;

namespace SpMsh
{
	// Token: 0x0200016B RID: 363
	[Token(Token = "0x200016B")]
	[ExecuteInEditMode]
	[RequireComponent(typeof(Spl))]
	public class ExampleContortAlong : MonoBehaviour
	{
		// Token: 0x0600094B RID: 2379 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600094B")]
		[Address(RVA = "0x2B9CB0", Offset = "0x2B8CB0", VA = "0x102B9CB0")]
		private void OnEnable()
		{
		}

		// Token: 0x0600094C RID: 2380 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600094C")]
		[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160")]
		private void OnDisable()
		{
		}

		// Token: 0x0600094D RID: 2381 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600094D")]
		[Address(RVA = "0x2B9CD0", Offset = "0x2B8CD0", VA = "0x102B9CD0")]
		private void OnValidate()
		{
		}

		// Token: 0x0600094E RID: 2382 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600094E")]
		[Address(RVA = "0x2B9710", Offset = "0x2B8710", VA = "0x102B9710")]
		private void EditorUpdate()
		{
		}

		// Token: 0x0600094F RID: 2383 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600094F")]
		[Address(RVA = "0x2B9620", Offset = "0x2B8620", VA = "0x102B9620")]
		private void Contort()
		{
		}

		// Token: 0x06000950 RID: 2384 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000950")]
		[Address(RVA = "0x2B9830", Offset = "0x2B8830", VA = "0x102B9830")]
		private void Init()
		{
		}

		// Token: 0x06000951 RID: 2385 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000951")]
		[Address(RVA = "0x1C0B60", Offset = "0x1BFB60", VA = "0x101C0B60")]
		public ExampleContortAlong()
		{
		}

		// Token: 0x04000936 RID: 2358
		[Token(Token = "0x4000936")]
		[FieldOffset(Offset = "0xC")]
		private Spl spline;

		// Token: 0x04000937 RID: 2359
		[Token(Token = "0x4000937")]
		[FieldOffset(Offset = "0x10")]
		private float rate;

		// Token: 0x04000938 RID: 2360
		[Token(Token = "0x4000938")]
		[FieldOffset(Offset = "0x14")]
		private MeshBender meshBender;

		// Token: 0x04000939 RID: 2361
		[Token(Token = "0x4000939")]
		[FieldOffset(Offset = "0x18")]
		[HideInInspector]
		public GameObject generated;

		// Token: 0x0400093A RID: 2362
		[Token(Token = "0x400093A")]
		[FieldOffset(Offset = "0x1C")]
		public Mesh mesh;

		// Token: 0x0400093B RID: 2363
		[Token(Token = "0x400093B")]
		[FieldOffset(Offset = "0x20")]
		public Material material;

		// Token: 0x0400093C RID: 2364
		[Token(Token = "0x400093C")]
		[FieldOffset(Offset = "0x24")]
		public Vector3 rotation;

		// Token: 0x0400093D RID: 2365
		[Token(Token = "0x400093D")]
		[FieldOffset(Offset = "0x30")]
		public Vector3 scale;

		// Token: 0x0400093E RID: 2366
		[Token(Token = "0x400093E")]
		[FieldOffset(Offset = "0x3C")]
		public float DurationInSecond;
	}
}
