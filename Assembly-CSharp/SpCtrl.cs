using System;
using System.Collections.Generic;
using DG.Tweening;
using Il2CppDummyDll;
using SpMsh;
using UnityEngine;

// Token: 0x02000072 RID: 114
[Token(Token = "0x2000072")]
public class SpCtrl : MonoBehaviour
{
	// Token: 0x060002F9 RID: 761 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002F9")]
	[Address(RVA = "0x243A90", Offset = "0x242A90", VA = "0x10243A90")]
	private void Awake()
	{
	}

	// Token: 0x060002FA RID: 762 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002FA")]
	[Address(RVA = "0x243CD0", Offset = "0x242CD0", VA = "0x10243CD0")]
	public void OnFever(bool fever, float duration)
	{
	}

	// Token: 0x060002FB RID: 763 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002FB")]
	[Address(RVA = "0x243F30", Offset = "0x242F30", VA = "0x10243F30")]
	public void _FixedUpdate()
	{
	}

	// Token: 0x060002FC RID: 764 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002FC")]
	[Address(RVA = "0x2443B0", Offset = "0x2433B0", VA = "0x102443B0")]
	public SpCtrl()
	{
	}

	// Token: 0x04000335 RID: 821
	[Token(Token = "0x4000335")]
	[FieldOffset(Offset = "0xC")]
	public Transform m_Camera1;

	// Token: 0x04000336 RID: 822
	[Token(Token = "0x4000336")]
	[FieldOffset(Offset = "0x10")]
	private Spl m_Spline;

	// Token: 0x04000337 RID: 823
	[Token(Token = "0x4000337")]
	[FieldOffset(Offset = "0x14")]
	private System.Collections.Generic.List<SpNode> m_Notes;

	// Token: 0x04000338 RID: 824
	[Token(Token = "0x4000338")]
	[FieldOffset(Offset = "0x18")]
	private SpNode m_Note3;

	// Token: 0x04000339 RID: 825
	[Token(Token = "0x4000339")]
	[FieldOffset(Offset = "0x1C")]
	public float Twist;

	// Token: 0x0400033A RID: 826
	[Token(Token = "0x400033A")]
	[FieldOffset(Offset = "0x20")]
	public float TwistRelax;

	// Token: 0x0400033B RID: 827
	[Token(Token = "0x400033B")]
	[FieldOffset(Offset = "0x24")]
	public float TwistSpeed;

	// Token: 0x0400033C RID: 828
	[Token(Token = "0x400033C")]
	[FieldOffset(Offset = "0x28")]
	public float _SineOffset;

	// Token: 0x0400033D RID: 829
	[Token(Token = "0x400033D")]
	[FieldOffset(Offset = "0x2C")]
	public float _SineScaleX;

	// Token: 0x0400033E RID: 830
	[Token(Token = "0x400033E")]
	[FieldOffset(Offset = "0x30")]
	public float _SineScaleY;

	// Token: 0x0400033F RID: 831
	[Token(Token = "0x400033F")]
	[FieldOffset(Offset = "0x34")]
	private Quaternion origRotation;

	// Token: 0x04000340 RID: 832
	[Token(Token = "0x4000340")]
	[FieldOffset(Offset = "0x44")]
	public float m_Note3Y;

	// Token: 0x04000341 RID: 833
	[Token(Token = "0x4000341")]
	[FieldOffset(Offset = "0x48")]
	public float m_Note3YSpeed;

	// Token: 0x04000342 RID: 834
	[Token(Token = "0x4000342")]
	[FieldOffset(Offset = "0x4C")]
	private Tweener sineScaleYTween;
}
