using System;
using Il2CppDummyDll;
using UnityEngine;

// Token: 0x0200010E RID: 270
[Token(Token = "0x200010E")]
public class DeviceChangeUI : BaseUI
{
	// Token: 0x1700008B RID: 139
	// (get) Token: 0x060006FF RID: 1791 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x1700008B")]
	public static DeviceChangeUI Instance
	{
		[Token(Token = "0x60006FF")]
		[Address(RVA = "0x27A690", Offset = "0x279690", VA = "0x1027A690")]
		get
		{
			return null;
		}
	}

	// Token: 0x06000700 RID: 1792 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000700")]
	[Address(RVA = "0x279EC0", Offset = "0x278EC0", VA = "0x10279EC0", Slot = "4")]
	protected override void Awake()
	{
	}

	// Token: 0x06000701 RID: 1793 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000701")]
	[Address(RVA = "0x27A0B0", Offset = "0x2790B0", VA = "0x1027A0B0", Slot = "8")]
	public override void Hide()
	{
	}

	// Token: 0x06000702 RID: 1794 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000702")]
	[Address(RVA = "0x27A0F0", Offset = "0x2790F0", VA = "0x1027A0F0")]
	public void OnButton1(GameObject go)
	{
	}

	// Token: 0x06000703 RID: 1795 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000703")]
	[Address(RVA = "0x27A590", Offset = "0x279590", VA = "0x1027A590")]
	private void OnSelect(int dir)
	{
	}

	// Token: 0x06000704 RID: 1796 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000704")]
	[Address(RVA = "0x27A4C0", Offset = "0x2794C0", VA = "0x1027A4C0", Slot = "6")]
	protected override void OnPadEventUI(EInputDevice type, int deviceID, STInputEvent evt)
	{
	}

	// Token: 0x06000705 RID: 1797 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000705")]
	[Address(RVA = "0x27A360", Offset = "0x279360", VA = "0x1027A360", Slot = "5")]
	protected override void OnKeyboardEventUI(EInputDevice type, int deviceID, STInputEvent evt)
	{
	}

	// Token: 0x06000706 RID: 1798 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000706")]
	[Address(RVA = "0x27A640", Offset = "0x279640", VA = "0x1027A640")]
	public DeviceChangeUI()
	{
	}

	// Token: 0x040006B5 RID: 1717
	[Token(Token = "0x40006B5")]
	[FieldOffset(Offset = "0x0")]
	private static DeviceChangeUI m_Instance;

	// Token: 0x040006B6 RID: 1718
	[Token(Token = "0x40006B6")]
	[FieldOffset(Offset = "0x14")]
	private GameObject m_Selected;

	// Token: 0x040006B7 RID: 1719
	[Token(Token = "0x40006B7")]
	[FieldOffset(Offset = "0x18")]
	private int m_CurSelected;
}
