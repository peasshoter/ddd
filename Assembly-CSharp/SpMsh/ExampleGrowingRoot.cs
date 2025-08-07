using System;
using Il2CppDummyDll;
using UnityEngine;

namespace SpMsh
{
	// Token: 0x0200016D RID: 365
	[Token(Token = "0x200016D")]
	[ExecuteInEditMode]
	[RequireComponent(typeof(Spl))]
	public class ExampleGrowingRoot : MonoBehaviour
	{
		// Token: 0x06000958 RID: 2392 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000958")]
		[Address(RVA = "0x2BAF60", Offset = "0x2B9F60", VA = "0x102BAF60")]
		private void OnEnable()
		{
		}

		// Token: 0x06000959 RID: 2393 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000959")]
		[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160")]
		private void OnDisable()
		{
		}

		// Token: 0x0600095A RID: 2394 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600095A")]
		[Address(RVA = "0x2BAF80", Offset = "0x2B9F80", VA = "0x102BAF80")]
		private void OnValidate()
		{
		}

		// Token: 0x0600095B RID: 2395 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600095B")]
		[Address(RVA = "0x2BAA80", Offset = "0x2B9A80", VA = "0x102BAA80")]
		private void Update()
		{
		}

		// Token: 0x0600095C RID: 2396 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600095C")]
		[Address(RVA = "0x2BAA80", Offset = "0x2B9A80", VA = "0x102BAA80")]
		private void EditorUpdate()
		{
		}

		// Token: 0x0600095D RID: 2397 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600095D")]
		[Address(RVA = "0x2BA730", Offset = "0x2B9730", VA = "0x102BA730")]
		private void Contort()
		{
		}

		// Token: 0x0600095E RID: 2398 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600095E")]
		[Address(RVA = "0x2BAAE0", Offset = "0x2B9AE0", VA = "0x102BAAE0")]
		private void Init()
		{
		}

		// Token: 0x0600095F RID: 2399 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600095F")]
		[Address(RVA = "0x2BAF90", Offset = "0x2B9F90", VA = "0x102BAF90")]
		public ExampleGrowingRoot()
		{
		}

		// Token: 0x04000944 RID: 2372
		[Token(Token = "0x4000944")]
		[FieldOffset(Offset = "0xC")]
		private GameObject generated;

		// Token: 0x04000945 RID: 2373
		[Token(Token = "0x4000945")]
		[FieldOffset(Offset = "0x10")]
		private Spl spline;

		// Token: 0x04000946 RID: 2374
		[Token(Token = "0x4000946")]
		[FieldOffset(Offset = "0x14")]
		private float rate;

		// Token: 0x04000947 RID: 2375
		[Token(Token = "0x4000947")]
		[FieldOffset(Offset = "0x18")]
		private MeshBender meshBender;

		// Token: 0x04000948 RID: 2376
		[Token(Token = "0x4000948")]
		[FieldOffset(Offset = "0x1C")]
		public Mesh mesh;

		// Token: 0x04000949 RID: 2377
		[Token(Token = "0x4000949")]
		[FieldOffset(Offset = "0x20")]
		public Material material;

		// Token: 0x0400094A RID: 2378
		[Token(Token = "0x400094A")]
		[FieldOffset(Offset = "0x24")]
		public Vector3 rotation;

		// Token: 0x0400094B RID: 2379
		[Token(Token = "0x400094B")]
		[FieldOffset(Offset = "0x30")]
		public Vector3 scale;

		// Token: 0x0400094C RID: 2380
		[Token(Token = "0x400094C")]
		[FieldOffset(Offset = "0x3C")]
		public float startScale;

		// Token: 0x0400094D RID: 2381
		[Token(Token = "0x400094D")]
		[FieldOffset(Offset = "0x40")]
		public float DurationInSecond;
	}
}
