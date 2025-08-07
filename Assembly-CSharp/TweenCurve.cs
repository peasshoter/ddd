using System;
using Il2CppDummyDll;
using UnityEngine;

// Token: 0x020000FB RID: 251
[Token(Token = "0x20000FB")]
public class TweenCurve : UITweener
{
	// Token: 0x17000080 RID: 128
	// (get) Token: 0x06000673 RID: 1651 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x17000080")]
	public Transform cachedTransform
	{
		[Token(Token = "0x6000673")]
		[Address(RVA = "0x282460", Offset = "0x281460", VA = "0x10282460")]
		get
		{
			return null;
		}
	}

	// Token: 0x17000081 RID: 129
	// (get) Token: 0x06000674 RID: 1652 RVA: 0x00002DD8 File Offset: 0x00000FD8
	// (set) Token: 0x06000675 RID: 1653 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x17000081")]
	[System.Obsolete("Use 'value' instead")]
	public Vector3 position
	{
		[Token(Token = "0x6000674")]
		[Address(RVA = "0x2824D0", Offset = "0x2814D0", VA = "0x102824D0")]
		get
		{
			return default(Vector3);
		}
		[Token(Token = "0x6000675")]
		[Address(RVA = "0x282570", Offset = "0x281570", VA = "0x10282570")]
		set
		{
		}
	}

	// Token: 0x17000082 RID: 130
	// (get) Token: 0x06000676 RID: 1654 RVA: 0x00002DF0 File Offset: 0x00000FF0
	// (set) Token: 0x06000677 RID: 1655 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x17000082")]
	public Vector3 value
	{
		[Token(Token = "0x6000676")]
		[Address(RVA = "0x282500", Offset = "0x281500", VA = "0x10282500")]
		get
		{
			return default(Vector3);
		}
		[Token(Token = "0x6000677")]
		[Address(RVA = "0x2825A0", Offset = "0x2815A0", VA = "0x102825A0")]
		set
		{
		}
	}

	// Token: 0x06000678 RID: 1656 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000678")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160")]
	private void Awake()
	{
	}

	// Token: 0x06000679 RID: 1657 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000679")]
	[Address(RVA = "0x282110", Offset = "0x281110", VA = "0x10282110", Slot = "5")]
	protected override void OnUpdate(float factor, bool isFinished)
	{
	}

	// Token: 0x0600067A RID: 1658 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x600067A")]
	[Address(RVA = "0x282050", Offset = "0x281050", VA = "0x10282050")]
	public static TweenCurve Begin(GameObject go, float duration, Vector3 pos, float q = 0f, object para = null)
	{
		return null;
	}

	// Token: 0x0600067B RID: 1659 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600067B")]
	[Address(RVA = "0x282290", Offset = "0x281290", VA = "0x10282290", Slot = "6")]
	[ContextMenu("Set 'From' to current value")]
	public override void SetStartToCurrentValue()
	{
	}

	// Token: 0x0600067C RID: 1660 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600067C")]
	[Address(RVA = "0x282260", Offset = "0x281260", VA = "0x10282260", Slot = "7")]
	[ContextMenu("Set 'To' to current value")]
	public override void SetEndToCurrentValue()
	{
	}

	// Token: 0x0600067D RID: 1661 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600067D")]
	[Address(RVA = "0x282230", Offset = "0x281230", VA = "0x10282230")]
	[ContextMenu("Assume value of 'From'")]
	private void SetCurrentValueToStart()
	{
	}

	// Token: 0x0600067E RID: 1662 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600067E")]
	[Address(RVA = "0x282200", Offset = "0x281200", VA = "0x10282200")]
	[ContextMenu("Assume value of 'To'")]
	private void SetCurrentValueToEnd()
	{
	}

	// Token: 0x0600067F RID: 1663 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600067F")]
	[Address(RVA = "0x2822C0", Offset = "0x2812C0", VA = "0x102822C0")]
	public TweenCurve()
	{
	}

	// Token: 0x04000609 RID: 1545
	[Token(Token = "0x4000609")]
	[FieldOffset(Offset = "0x54")]
	public Vector3 from;

	// Token: 0x0400060A RID: 1546
	[Token(Token = "0x400060A")]
	[FieldOffset(Offset = "0x60")]
	public Vector3 to;

	// Token: 0x0400060B RID: 1547
	[Token(Token = "0x400060B")]
	[FieldOffset(Offset = "0x6C")]
	public float q;

	// Token: 0x0400060C RID: 1548
	[Token(Token = "0x400060C")]
	[FieldOffset(Offset = "0x70")]
	[HideInInspector]
	public bool worldSpace;

	// Token: 0x0400060D RID: 1549
	[Token(Token = "0x400060D")]
	[FieldOffset(Offset = "0x74")]
	private Transform mTrans;
}
