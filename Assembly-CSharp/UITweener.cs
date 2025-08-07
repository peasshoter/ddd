using System;
using System.Collections.Generic;
using AnimationOrTween;
using Il2CppDummyDll;
using UnityEngine;

// Token: 0x020000FC RID: 252
[Token(Token = "0x20000FC")]
public abstract class UITweener : MonoBehaviour
{
	// Token: 0x17000083 RID: 131
	// (get) Token: 0x06000680 RID: 1664 RVA: 0x00002E08 File Offset: 0x00001008
	[Token(Token = "0x17000083")]
	public float amountPerDelta
	{
		[Token(Token = "0x6000680")]
		[Address(RVA = "0x287A60", Offset = "0x286A60", VA = "0x10287A60")]
		get
		{
			return 0f;
		}
	}

	// Token: 0x17000084 RID: 132
	// (get) Token: 0x06000681 RID: 1665 RVA: 0x00002E20 File Offset: 0x00001020
	// (set) Token: 0x06000682 RID: 1666 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x17000084")]
	public float tweenFactor
	{
		[Token(Token = "0x6000681")]
		[Address(RVA = "0x287AE0", Offset = "0x286AE0", VA = "0x10287AE0")]
		get
		{
			return 0f;
		}
		[Token(Token = "0x6000682")]
		[Address(RVA = "0x287AF0", Offset = "0x286AF0", VA = "0x10287AF0")]
		set
		{
		}
	}

	// Token: 0x17000085 RID: 133
	// (get) Token: 0x06000683 RID: 1667 RVA: 0x00002E38 File Offset: 0x00001038
	[Token(Token = "0x17000085")]
	public Direction direction
	{
		[Token(Token = "0x6000683")]
		[Address(RVA = "0x287AC0", Offset = "0x286AC0", VA = "0x10287AC0")]
		get
		{
			return Direction.Toggle;
		}
	}

	// Token: 0x06000684 RID: 1668 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000684")]
	[Address(RVA = "0x287110", Offset = "0x286110", VA = "0x10287110")]
	private void Reset()
	{
	}

	// Token: 0x06000685 RID: 1669 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000685")]
	[Address(RVA = "0x2874A0", Offset = "0x2864A0", VA = "0x102874A0", Slot = "4")]
	protected virtual void Start()
	{
	}

	// Token: 0x06000686 RID: 1670 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000686")]
	[Address(RVA = "0x287590", Offset = "0x286590", VA = "0x10287590")]
	private void Update()
	{
	}

	// Token: 0x06000687 RID: 1671 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000687")]
	[Address(RVA = "0x287330", Offset = "0x286330", VA = "0x10287330")]
	public void SetOnFinished(EventDelegate.Callback del)
	{
	}

	// Token: 0x06000688 RID: 1672 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000688")]
	[Address(RVA = "0x287400", Offset = "0x286400", VA = "0x10287400")]
	public void SetOnFinished(EventDelegate del)
	{
	}

	// Token: 0x06000689 RID: 1673 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000689")]
	[Address(RVA = "0x286D80", Offset = "0x285D80", VA = "0x10286D80")]
	public void AddOnFinished(EventDelegate.Callback del)
	{
	}

	// Token: 0x0600068A RID: 1674 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600068A")]
	[Address(RVA = "0x286CE0", Offset = "0x285CE0", VA = "0x10286CE0")]
	public void AddOnFinished(EventDelegate del)
	{
	}

	// Token: 0x0600068B RID: 1675 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600068B")]
	[Address(RVA = "0x287070", Offset = "0x286070", VA = "0x10287070")]
	public void RemoveOnFinished(EventDelegate del)
	{
	}

	// Token: 0x0600068C RID: 1676 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600068C")]
	[Address(RVA = "0x286ED0", Offset = "0x285ED0", VA = "0x10286ED0")]
	private void OnDisable()
	{
	}

	// Token: 0x0600068D RID: 1677 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600068D")]
	[Address(RVA = "0x287150", Offset = "0x286150", VA = "0x10287150")]
	public void Sample(float factor, bool isFinished)
	{
	}

	// Token: 0x0600068E RID: 1678 RVA: 0x00002E50 File Offset: 0x00001050
	[Token(Token = "0x600068E")]
	[Address(RVA = "0x286E00", Offset = "0x285E00", VA = "0x10286E00")]
	private float BounceLogic(float val)
	{
		return 0f;
	}

	// Token: 0x0600068F RID: 1679 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600068F")]
	[Address(RVA = "0x286EE0", Offset = "0x285EE0", VA = "0x10286EE0")]
	[System.Obsolete("Use PlayForward() instead")]
	public void Play()
	{
	}

	// Token: 0x06000690 RID: 1680 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000690")]
	[Address(RVA = "0x286EE0", Offset = "0x285EE0", VA = "0x10286EE0")]
	public void PlayForward()
	{
	}

	// Token: 0x06000691 RID: 1681 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000691")]
	[Address(RVA = "0x286F60", Offset = "0x285F60", VA = "0x10286F60")]
	public void PlayReverse()
	{
	}

	// Token: 0x06000692 RID: 1682 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000692")]
	[Address(RVA = "0x286FE0", Offset = "0x285FE0", VA = "0x10286FE0")]
	public void Play(bool forward)
	{
	}

	// Token: 0x06000693 RID: 1683 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000693")]
	[Address(RVA = "0x2870D0", Offset = "0x2860D0", VA = "0x102870D0")]
	public void ResetToBeginning()
	{
	}

	// Token: 0x06000694 RID: 1684 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000694")]
	[Address(RVA = "0x2874B0", Offset = "0x2864B0", VA = "0x102874B0")]
	public void Toggle()
	{
	}

