using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace SpMsh
{
	// Token: 0x0200017D RID: 381
	[Token(Token = "0x200017D")]
	[ExecuteInEditMode]
	[RequireComponent(typeof(Spl))]
	public class SplineExtrusion : MonoBehaviour
	{
		// Token: 0x060009C2 RID: 2498 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009C2")]
		[Address(RVA = "0x2CA310", Offset = "0x2C9310", VA = "0x102CA310")]
		private void Reset()
		{
		}

		// Token: 0x060009C3 RID: 2499 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009C3")]
		[Address(RVA = "0x2CA300", Offset = "0x2C9300", VA = "0x102CA300")]
		private void OnValidate()
		{
		}

		// Token: 0x060009C4 RID: 2500 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009C4")]
		[Address(RVA = "0x2CA150", Offset = "0x2C9150", VA = "0x102CA150")]
		private void OnEnable()
		{
		}

		// Token: 0x060009C5 RID: 2501 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009C5")]
		[Address(RVA = "0x2CA4A0", Offset = "0x2C94A0", VA = "0x102CA4A0")]
		private void Update()
		{
		}

		// Token: 0x060009C6 RID: 2502 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009C6")]
		[Address(RVA = "0x2C9B00", Offset = "0x2C8B00", VA = "0x102C9B00")]
		private void GenerateMesh()
		{
		}

		// Token: 0x060009C7 RID: 2503 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009C7")]
		[Address(RVA = "0x2CA300", Offset = "0x2C9300", VA = "0x102CA300")]
		public void SetToUpdate()
		{
		}

		// Token: 0x060009C8 RID: 2504 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009C8")]
		[Address(RVA = "0x2CA4C0", Offset = "0x2C94C0", VA = "0x102CA4C0")]
		public SplineExtrusion()
		{
		}

		// Token: 0x040009A7 RID: 2471
		[Token(Token = "0x40009A7")]
		[FieldOffset(Offset = "0xC")]
		private Spl spline;

		// Token: 0x040009A8 RID: 2472
		[Token(Token = "0x40009A8")]
		[FieldOffset(Offset = "0x10")]
		private bool toUpdate;

		// Token: 0x040009A9 RID: 2473
		[Token(Token = "0x40009A9")]
		[FieldOffset(Offset = "0x14")]
		private GameObject generated;

		// Token: 0x040009AA RID: 2474
		[Token(Token = "0x40009AA")]
		[FieldOffset(Offset = "0x18")]
		public System.Collections.Generic.List<ExtrusionSegment.Vertex> shapeVertices;

		// Token: 0x040009AB RID: 2475
		[Token(Token = "0x40009AB")]
		[FieldOffset(Offset = "0x1C")]
		public Material material;

		// Token: 0x040009AC RID: 2476
		[Token(Token = "0x40009AC")]
		[FieldOffset(Offset = "0x20")]
		public float textureScale;

		// Token: 0x040009AD RID: 2477
		[Token(Token = "0x40009AD")]
		[FieldOffset(Offset = "0x24")]
		public float sampleSpacing;
	}
}
