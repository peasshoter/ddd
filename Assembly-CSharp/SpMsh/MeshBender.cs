using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace SpMsh
{
	// Token: 0x02000178 RID: 376
	[Token(Token = "0x2000178")]
	[ExecuteInEditMode]
	[DisallowMultipleComponent]
	[RequireComponent(typeof(MeshFilter))]
	public class MeshBender : MonoBehaviour
	{
		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x06000996 RID: 2454 RVA: 0x00003468 File Offset: 0x00001668
		// (set) Token: 0x06000997 RID: 2455 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000C9")]
		public SourceMesh Source
		{
			[Token(Token = "0x6000996")]
			[Address(RVA = "0x2C0A70", Offset = "0x2BFA70", VA = "0x102C0A70")]
			get
			{
				return default(SourceMesh);
			}
			[Token(Token = "0x6000997")]
			[Address(RVA = "0x2C0AD0", Offset = "0x2BFAD0", VA = "0x102C0AD0")]
			set
			{
			}
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06000998 RID: 2456 RVA: 0x00003480 File Offset: 0x00001680
		// (set) Token: 0x06000999 RID: 2457 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000CA")]
		public MeshBender.FillingMode Mode
		{
			[Token(Token = "0x6000998")]
			[Address(RVA = "0x2C0A60", Offset = "0x2BFA60", VA = "0x102C0A60")]
			get
			{
				return MeshBender.FillingMode.Once;
			}
			[Token(Token = "0x6000999")]
			[Address(RVA = "0x2C0AB0", Offset = "0x2BFAB0", VA = "0x102C0AB0")]
			set
			{
			}
		}

		// Token: 0x0600099A RID: 2458 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600099A")]
		[Address(RVA = "0x2C08B0", Offset = "0x2BF8B0", VA = "0x102C08B0")]
		public void SetInterval(CubicBezierCurve curve)
		{
		}

		// Token: 0x0600099B RID: 2459 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600099B")]
		[Address(RVA = "0x2C0600", Offset = "0x2BF600", VA = "0x102C0600")]
		public void SetInterval(Spl spline, float intervalStart, float intervalEnd = 0f)
		{
		}

		// Token: 0x0600099C RID: 2460 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600099C")]
		[Address(RVA = "0x2C04B0", Offset = "0x2BF4B0", VA = "0x102C04B0")]
		private void OnEnable()
		{
		}

		// Token: 0x0600099D RID: 2461 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600099D")]
		[Address(RVA = "0x2BE710", Offset = "0x2BD710", VA = "0x102BE710")]
		private void LateUpdate()
		{
		}

		// Token: 0x0600099E RID: 2462 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600099E")]
		[Address(RVA = "0x2BE710", Offset = "0x2BD710", VA = "0x102BE710")]
		public void ComputeIfNeeded()
		{
		}

		// Token: 0x0600099F RID: 2463 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600099F")]
		[Address(RVA = "0x2BDFF0", Offset = "0x2BCFF0", VA = "0x102BDFF0")]
		private void SetDirty()
		{
		}

		// Token: 0x060009A0 RID: 2464 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009A0")]
		[Address(RVA = "0x2BE760", Offset = "0x2BD760", VA = "0x102BE760")]
		private void Compute()
		{
		}

		// Token: 0x060009A1 RID: 2465 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009A1")]
		[Address(RVA = "0x2C0430", Offset = "0x2BF430", VA = "0x102C0430")]
		private void OnDestroy()
		{
		}

		// Token: 0x060009A2 RID: 2466 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009A2")]
		[Address(RVA = "0x2BE7B0", Offset = "0x2BD7B0", VA = "0x102BE7B0")]
		private void FillOnce()
		{
		}

		// Token: 0x060009A3 RID: 2467 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009A3")]
		[Address(RVA = "0x2BEE80", Offset = "0x2BDE80", VA = "0x102BEE80")]
		private void FillRepeat()
		{
		}

		// Token: 0x060009A4 RID: 2468 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009A4")]
		[Address(RVA = "0x2BFA20", Offset = "0x2BEA20", VA = "0x102BFA20")]
		private void FillStretch()
		{
		}

		// Token: 0x060009A5 RID: 2469 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009A5")]
		[Address(RVA = "0x2C09E0", Offset = "0x2BF9E0", VA = "0x102C09E0")]
		public MeshBender()
		{
		}

		// Token: 0x04000987 RID: 2439
		[Token(Token = "0x4000987")]
		[FieldOffset(Offset = "0xC")]
		private bool isDirty;

		// Token: 0x04000988 RID: 2440
		[Token(Token = "0x4000988")]
		[FieldOffset(Offset = "0x10")]
		private Mesh result;

		// Token: 0x04000989 RID: 2441
		[Token(Token = "0x4000989")]
		[FieldOffset(Offset = "0x14")]
		private bool useSpline;

		// Token: 0x0400098A RID: 2442
		[Token(Token = "0x400098A")]
		[FieldOffset(Offset = "0x18")]
		private Spl spline;

		// Token: 0x0400098B RID: 2443
		[Token(Token = "0x400098B")]
		[FieldOffset(Offset = "0x1C")]
		private float intervalStart;

		// Token: 0x0400098C RID: 2444
		[Token(Token = "0x400098C")]
		[FieldOffset(Offset = "0x20")]
		private float intervalEnd;

		// Token: 0x0400098D RID: 2445
		[Token(Token = "0x400098D")]
		[FieldOffset(Offset = "0x24")]
		private CubicBezierCurve curve;

		// Token: 0x0400098E RID: 2446
		[Token(Token = "0x400098E")]
		[FieldOffset(Offset = "0x28")]
		private System.Collections.Generic.Dictionary<float, CurveSample> sampleCache;

		// Token: 0x0400098F RID: 2447
		[Token(Token = "0x400098F")]
		[FieldOffset(Offset = "0x2C")]
		private SourceMesh source;

		// Token: 0x04000990 RID: 2448
		[Token(Token = "0x4000990")]
		[FieldOffset(Offset = "0x68")]
		private MeshBender.FillingMode mode;

		// Token: 0x02000179 RID: 377
		[Token(Token = "0x2000179")]
		public enum FillingMode
		{
			// Token: 0x04000992 RID: 2450
			[Token(Token = "0x4000992")]
			Once,
			// Token: 0x04000993 RID: 2451
			[Token(Token = "0x4000993")]
			Repeat,
			// Token: 0x04000994 RID: 2452
			[Token(Token = "0x4000994")]
			StretchToInterval
		}
	}
}