	// Token: 0x06000695 RID: 1685
	[Token(Token = "0x6000695")]
	protected abstract void OnUpdate(float factor, bool isFinished);

	// Token: 0x06000696 RID: 1686 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x6000696")]
	public static T Begin<T>(GameObject go, float duration, object para = null) where T : UITweener
	{
		return null;
	}

	// Token: 0x06000697 RID: 1687 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000697")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "6")]
	public virtual void SetStartToCurrentValue()
	{
	}

	// Token: 0x06000698 RID: 1688 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000698")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "7")]
	public virtual void SetEndToCurrentValue()
	{
	}

	// Token: 0x06000699 RID: 1689 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000699")]
	[Address(RVA = "0x2822C0", Offset = "0x2812C0", VA = "0x102822C0")]
	protected UITweener()
	{
	}

	// Token: 0x0400060E RID: 1550
	[Token(Token = "0x400060E")]
	[FieldOffset(Offset = "0x0")]
	public static UITweener current;

	// Token: 0x0400060F RID: 1551
	[Token(Token = "0x400060F")]
	[FieldOffset(Offset = "0xC")]
	public UITweener.Method method;

	// Token: 0x04000610 RID: 1552
	[Token(Token = "0x4000610")]
	[FieldOffset(Offset = "0x10")]
	[HideInInspector]
	public UITweener.Style style;

	// Token: 0x04000611 RID: 1553
	[Token(Token = "0x4000611")]
	[FieldOffset(Offset = "0x14")]
	[HideInInspector]
	public AnimationCurve animationCurve;

	// Token: 0x04000612 RID: 1554
	[Token(Token = "0x4000612")]
	[FieldOffset(Offset = "0x18")]
	[HideInInspector]
	public bool ignoreTimeScale;

	// Token: 0x04000613 RID: 1555
	[Token(Token = "0x4000613")]
	[FieldOffset(Offset = "0x1C")]
	[HideInInspector]
	public float delay;

	// Token: 0x04000614 RID: 1556
	[Token(Token = "0x4000614")]
	[FieldOffset(Offset = "0x20")]
	[HideInInspector]
	public float duration;

	// Token: 0x04000615 RID: 1557
	[Token(Token = "0x4000615")]
	[FieldOffset(Offset = "0x24")]
	[HideInInspector]
	public bool steeperCurves;

	// Token: 0x04000616 RID: 1558
	[Token(Token = "0x4000616")]
	[FieldOffset(Offset = "0x28")]
	[HideInInspector]
	public int tweenGroup;

	// Token: 0x04000617 RID: 1559
	[Token(Token = "0x4000617")]
	[FieldOffset(Offset = "0x2C")]
	[HideInInspector]
	public System.Collections.Generic.List<EventDelegate> onFinished;

	// Token: 0x04000618 RID: 1560
	[Token(Token = "0x4000618")]
	[FieldOffset(Offset = "0x30")]
	[HideInInspector]
	public GameObject eventReceiver;

	// Token: 0x04000619 RID: 1561
	[Token(Token = "0x4000619")]
	[FieldOffset(Offset = "0x34")]
	[HideInInspector]
	public string callWhenFinished;

	// Token: 0x0400061A RID: 1562
	[Token(Token = "0x400061A")]
	[FieldOffset(Offset = "0x38")]
	private bool mStarted;

	// Token: 0x0400061B RID: 1563
	[Token(Token = "0x400061B")]
	[FieldOffset(Offset = "0x3C")]
	private float mStartTime;

	// Token: 0x0400061C RID: 1564
	[Token(Token = "0x400061C")]
	[FieldOffset(Offset = "0x40")]
	private float mDuration;

	// Token: 0x0400061D RID: 1565
	[Token(Token = "0x400061D")]
	[FieldOffset(Offset = "0x44")]
	private float mAmountPerDelta;

	// Token: 0x0400061E RID: 1566
	[Token(Token = "0x400061E")]
	[FieldOffset(Offset = "0x48")]
	private float mFactor;

	// Token: 0x0400061F RID: 1567
	[Token(Token = "0x400061F")]
	[FieldOffset(Offset = "0x4C")]
	private System.Collections.Generic.List<EventDelegate> mTemp;

	// Token: 0x04000620 RID: 1568
	[Token(Token = "0x4000620")]
	[FieldOffset(Offset = "0x50")]
	private object para;

	// Token: 0x020000FD RID: 253
	[Token(Token = "0x20000FD")]
	public enum Method
	{
		// Token: 0x04000622 RID: 1570
		[Token(Token = "0x4000622")]
		Linear,
		// Token: 0x04000623 RID: 1571
		[Token(Token = "0x4000623")]
		EaseIn,
		// Token: 0x04000624 RID: 1572
		[Token(Token = "0x4000624")]
		EaseOut,
		// Token: 0x04000625 RID: 1573
		[Token(Token = "0x4000625")]
		EaseInOut,
		// Token: 0x04000626 RID: 1574
		[Token(Token = "0x4000626")]
		BounceIn,
		// Token: 0x04000627 RID: 1575
		[Token(Token = "0x4000627")]
		BounceOut
	}

	// Token: 0x020000FE RID: 254
	[Token(Token = "0x20000FE")]
	public enum Style
	{
		// Token: 0x04000629 RID: 1577
		[Token(Token = "0x4000629")]
		Once,
		// Token: 0x0400062A RID: 1578
		[Token(Token = "0x400062A")]
		Loop,
		// Token: 0x0400062B RID: 1579
		[Token(Token = "0x400062B")]
		PingPong
	}
}
