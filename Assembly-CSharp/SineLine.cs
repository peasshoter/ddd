using System;
using Il2CppDummyDll;
using SpMsh;
using UnityEngine;

// Token: 0x02000071 RID: 113
[Token(Token = "0x2000071")]
public class SineLine : MonoBehaviour
{
	// Token: 0x1700002D RID: 45
	// (get) Token: 0x060002EF RID: 751 RVA: 0x00002730 File Offset: 0x00000930
	// (set) Token: 0x060002F0 RID: 752 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x1700002D")]
	public float Width
	{
		[Token(Token = "0x60002EF")]
		[Address(RVA = "0x243A10", Offset = "0x242A10", VA = "0x10243A10")]
		get
		{
			return 0f;
		}
		[Token(Token = "0x60002F0")]
		[Address(RVA = "0x243A40", Offset = "0x242A40", VA = "0x10243A40")]
		set
		{
		}
	}

	// Token: 0x060002F1 RID: 753 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002F1")]
	[Address(RVA = "0x2430C0", Offset = "0x2420C0", VA = "0x102430C0")]
	private void Awake()
	{
	}

	// Token: 0x060002F2 RID: 754 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002F2")]
	[Address(RVA = "0x243270", Offset = "0x242270", VA = "0x10243270")]
	public void Init(int step, float rgb = 0.2f, float a = 0.6f)
	{
	}

	// Token: 0x060002F3 RID: 755 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002F3")]
	[Address(RVA = "0x243520", Offset = "0x242520", VA = "0x10243520")]
	public void _FixedUpdate(CurveSample[] samples)
	{
	}

	// Token: 0x060002F4 RID: 756 RVA: 0x00002748 File Offset: 0x00000948
	[Token(Token = "0x60002F4")]
	[Address(RVA = "0x2433D0", Offset = "0x2423D0", VA = "0x102433D0")]
	private float Sine(float param)
	{
		return 0f;
	}

	// Token: 0x060002F5 RID: 757 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002F5")]
	[Address(RVA = "0x243100", Offset = "0x242100", VA = "0x10243100")]
	public void Flash()
	{
	}

	// Token: 0x060002F6 RID: 758 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002F6")]
	[Address(RVA = "0x2439D0", Offset = "0x2429D0", VA = "0x102439D0")]
	public SineLine()
	{
	}

	// Token: 0x04000328 RID: 808
	[Token(Token = "0x4000328")]
	[FieldOffset(Offset = "0xC")]
	private int Step;

	// Token: 0x04000329 RID: 809
	[Token(Token = "0x4000329")]
	[FieldOffset(Offset = "0x10")]
	private float Len;

	// Token: 0x0400032A RID: 810
	[Token(Token = "0x400032A")]
	[FieldOffset(Offset = "0x14")]
	public float Speed;

	// Token: 0x0400032B RID: 811
	[Token(Token = "0x400032B")]
	[FieldOffset(Offset = "0x18")]
	public float Amplitude;

	// Token: 0x0400032C RID: 812
	[Token(Token = "0x400032C")]
	[FieldOffset(Offset = "0x1C")]
	public float _SineOffset;

	// Token: 0x0400032D RID: 813
	[Token(Token = "0x400032D")]
	[FieldOffset(Offset = "0x20")]
	public float _SineScaleX;

	// Token: 0x0400032E RID: 814
	[Token(Token = "0x400032E")]
	[FieldOffset(Offset = "0x24")]
	public float _SineScaleY;

	// Token: 0x0400032F RID: 815
	[Token(Token = "0x400032F")]
	[FieldOffset(Offset = "0x28")]
	public float m_PositionX;

	// Token: 0x04000330 RID: 816
	[Token(Token = "0x4000330")]
	[FieldOffset(Offset = "0x2C")]
	private LineRenderer lineRenderer;

	// Token: 0x04000331 RID: 817
	[Token(Token = "0x4000331")]
	[FieldOffset(Offset = "0x30")]
	private Vector3 startPos;

	// Token: 0x04000332 RID: 818
	[Token(Token = "0x4000332")]
	[FieldOffset(Offset = "0x3C")]
	private Vector3 endPos;

	// Token: 0x04000333 RID: 819
	[Token(Token = "0x4000333")]
	[FieldOffset(Offset = "0x48")]
	private float origRgb;

	// Token: 0x04000334 RID: 820
	[Token(Token = "0x4000334")]
	[FieldOffset(Offset = "0x4C")]
	private float origAlpha;
}
