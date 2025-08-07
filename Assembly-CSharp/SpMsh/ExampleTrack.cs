using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace SpMsh
{
	// Token: 0x02000170 RID: 368
	[Token(Token = "0x2000170")]
	[ExecuteInEditMode]
	[DisallowMultipleComponent]
	[SelectionBase]
	public class ExampleTrack : MonoBehaviour
	{
		// Token: 0x0600096B RID: 2411 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600096B")]
		[Address(RVA = "0x2BCCA0", Offset = "0x2BBCA0", VA = "0x102BCCA0")]
		private void OnEnable()
		{
		}

		// Token: 0x0600096C RID: 2412 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600096C")]
		[Address(RVA = "0x2BCFB0", Offset = "0x2BBFB0", VA = "0x102BCFB0")]
		private void OnValidate()
		{
		}

		// Token: 0x0600096D RID: 2413 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600096D")]
		[Address(RVA = "0x2BD130", Offset = "0x2BC130", VA = "0x102BD130")]
		private void Update()
		{
		}

		// Token: 0x0600096E RID: 2414 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600096E")]
		[Address(RVA = "0x2BC1B0", Offset = "0x2BB1B0", VA = "0x102BC1B0")]
		public void CreateMeshes()
		{
		}

		// Token: 0x0600096F RID: 2415 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600096F")]
		[Address(RVA = "0x2BD170", Offset = "0x2BC170", VA = "0x102BD170")]
		public ExampleTrack()
		{
		}

		// Token: 0x0400095E RID: 2398
		[Token(Token = "0x400095E")]
		[FieldOffset(Offset = "0xC")]
		private GameObject generated;

		// Token: 0x0400095F RID: 2399
		[Token(Token = "0x400095F")]
		[FieldOffset(Offset = "0x10")]
		private Spl spline;

		// Token: 0x04000960 RID: 2400
		[Token(Token = "0x4000960")]
		[FieldOffset(Offset = "0x14")]
		private bool toUpdate;

		// Token: 0x04000961 RID: 2401
		[Token(Token = "0x4000961")]
		[FieldOffset(Offset = "0x18")]
		public System.Collections.Generic.List<TrackSegment> segments;

		// Token: 0x04000962 RID: 2402
		[Token(Token = "0x4000962")]
		[FieldOffset(Offset = "0x1C")]
		public bool updateInPlayMode;
	}
}
