using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace SpMsh
{
	// Token: 0x02000174 RID: 372
	[Token(Token = "0x2000174")]
	[RequireComponent(typeof(Spl))]
	[ExecuteInEditMode]
	public class RopeBuilder : MonoBehaviour
	{
		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000976 RID: 2422 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170000C4")]
		private GameObject Generated
		{
			[Token(Token = "0x6000976")]
			[Address(RVA = "0x2C7360", Offset = "0x2C6360", VA = "0x102C7360")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000977 RID: 2423 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000977")]
		[Address(RVA = "0x2C6A90", Offset = "0x2C5A90", VA = "0x102C6A90")]
		private void OnEnable()
		{
		}

		// Token: 0x06000978 RID: 2424 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000978")]
		[Address(RVA = "0x2BDFF0", Offset = "0x2BCFF0", VA = "0x102BDFF0")]
		private void OnValidate()
		{
		}

		// Token: 0x06000979 RID: 2425 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000979")]
		[Address(RVA = "0x2C7230", Offset = "0x2C6230", VA = "0x102C7230")]
		private void Update()
		{
		}

		// Token: 0x0600097A RID: 2426 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600097A")]
		[Address(RVA = "0x2C6AD0", Offset = "0x2C5AD0", VA = "0x102C6AD0")]
		private void UpdateNodes()
		{
		}

		// Token: 0x0600097B RID: 2427 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600097B")]
		[Address(RVA = "0x2C6E70", Offset = "0x2C5E70", VA = "0x102C6E70")]
		private void UpdateSpline()
		{
		}

		// Token: 0x0600097C RID: 2428 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600097C")]
		[Address(RVA = "0x2C6700", Offset = "0x2C5700", VA = "0x102C6700")]
		private void Generate()
		{
		}

		// Token: 0x0600097D RID: 2429 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600097D")]
		[Address(RVA = "0x2C72F0", Offset = "0x2C62F0", VA = "0x102C72F0")]
		public RopeBuilder()
		{
		}

		// Token: 0x0400096C RID: 2412
		[Token(Token = "0x400096C")]
		[FieldOffset(Offset = "0xC")]
		private bool toUpdate;

		// Token: 0x0400096D RID: 2413
		[Token(Token = "0x400096D")]
		[FieldOffset(Offset = "0x10")]
		private GameObject generated;

		// Token: 0x0400096E RID: 2414
		[Token(Token = "0x400096E")]
		[FieldOffset(Offset = "0x14")]
		private Spl spline;

		// Token: 0x0400096F RID: 2415
		[Token(Token = "0x400096F")]
		[FieldOffset(Offset = "0x18")]
		private GameObject firstSegment;

		// Token: 0x04000970 RID: 2416
		[Token(Token = "0x4000970")]
		[FieldOffset(Offset = "0x1C")]
		[SerializeField]
		public System.Collections.Generic.List<GameObject> wayPoints;

		// Token: 0x04000971 RID: 2417
		[Token(Token = "0x4000971")]
		[FieldOffset(Offset = "0x20")]
		public GameObject segmentPrefab;

		// Token: 0x04000972 RID: 2418
		[Token(Token = "0x4000972")]
		[FieldOffset(Offset = "0x24")]
		public int segmentCount;

		// Token: 0x04000973 RID: 2419
		[Token(Token = "0x4000973")]
		[FieldOffset(Offset = "0x28")]
		public float segmentSpacing;
	}
}
