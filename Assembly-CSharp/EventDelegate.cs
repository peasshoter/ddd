using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

// Token: 0x020000F9 RID: 249
[Token(Token = "0x20000F9")]
[System.Serializable]
public class EventDelegate
{
	// Token: 0x1700007C RID: 124
	// (get) Token: 0x06000652 RID: 1618 RVA: 0x00002052 File Offset: 0x00000252
	// (set) Token: 0x06000653 RID: 1619 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x1700007C")]
	public MonoBehaviour target
	{
		[Token(Token = "0x6000652")]
		[Address(RVA = "0x1BF240", Offset = "0x1BE240", VA = "0x101BF240")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000653")]
		[Address(RVA = "0x27B840", Offset = "0x27A840", VA = "0x1027B840")]
		set
		{
		}
	}

	// Token: 0x1700007D RID: 125
	// (get) Token: 0x06000654 RID: 1620 RVA: 0x00002052 File Offset: 0x00000252
	// (set) Token: 0x06000655 RID: 1621 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x1700007D")]
	public string methodName
	{
		[Token(Token = "0x6000654")]
		[Address(RVA = "0x1D0AB0", Offset = "0x1CFAB0", VA = "0x101D0AB0")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000655")]
		[Address(RVA = "0x27B820", Offset = "0x27A820", VA = "0x1027B820")]
		set
		{
		}
	}

	// Token: 0x1700007E RID: 126
	// (get) Token: 0x06000656 RID: 1622 RVA: 0x00002D18 File Offset: 0x00000F18
	[Token(Token = "0x1700007E")]
	public bool isValid
	{
		[Token(Token = "0x6000656")]
		[Address(RVA = "0x27B7A0", Offset = "0x27A7A0", VA = "0x1027B7A0")]
		get
		{
			return default(bool);
		}
	}

	// Token: 0x1700007F RID: 127
	// (get) Token: 0x06000657 RID: 1623 RVA: 0x00002D30 File Offset: 0x00000F30
	[Token(Token = "0x1700007F")]
	public bool isEnabled
	{
		[Token(Token = "0x6000657")]
		[Address(RVA = "0x27B6F0", Offset = "0x27A6F0", VA = "0x1027B6F0")]
		get
		{
			return default(bool);
		}
	}

	// Token: 0x06000658 RID: 1624 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000658")]
	[Address(RVA = "0x1BFE80", Offset = "0x1BEE80", VA = "0x101BFE80")]
	public EventDelegate()
	{
	}

	// Token: 0x06000659 RID: 1625 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000659")]
	[Address(RVA = "0x27B580", Offset = "0x27A580", VA = "0x1027B580")]
	public EventDelegate(EventDelegate.Callback call)
	{
	}

	// Token: 0x0600065A RID: 1626 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600065A")]
	[Address(RVA = "0x27B550", Offset = "0x27A550", VA = "0x1027B550")]
	public EventDelegate(MonoBehaviour target, string methodName)
	{
	}

	// Token: 0x0600065B RID: 1627 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x600065B")]
	[Address(RVA = "0x27ADD0", Offset = "0x279DD0", VA = "0x1027ADD0")]
	private static string GetMethodName(EventDelegate.Callback callback)
	{
		return null;
	}

	// Token: 0x0600065C RID: 1628 RVA: 0x00002D48 File Offset: 0x00000F48
	[Token(Token = "0x600065C")]
	[Address(RVA = "0x27B080", Offset = "0x27A080", VA = "0x1027B080")]
	private static bool IsValid(EventDelegate.Callback callback)
	{
		return default(bool);
	}

	// Token: 0x0600065D RID: 1629 RVA: 0x00002D60 File Offset: 0x00000F60
	[Token(Token = "0x600065D")]
	[Address(RVA = "0x27AAB0", Offset = "0x279AB0", VA = "0x1027AAB0", Slot = "0")]
	public override bool Equals(object obj)
	{
		return default(bool);
	}

	// Token: 0x0600065E RID: 1630 RVA: 0x00002D78 File Offset: 0x00000F78
	[Token(Token = "0x600065E")]
	[Address(RVA = "0x27AD90", Offset = "0x279D90", VA = "0x1027AD90", Slot = "2")]
	public override int GetHashCode()
	{
		return 0;
	}

	// Token: 0x0600065F RID: 1631 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x600065F")]
	[Address(RVA = "0x27AE10", Offset = "0x279E10", VA = "0x1027AE10")]
	private EventDelegate.Callback Get()
	{
		return null;
	}

	// Token: 0x06000660 RID: 1632 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000660")]
	[Address(RVA = "0x27B160", Offset = "0x27A160", VA = "0x1027B160")]
	private void Set(EventDelegate.Callback call)
	{
	}

	// Token: 0x06000661 RID: 1633 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000661")]
	[Address(RVA = "0x27B140", Offset = "0x27A140", VA = "0x1027B140")]
	public void Set(MonoBehaviour target, string methodName)
	{
	}

	// Token: 0x06000662 RID: 1634 RVA: 0x00002D90 File Offset: 0x00000F90
	[Token(Token = "0x6000662")]
	[Address(RVA = "0x27ACB0", Offset = "0x279CB0", VA = "0x1027ACB0")]
	public bool Execute(object obj = null)
	{
		return default(bool);
	}

	// Token: 0x06000663 RID: 1635 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000663")]
	[Address(RVA = "0x27AA80", Offset = "0x279A80", VA = "0x1027AA80")]
	public void Clear()
	{
	}

	// Token: 0x06000664 RID: 1636 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x6000664")]
	[Address(RVA = "0x27B3D0", Offset = "0x27A3D0", VA = "0x1027B3D0", Slot = "3")]
	public override string ToString()
	{
		return null;
	}

	// Token: 0x06000665 RID: 1637 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000665")]
	[Address(RVA = "0x27ACE0", Offset = "0x279CE0", VA = "0x1027ACE0")]
	public static void Execute(System.Collections.Generic.List<EventDelegate> list, object obj = null)
	{
	}

	// Token: 0x06000666 RID: 1638 RVA: 0x00002DA8 File Offset: 0x00000FA8
	[Token(Token = "0x6000666")]
	[Address(RVA = "0x27B000", Offset = "0x27A000", VA = "0x1027B000")]
	public static bool IsValid(System.Collections.Generic.List<EventDelegate> list)
	{
		return default(bool);
	}

	// Token: 0x06000667 RID: 1639 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000667")]
	[Address(RVA = "0x27B2C0", Offset = "0x27A2C0", VA = "0x1027B2C0")]
	public static void Set(System.Collections.Generic.List<EventDelegate> list, EventDelegate.Callback callback)
	{
	}

	// Token: 0x06000668 RID: 1640 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000668")]
	[Address(RVA = "0x27B360", Offset = "0x27A360", VA = "0x1027B360")]
	public static void Set(System.Collections.Generic.List<EventDelegate> list, EventDelegate del)
	{
	}

	// Token: 0x06000669 RID: 1641 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000669")]
	[Address(RVA = "0x27A730", Offset = "0x279730", VA = "0x1027A730")]
	public static void Add(System.Collections.Generic.List<EventDelegate> list, EventDelegate.Callback callback)
	{
	}

	// Token: 0x0600066A RID: 1642 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600066A")]
	[Address(RVA = "0x27A980", Offset = "0x279980", VA = "0x1027A980")]
	public static void Add(System.Collections.Generic.List<EventDelegate> list, EventDelegate.Callback callback, bool oneShot)
	{
	}

	// Token: 0x0600066B RID: 1643 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600066B")]
	[Address(RVA = "0x27A780", Offset = "0x279780", VA = "0x1027A780")]
	public static void Add(System.Collections.Generic.List<EventDelegate> list, EventDelegate ev)
	{
	}

	// Token: 0x0600066C RID: 1644 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600066C")]
	[Address(RVA = "0x27A7E0", Offset = "0x2797E0", VA = "0x1027A7E0")]
	public static void Add(System.Collections.Generic.List<EventDelegate> list, EventDelegate ev, bool oneShot)
	{
	}

	// Token: 0x0600066D RID: 1645 RVA: 0x00002DC0 File Offset: 0x00000FC0
	[Token(Token = "0x600066D")]
	[Address(RVA = "0x27B0B0", Offset = "0x27A0B0", VA = "0x1027B0B0")]
	public static bool Remove(System.Collections.Generic.List<EventDelegate> list, EventDelegate.Callback callback)
	{
		return default(bool);
	}

	// Token: 0x04000603 RID: 1539
	[Token(Token = "0x4000603")]
	[FieldOffset(Offset = "0x8")]
	[SerializeField]
	private MonoBehaviour mTarget;

	// Token: 0x04000604 RID: 1540
	[Token(Token = "0x4000604")]
	[FieldOffset(Offset = "0xC")]
	[SerializeField]
	private string mMethodName;

	// Token: 0x04000605 RID: 1541
	[Token(Token = "0x4000605")]
	[FieldOffset(Offset = "0x10")]
	public bool oneShot;

	// Token: 0x04000606 RID: 1542
	[Token(Token = "0x4000606")]
	[FieldOffset(Offset = "0x14")]
	private EventDelegate.Callback mCachedCallback;

	// Token: 0x04000607 RID: 1543
	[Token(Token = "0x4000607")]
	[FieldOffset(Offset = "0x18")]
	private bool mRawDelegate;

	// Token: 0x04000608 RID: 1544
	[Token(Token = "0x4000608")]
	[FieldOffset(Offset = "0x0")]
	private static int s_Hash;

	// Token: 0x020000FA RID: 250
	// (Invoke) Token: 0x06000670 RID: 1648
	[Token(Token = "0x20000FA")]
	public delegate void Callback(object obj);
}
