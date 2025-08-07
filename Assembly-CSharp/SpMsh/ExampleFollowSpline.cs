using System;
using Il2CppDummyDll;
using UnityEngine;

namespace SpMsh
{
	// Token: 0x0200016C RID: 364
	[Token(Token = "0x200016C")]
	[ExecuteInEditMode]
	[RequireComponent(typeof(Spl))]
	public class ExampleFollowSpline : MonoBehaviour
	{
		// Token: 0x06000952 RID: 2386 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000952")]
		[Address(RVA = "0x2BA330", Offset = "0x2B9330", VA = "0x102BA330")]
		private void OnEnable()
		{
		}

		// Token: 0x06000953 RID: 2387 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000953")]
		[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160")]
		private void OnDisable()
		{
		}

		// Token: 0x06000954 RID: 2388 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000954")]
		[Address(RVA = "0x2B9CE0", Offset = "0x2B8CE0", VA = "0x102B9CE0")]
		private void EditorUpdate()
		{
		}

		// Token: 0x06000955 RID: 2389 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000955")]
		[Address(RVA = "0x2BA480", Offset = "0x2B9480", VA = "0x102BA480")]
		private void PlaceFollower()
		{
		}

		// Token: 0x06000956 RID: 2390 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000956")]
		[Address(RVA = "0x2B9D40", Offset = "0x2B8D40", VA = "0x102B9D40")]
		private void OnDrawGizmos()
		{
		}

		// Token: 0x06000957 RID: 2391 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000957")]
		[Address(RVA = "0x1C0B60", Offset = "0x1BFB60", VA = "0x101C0B60")]
		public ExampleFollowSpline()
		{
		}

		// Token: 0x0400093F RID: 2367
		[Token(Token = "0x400093F")]
		[FieldOffset(Offset = "0xC")]
		private GameObject generated;

		// Token: 0x04000940 RID: 2368
		[Token(Token = "0x4000940")]
		[FieldOffset(Offset = "0x10")]
		private Spl spline;

		// Token: 0x04000941 RID: 2369
		[Token(Token = "0x4000941")]
		[FieldOffset(Offset = "0x14")]
		private float rate;

		// Token: 0x04000942 RID: 2370
		[Token(Token = "0x4000942")]
		[FieldOffset(Offset = "0x18")]
		public GameObject Follower;

		// Token: 0x04000943 RID: 2371
		[Token(Token = "0x4000943")]
		[FieldOffset(Offset = "0x1C")]
		public float DurationInSecond;
	}
}
