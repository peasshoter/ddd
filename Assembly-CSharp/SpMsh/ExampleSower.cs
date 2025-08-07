using System;
using Il2CppDummyDll;
using UnityEngine;

namespace SpMsh
{
	// Token: 0x0200016E RID: 366
	[Token(Token = "0x200016E")]
	[ExecuteInEditMode]
	[DisallowMultipleComponent]
	[SelectionBase]
	public class ExampleSower : MonoBehaviour
	{
		// Token: 0x06000960 RID: 2400 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000960")]
		[Address(RVA = "0x2BAFC0", Offset = "0x2B9FC0", VA = "0x102BAFC0")]
		private void OnEnable()
		{
		}

		// Token: 0x06000961 RID: 2401 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000961")]
		[Address(RVA = "0x2BB360", Offset = "0x2BA360", VA = "0x102BB360")]
		private void OnValidate()
		{
		}

		// Token: 0x06000962 RID: 2402 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000962")]
		[Address(RVA = "0x2BBB50", Offset = "0x2BAB50", VA = "0x102BBB50")]
		private void Update()
		{
		}

		// Token: 0x06000963 RID: 2403 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000963")]
		[Address(RVA = "0x2BB370", Offset = "0x2BA370", VA = "0x102BB370")]
		public void Sow()
		{
		}

		// Token: 0x06000964 RID: 2404 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000964")]
		[Address(RVA = "0x2BBB70", Offset = "0x2BAB70", VA = "0x102BBB70")]
		public ExampleSower()
		{
		}

		// Token: 0x0400094E RID: 2382
		[Token(Token = "0x400094E")]
		[FieldOffset(Offset = "0xC")]
		private GameObject generated;

		// Token: 0x0400094F RID: 2383
		[Token(Token = "0x400094F")]
		[FieldOffset(Offset = "0x10")]
		private Spl spline;

		// Token: 0x04000950 RID: 2384
		[Token(Token = "0x4000950")]
		[FieldOffset(Offset = "0x14")]
		private bool toUpdate;

		// Token: 0x04000951 RID: 2385
		[Token(Token = "0x4000951")]
		[FieldOffset(Offset = "0x18")]
		public GameObject prefab;

		// Token: 0x04000952 RID: 2386
		[Token(Token = "0x4000952")]
		[FieldOffset(Offset = "0x1C")]
		public float scale;

		// Token: 0x04000953 RID: 2387
		[Token(Token = "0x4000953")]
		[FieldOffset(Offset = "0x20")]
		public float scaleRange;

		// Token: 0x04000954 RID: 2388
		[Token(Token = "0x4000954")]
		[FieldOffset(Offset = "0x24")]
		public float spacing;

		// Token: 0x04000955 RID: 2389
		[Token(Token = "0x4000955")]
		[FieldOffset(Offset = "0x28")]
		public float spacingRange;

		// Token: 0x04000956 RID: 2390
		[Token(Token = "0x4000956")]
		[FieldOffset(Offset = "0x2C")]
		public float offset;

		// Token: 0x04000957 RID: 2391
		[Token(Token = "0x4000957")]
		[FieldOffset(Offset = "0x30")]
		public float offsetRange;

		// Token: 0x04000958 RID: 2392
		[Token(Token = "0x4000958")]
		[FieldOffset(Offset = "0x34")]
		public bool isRandomYaw;

		// Token: 0x04000959 RID: 2393
		[Token(Token = "0x4000959")]
		[FieldOffset(Offset = "0x38")]
		public int randomSeed;
	}
}
