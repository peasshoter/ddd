using System;
using Il2CppDummyDll;
using SpMsh;
using UnityEngine;

// Token: 0x02000046 RID: 70
[Token(Token = "0x2000046")]
public class BarLine : MonoBehaviour
{
	// Token: 0x17000022 RID: 34
	// (get) Token: 0x06000167 RID: 359 RVA: 0x00002568 File Offset: 0x00000768
	// (set) Token: 0x06000168 RID: 360 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x17000022")]
	public float Width
	{
		[Token(Token = "0x6000167")]
		[Address(RVA = "0x1C10E0", Offset = "0x1C00E0", VA = "0x101C10E0")]
		get
		{
			return 0f;
		}
		[Token(Token = "0x6000168")]
		[Address(RVA = "0x1C1110", Offset = "0x1C0110", VA = "0x101C1110")]
		set
		{
		}
	}

	// Token: 0x06000169 RID: 361 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000169")]
	[Address(RVA = "0x1C0DA0", Offset = "0x1BFDA0", VA = "0x101C0DA0")]
	public void Init(int step, float rgb = 0.2f, float a = 0.6f)
	{
	}

	// Token: 0x0600016A RID: 362 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600016A")]
	[Address(RVA = "0x1C0E50", Offset = "0x1BFE50", VA = "0x101C0E50")]
	public void Move(float distance, Spl[] refer)
	{
	}

	// Token: 0x0600016B RID: 363 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600016B")]
	[Address(RVA = "0x1C10C0", Offset = "0x1C00C0", VA = "0x101C10C0")]
	public BarLine()
	{
	}

	// Token: 0x04000167 RID: 359
	[Token(Token = "0x4000167")]
	[FieldOffset(Offset = "0xC")]
	public Spl m_Spline;

	// Token: 0x04000168 RID: 360
	[Token(Token = "0x4000168")]
	[FieldOffset(Offset = "0x10")]
	public LineRenderer lineRenderer;

	// Token: 0x04000169 RID: 361
	[Token(Token = "0x4000169")]
	[FieldOffset(Offset = "0x14")]
	private int Step;
}
