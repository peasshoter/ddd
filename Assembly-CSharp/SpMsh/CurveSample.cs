using System;
using Il2CppDummyDll;
using UnityEngine;

namespace SpMsh
{
	// Token: 0x02000164 RID: 356
	[Token(Token = "0x2000164")]
	public struct CurveSample
	{
		// Token: 0x170000BB RID: 187
		// (get) Token: 0x06000912 RID: 2322 RVA: 0x00003258 File Offset: 0x00001458
		[Token(Token = "0x170000BB")]
		public Quaternion Rotation
		{
			[Token(Token = "0x6000912")]
			[Address(RVA = "0x29F8D0", Offset = "0x29E8D0", VA = "0x1029F8D0")]
			get
			{
				return default(Quaternion);
			}
		}

		// Token: 0x06000913 RID: 2323 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000913")]
		[Address(RVA = "0x29F830", Offset = "0x29E830", VA = "0x1029F830")]
		public CurveSample(Vector3 location, Vector3 tangent, Vector3 up, Vector2 scale, float roll, float distanceInCurve, float timeInCurve, CubicBezierCurve curve)
		{
		}

		// Token: 0x06000914 RID: 2324 RVA: 0x00003270 File Offset: 0x00001470
		[Token(Token = "0x6000914")]
		[Address(RVA = "0x29ED10", Offset = "0x29DD10", VA = "0x1029ED10", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x06000915 RID: 2325 RVA: 0x00003288 File Offset: 0x00001488
		[Token(Token = "0x6000915")]
		[Address(RVA = "0x29F4D0", Offset = "0x29E4D0", VA = "0x1029F4D0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06000916 RID: 2326 RVA: 0x000032A0 File Offset: 0x000014A0
		[Token(Token = "0x6000916")]
		[Address(RVA = "0x29FB20", Offset = "0x29EB20", VA = "0x1029FB20")]
		public static bool operator ==(CurveSample cs1, CurveSample cs2)
		{
			return default(bool);
		}

		// Token: 0x06000917 RID: 2327 RVA: 0x000032B8 File Offset: 0x000014B8
		[Token(Token = "0x6000917")]
		[Address(RVA = "0x29FBA0", Offset = "0x29EBA0", VA = "0x1029FBA0")]
		public static bool operator !=(CurveSample cs1, CurveSample cs2)
		{
			return default(bool);
		}

		// Token: 0x06000918 RID: 2328 RVA: 0x000032D0 File Offset: 0x000014D0
		[Token(Token = "0x6000918")]
		[Address(RVA = "0x29F550", Offset = "0x29E550", VA = "0x1029F550")]
		public static CurveSample Lerp(CurveSample a, CurveSample b, float t)
		{
			return default(CurveSample);
		}

		// Token: 0x06000919 RID: 2329 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000919")]
		[Address(RVA = "0x29F060", Offset = "0x29E060", VA = "0x1029F060")]
		public MeshVertex GetBent(MeshVertex vert)
		{
			return null;
		}

		// Token: 0x04000913 RID: 2323
		[Token(Token = "0x4000913")]
		[FieldOffset(Offset = "0x0")]
		public readonly Vector3 location;

		// Token: 0x04000914 RID: 2324
		[Token(Token = "0x4000914")]
		[FieldOffset(Offset = "0xC")]
		public readonly Vector3 tangent;

		// Token: 0x04000915 RID: 2325
		[Token(Token = "0x4000915")]
		[FieldOffset(Offset = "0x18")]
		public readonly Vector3 up;

		// Token: 0x04000916 RID: 2326
		[Token(Token = "0x4000916")]
		[FieldOffset(Offset = "0x24")]
		public readonly Vector2 scale;

		// Token: 0x04000917 RID: 2327
		[Token(Token = "0x4000917")]
		[FieldOffset(Offset = "0x2C")]
		public readonly float roll;

		// Token: 0x04000918 RID: 2328
		[Token(Token = "0x4000918")]
		[FieldOffset(Offset = "0x30")]
		public readonly float distanceInCurve;

		// Token: 0x04000919 RID: 2329
		[Token(Token = "0x4000919")]
		[FieldOffset(Offset = "0x34")]
		public readonly float timeInCurve;

		// Token: 0x0400091A RID: 2330
		[Token(Token = "0x400091A")]
		[FieldOffset(Offset = "0x38")]
		public readonly CubicBezierCurve curve;

		// Token: 0x0400091B RID: 2331
		[Token(Token = "0x400091B")]
		[FieldOffset(Offset = "0x3C")]
		private Quaternion rotation;
	}
}
