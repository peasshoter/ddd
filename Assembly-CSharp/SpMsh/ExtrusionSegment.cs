using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace SpMsh
{
	// Token: 0x02000175 RID: 373
	[Token(Token = "0x2000175")]
	[RequireComponent(typeof(MeshRenderer))]
	[ExecuteInEditMode]
	[RequireComponent(typeof(MeshFilter))]
	[DisallowMultipleComponent]
	public class ExtrusionSegment : MonoBehaviour
	{
		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x0600097E RID: 2430 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x0600097F RID: 2431 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000C5")]
		public System.Collections.Generic.List<ExtrusionSegment.Vertex> ShapeVertices
		{
			[Token(Token = "0x600097E")]
			[Address(RVA = "0x1FBBC0", Offset = "0x1FABC0", VA = "0x101FBBC0")]
			get
			{
				return null;
			}
			[Token(Token = "0x600097F")]
			[Address(RVA = "0x2BE510", Offset = "0x2BD510", VA = "0x102BE510")]
			set
			{
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000980 RID: 2432 RVA: 0x000033D8 File Offset: 0x000015D8
		// (set) Token: 0x06000981 RID: 2433 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000C6")]
		public float TextureScale
		{
			[Token(Token = "0x6000980")]
			[Address(RVA = "0x2BE480", Offset = "0x2BD480", VA = "0x102BE480")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000981")]
			[Address(RVA = "0x2BE550", Offset = "0x2BD550", VA = "0x102BE550")]
			set
			{
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000982 RID: 2434 RVA: 0x000033F0 File Offset: 0x000015F0
		// (set) Token: 0x06000983 RID: 2435 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000C7")]
		public float TextureOffset
		{
			[Token(Token = "0x6000982")]
			[Address(RVA = "0x2BE470", Offset = "0x2BD470", VA = "0x102BE470")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000983")]
			[Address(RVA = "0x2BE530", Offset = "0x2BD530", VA = "0x102BE530")]
			set
			{
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06000984 RID: 2436 RVA: 0x00003408 File Offset: 0x00001608
		// (set) Token: 0x06000985 RID: 2437 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000C8")]
		public float SampleSpacing
		{
			[Token(Token = "0x6000984")]
			[Address(RVA = "0x2BE460", Offset = "0x2BD460", VA = "0x102BE460")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000985")]
			[Address(RVA = "0x2BE490", Offset = "0x2BD490", VA = "0x102BE490")]
			set
			{
			}
		}

		// Token: 0x06000986 RID: 2438 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000986")]
		[Address(RVA = "0x2BDF30", Offset = "0x2BCF30", VA = "0x102BDF30")]
		private void OnEnable()
		{
		}

		// Token: 0x06000987 RID: 2439 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000987")]
		[Address(RVA = "0x2BE2B0", Offset = "0x2BD2B0", VA = "0x102BE2B0")]
		public void SetInterval(CubicBezierCurve curve)
		{
		}

		// Token: 0x06000988 RID: 2440 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000988")]
		[Address(RVA = "0x2BE000", Offset = "0x2BD000", VA = "0x102BE000")]
		public void SetInterval(Spl spline, float intervalStart, float intervalEnd = 0f)
		{
		}

		// Token: 0x06000989 RID: 2441 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000989")]
		[Address(RVA = "0x2BDFF0", Offset = "0x2BCFF0", VA = "0x102BDFF0")]
		private void SetDirty()
		{
		}

		// Token: 0x0600098A RID: 2442 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600098A")]
		[Address(RVA = "0x2BD1E0", Offset = "0x2BC1E0", VA = "0x102BD1E0")]
		private void LateUpdate()
		{
		}

		// Token: 0x0600098B RID: 2443 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600098B")]
		[Address(RVA = "0x2BD1E0", Offset = "0x2BC1E0", VA = "0x102BD1E0")]
		public void ComputeIfNeeded()
		{
		}

		// Token: 0x0600098C RID: 2444 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600098C")]
		[Address(RVA = "0x2BDC20", Offset = "0x2BCC20", VA = "0x102BDC20")]
		private System.Collections.Generic.List<CurveSample> GetPath()
		{
			return null;
		}

		// Token: 0x0600098D RID: 2445 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600098D")]
		[Address(RVA = "0x2BD200", Offset = "0x2BC200", VA = "0x102BD200")]
		public void Compute()
		{
		}

		// Token: 0x0600098E RID: 2446 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600098E")]
		[Address(RVA = "0x2BE3E0", Offset = "0x2BD3E0", VA = "0x102BE3E0")]
		public ExtrusionSegment()
		{
		}

		// Token: 0x04000974 RID: 2420
		[Token(Token = "0x4000974")]
		[FieldOffset(Offset = "0xC")]
		private bool isDirty;

		// Token: 0x04000975 RID: 2421
		[Token(Token = "0x4000975")]
		[FieldOffset(Offset = "0x10")]
		private MeshFilter mf;

		// Token: 0x04000976 RID: 2422
		[Token(Token = "0x4000976")]
		[FieldOffset(Offset = "0x14")]
		private Mesh result;

		// Token: 0x04000977 RID: 2423
		[Token(Token = "0x4000977")]
		[FieldOffset(Offset = "0x18")]
		private bool useSpline;

		// Token: 0x04000978 RID: 2424
		[Token(Token = "0x4000978")]
		[FieldOffset(Offset = "0x1C")]
		private CubicBezierCurve curve;

		// Token: 0x04000979 RID: 2425
		[Token(Token = "0x4000979")]
		[FieldOffset(Offset = "0x20")]
		private Spl spline;

		// Token: 0x0400097A RID: 2426
		[Token(Token = "0x400097A")]
		[FieldOffset(Offset = "0x24")]
		private float intervalStart;

		// Token: 0x0400097B RID: 2427
		[Token(Token = "0x400097B")]
		[FieldOffset(Offset = "0x28")]
		private float intervalEnd;

		// Token: 0x0400097C RID: 2428
		[Token(Token = "0x400097C")]
		[FieldOffset(Offset = "0x2C")]
		private System.Collections.Generic.List<ExtrusionSegment.Vertex> shapeVertices;

		// Token: 0x0400097D RID: 2429
		[Token(Token = "0x400097D")]
		[FieldOffset(Offset = "0x30")]
		private float textureScale;

		// Token: 0x0400097E RID: 2430
		[Token(Token = "0x400097E")]
		[FieldOffset(Offset = "0x34")]
		private float textureOffset;

		// Token: 0x0400097F RID: 2431
		[Token(Token = "0x400097F")]
		[FieldOffset(Offset = "0x38")]
		private float sampleSpacing;

		// Token: 0x02000176 RID: 374
		[Token(Token = "0x2000176")]
		[System.Serializable]
		public class Vertex
		{
			// Token: 0x0600098F RID: 2447 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600098F")]
			[Address(RVA = "0x2CCB00", Offset = "0x2CBB00", VA = "0x102CCB00")]
			public Vertex(Vector2 point, Vector2 normal, float uCoord)
			{
			}

			// Token: 0x06000990 RID: 2448 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000990")]
			[Address(RVA = "0x2CCAB0", Offset = "0x2CBAB0", VA = "0x102CCAB0")]
			public Vertex(ExtrusionSegment.Vertex other)
			{
			}

			// Token: 0x04000980 RID: 2432
			[Token(Token = "0x4000980")]
			[FieldOffset(Offset = "0x8")]
			public Vector2 point;

			// Token: 0x04000981 RID: 2433
			[Token(Token = "0x4000981")]
			[FieldOffset(Offset = "0x10")]
			public Vector2 normal;

			// Token: 0x04000982 RID: 2434
			[Token(Token = "0x4000982")]
			[FieldOffset(Offset = "0x18")]
			public float uCoord;
		}
	}
}
