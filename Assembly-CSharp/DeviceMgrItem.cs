using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200010F RID: 271
[Token(Token = "0x200010F")]
public class DeviceMgrItem : MonoBehaviour
{
	// Token: 0x06000707 RID: 1799 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000707")]
	[Address(RVA = "0x289BA0", Offset = "0x288BA0", VA = "0x10289BA0")]
	private void Awake()
	{
	}

	// Token: 0x06000708 RID: 1800 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000708")]
	[Address(RVA = "0x289C20", Offset = "0x288C20", VA = "0x10289C20")]
	public void Fade(float value)
	{
	}

	// Token: 0x06000709 RID: 1801 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000709")]
	[Address(RVA = "0x289EE0", Offset = "0x288EE0", VA = "0x10289EE0")]
	public void Reflash()
	{
	}

	// Token: 0x0600070A RID: 1802 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600070A")]
	[Address(RVA = "0x28A100", Offset = "0x289100", VA = "0x1028A100")]
	public DeviceMgrItem()
	{
	}

	// Token: 0x040006B8 RID: 1720
	[Token(Token = "0x40006B8")]
	[FieldOffset(Offset = "0xC")]
	public DeviceMgrUI m_DeviceMgrUI;

	// Token: 0x040006B9 RID: 1721
	[Token(Token = "0x40006B9")]
	[FieldOffset(Offset = "0x10")]
	public Button m_Button;

	// Token: 0x040006BA RID: 1722
	[Token(Token = "0x40006BA")]
	[FieldOffset(Offset = "0x14")]
	public Text m_ButtonText;

	// Token: 0x040006BB RID: 1723
	[Token(Token = "0x40006BB")]
	[FieldOffset(Offset = "0x18")]
	public Image m_BG;

	// Token: 0x040006BC RID: 1724
	[Token(Token = "0x40006BC")]
	[FieldOffset(Offset = "0x1C")]
	public Color m_NormalColor;

	// Token: 0x040006BD RID: 1725
	[Token(Token = "0x40006BD")]
	[FieldOffset(Offset = "0x2C")]
	public Color m_DisableColor;

	// Token: 0x040006BE RID: 1726
	[Token(Token = "0x40006BE")]
	[FieldOffset(Offset = "0x3C")]
	public string m_MidiDeviceName;

	// Token: 0x040006BF RID: 1727
	[Token(Token = "0x40006BF")]
	[FieldOffset(Offset = "0x40")]
	public string m_MidiDeviceAddress;

	// Token: 0x040006C0 RID: 1728
	[Token(Token = "0x40006C0")]
	[FieldOffset(Offset = "0x44")]
	public float m_ScanTimer;

	// Token: 0x040006C1 RID: 1729
	[Token(Token = "0x40006C1")]
	[FieldOffset(Offset = "0x48")]
	public bool m_IsAutoConnect;

	// Token: 0x040006C2 RID: 1730
	[Token(Token = "0x40006C2")]
	[FieldOffset(Offset = "0x49")]
	public bool m_IsConnected;

	// Token: 0x040006C3 RID: 1731
	[Token(Token = "0x40006C3")]
	[FieldOffset(Offset = "0x4A")]
	public bool m_IsDiscoved;

	// Token: 0x040006C4 RID: 1732
	[Token(Token = "0x40006C4")]
	[FieldOffset(Offset = "0x4C")]
	private Image[] m_ImgList;

	// Token: 0x040006C5 RID: 1733
	[Token(Token = "0x40006C5")]
	[FieldOffset(Offset = "0x50")]
	private Text[] m_TextList;
}
