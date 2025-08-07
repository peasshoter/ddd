using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

namespace SpMsh
{
	// Token: 0x02000163 RID: 355
	[Token(Token = "0x2000163")]
	[System.Serializable]
	public class CubicBezierCurve
	{
		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000901 RID: 2305 RVA: 0x00003150 File Offset: 0x00001350
		// (set) Token: 0x06000902 RID: 2306 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000BA")]
		public float Length
		{
			[Token(Token = "0x6000901")]
			[Address(RVA = "0x205D80", Offset = "0x204D80", VA = "0x10205D80")]
			[System.Runtime.CompilerServices.CompilerGenerated]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000902")]
			[Address(RVA = "0x205DB0", Offset = "0x204DB0", VA = "0x10205DB0")]
			[System.Runtime.CompilerServices.CompilerGenerated]
			private set
			{
			}
		}

		// Token: 0x06000903 RID: 2307 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000903")]
		[Address(RVA = "0x29EBD0", Offset = "0x29DBD0", VA = "0x1029EBD0")]
		public CubicBezierCurve(SpNode n1, SpNode n2)
		{
		}

		// Token: 0x06000904 RID: 2308 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000904")]
		[Address(RVA = "0x29CE10", Offset = "0x29BE10", VA = "0x1029CE10")]
		public void ConnectStart(SpNode n1)
		{
		}

		// Token: 0x06000905 RID: 2309 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000905")]
		[Address(RVA = "0x29CD50", Offset = "0x29BD50", VA = "0x1029CD50")]
		public void ConnectEnd(SpNode n2)
		{
		}

		// Token: 0x06000906 RID: 2310 RVA: 0x00003168 File Offset: 0x00001368
		[Token(Token = "0x6000906")]
		[Address(RVA = "0x29D120", Offset = "0x29C120", VA = "0x1029D120")]
		public Vector3 GetInverseDirection()
		{
			return default(Vector3);
		}

		// Token: 0x06000907 RID: 2311 RVA: 0x00003180 File Offset: 0x00001380
		[Token(Token = "0x6000907")]
		[Address(RVA = "0x29D1B0", Offset = "0x29C1B0", VA = "0x1029D1B0")]
		private Vector3 GetLocation(float t)
		{
			return default(Vector3);
		}

		// Token: 0x06000908 RID: 2312 RVA: 0x00003198 File Offset: 0x00001398
		[Token(Token = "0x6000908")]
		[Address(RVA = "0x29E920", Offset = "0x29D920", VA = "0x1029E920")]
		private Vector3 GetTangent(float t)
		{
			return default(Vector3);
		}

		// Token: 0x06000909 RID: 2313 RVA: 0x000031B0 File Offset: 0x000013B0
		[Token(Token = "0x6000909")]
		[Address(RVA = "0x29EB10", Offset = "0x29DB10", VA = "0x1029EB10")]
		private Vector3 GetUp(float t)
		{
			return default(Vector3);
		}

		// Token: 0x0600090A RID: 2314 RVA: 0x000031C8 File Offset: 0x000013C8
		[Token(Token = "0x600090A")]
		[Address(RVA = "0x29E8A0", Offset = "0x29D8A0", VA = "0x1029E8A0")]
		private Vector2 GetScale(float t)
		{
			return default(Vector2);
		}

		// Token: 0x0600090B RID: 2315 RVA: 0x000031E0 File Offset: 0x000013E0
		[Token(Token = "0x600090B")]
		[Address(RVA = "0x29DC40", Offset = "0x29CC40", VA = "0x1029DC40")]
		private float GetRoll(float t)
		{
			return 0f;
		}

		// Token: 0x0600090C RID: 2316 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600090C")]
		[Address(RVA = "0x29C9B0", Offset = "0x29B9B0", VA = "0x1029C9B0")]
		private void ComputeSamples(object sender, System.EventArgs e)
		{
		}

		// Token: 0x0600090D RID: 2317 RVA: 0x000031F8 File Offset: 0x000013F8
		[Token(Token = "0x600090D")]
		[Address(RVA = "0x29CED0", Offset = "0x29BED0", VA = "0x1029CED0")]
		private CurveSample CreateSample(float distance, float time)
		{
			return default(CurveSample);
		}

		// Token: 0x0600090E RID: 2318 RVA: 0x00003210 File Offset: 0x00001410
		[Token(Token = "0x600090E")]
		[Address(RVA = "0x29E2B0", Offset = "0x29D2B0", VA = "0x1029E2B0")]
		public CurveSample GetSample(float time)
		{
			return default(CurveSample);
		}

		// Token: 0x0600090F RID: 2319 RVA: 0x00003228 File Offset: 0x00001428
		[Token(Token = "0x600090F")]
		[Address(RVA = "0x29DCA0", Offset = "0x29CCA0", VA = "0x1029DCA0")]
		public CurveSample GetSampleAtDistance(float d)
		{
			return default(CurveSample);
		}

		// Token: 0x06000910 RID: 2320 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000910")]
		[Address(RVA = "0x29C920", Offset = "0x29B920", VA = "0x1029C920")]
		private static void AssertTimeInBounds(float time)
		{
		}

		// Token: 0x06000911 RID: 2321 RVA: 0x00003240 File Offset: 0x00001440
		[Token(Token = "0x6000911")]
		[Address(RVA = "0x29D370", Offset = "0x29C370", VA = "0x1029D370")]
		public CurveSample GetProjectionSample(Vector3 pointToProject)
		{
			return default(CurveSample);
		}

		// Token: 0x0400090C RID: 2316
		[Token(Token = "0x400090C")]
		private const int STEP_COUNT = 30;

		// Token: 0x0400090D RID: 2317
		[Token(Token = "0x400090D")]
		private const float T_STEP = 0.0333333351f;

		// Token: 0x0400090E RID: 2318
		[Token(Token = "0x400090E")]
		[FieldOffset(Offset = "0x8")]
		private readonly System.Collections.Generic.List<CurveSample> samples;

		// Token: 0x0400090F RID: 2319
		[Token(Token = "0x400090F")]
		[FieldOffset(Offset = "0xC")]
		public SpNode n1;

		// Token: 0x04000910 RID: 2320
		[Token(Token = "0x4000910")]
		[FieldOffset(Offset = "0x10")]
		public SpNode n2;

		// Token: 0x04000912 RID: 2322
		[Token(Token = "0x4000912")]
		[FieldOffset(Offset = "0x18")]
		public UnityEvent Changed;
	}
}
