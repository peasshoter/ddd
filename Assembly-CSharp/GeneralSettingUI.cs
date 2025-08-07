using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000143 RID: 323
[Token(Token = "0x2000143")]
public class GeneralSettingUI : BaseUI
{
	// Token: 0x170000AD RID: 173
	// (get) Token: 0x0600084B RID: 2123 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x170000AD")]
	public static GeneralSettingUI Instance
	{
		[Token(Token = "0x600084B")]
		[Address(RVA = "0x2A34F0", Offset = "0x2A24F0", VA = "0x102A34F0")]
		get
		{
			return null;
		}
	}

	// Token: 0x0600084C RID: 2124 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600084C")]
	[Address(RVA = "0x2A0E60", Offset = "0x29FE60", VA = "0x102A0E60")]
	public void OnSelectItem(GameObject go)
	{
	}

	// Token: 0x0600084D RID: 2125 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600084D")]
	[Address(RVA = "0x2A2A90", Offset = "0x2A1A90", VA = "0x102A2A90")]
	public void SetItemState(bool on, GeneralSettingItem item)
	{
	}

	// Token: 0x0600084E RID: 2126 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600084E")]
	[Address(RVA = "0x2A19D0", Offset = "0x2A09D0", VA = "0x102A19D0")]
	public void Refresh()
	{
	}

	// Token: 0x0600084F RID: 2127 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600084F")]
	[Address(RVA = "0x29FCD0", Offset = "0x29ECD0", VA = "0x1029FCD0", Slot = "4")]
	protected override void Awake()
	{
	}

	// Token: 0x06000850 RID: 2128 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000850")]
	[Address(RVA = "0x2A2BC0", Offset = "0x2A1BC0", VA = "0x102A2BC0", Slot = "7")]
	public override void Show()
	{
	}

	// Token: 0x06000851 RID: 2129 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000851")]
	[Address(RVA = "0x273F80", Offset = "0x272F80", VA = "0x10273F80")]
	public void Hide(GameObject go)
	{
	}

	// Token: 0x06000852 RID: 2130 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000852")]
	[Address(RVA = "0x27DE60", Offset = "0x27CE60", VA = "0x1027DE60", Slot = "8")]
	public override void Hide()
	{
	}

	// Token: 0x06000853 RID: 2131 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000853")]
	[Address(RVA = "0x2A0D80", Offset = "0x29FD80", VA = "0x102A0D80", Slot = "5")]
	protected override void OnKeyboardEventUI(EInputDevice device, int deviceID, STInputEvent evt)
	{
	}

	// Token: 0x06000854 RID: 2132 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000854")]
	[Address(RVA = "0x2A2E60", Offset = "0x2A1E60", VA = "0x102A2E60")]
	public GeneralSettingUI()
	{
	}

	// Token: 0x04000804 RID: 2052
	[Token(Token = "0x4000804")]
	[FieldOffset(Offset = "0x0")]
	private static GeneralSettingUI m_Instance;

	// Token: 0x04000805 RID: 2053
	[Token(Token = "0x4000805")]
	[FieldOffset(Offset = "0x14")]
	private string[] m_Options;

	// Token: 0x04000806 RID: 2054
	[Token(Token = "0x4000806")]
	[FieldOffset(Offset = "0x18")]
	private System.Collections.Generic.Dictionary<string, GeneralSettingItem> m_List;

	// Token: 0x04000807 RID: 2055
	[Token(Token = "0x4000807")]
	[FieldOffset(Offset = "0x1C")]
	public GameObject m_ItemTemp;

	// Token: 0x04000808 RID: 2056
	[Token(Token = "0x4000808")]
	[FieldOffset(Offset = "0x20")]
	public Dropdown m_Skin;

	// Token: 0x04000809 RID: 2057
	[Token(Token = "0x4000809")]
	[FieldOffset(Offset = "0x24")]
	public Dropdown m_LaneNumber;

	// Token: 0x0400080A RID: 2058
	[Token(Token = "0x400080A")]
	[FieldOffset(Offset = "0x28")]
	public Dropdown m_GameViewMode;

	// Token: 0x0400080B RID: 2059
	[Token(Token = "0x400080B")]
	[FieldOffset(Offset = "0x2C")]
	public Dropdown m_GameStyle;

	// Token: 0x0400080C RID: 2060
	[Token(Token = "0x400080C")]
	[FieldOffset(Offset = "0x30")]
	public Dropdown m_GameDifficulty;

	// Token: 0x0400080D RID: 2061
	[Token(Token = "0x400080D")]
	[FieldOffset(Offset = "0x34")]
	public Dropdown m_DeviceNumber;
}
