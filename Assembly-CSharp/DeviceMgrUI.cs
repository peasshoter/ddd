using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000110 RID: 272
[Token(Token = "0x2000110")]
public class DeviceMgrUI : BaseUI
{
	// Token: 0x1700008C RID: 140
	// (get) Token: 0x0600070B RID: 1803 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x1700008C")]
	public static DeviceMgrUI Instance
	{
		[Token(Token = "0x600070B")]
		[Address(RVA = "0x28B3C0", Offset = "0x28A3C0", VA = "0x1028B3C0")]
		get
		{
			return null;
		}
	}

	// Token: 0x0600070C RID: 1804 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600070C")]
	[Address(RVA = "0x28A4F0", Offset = "0x2894F0", VA = "0x1028A4F0", Slot = "4")]
	protected override void Awake()
	{
	}

	// Token: 0x0600070D RID: 1805 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600070D")]
	[Address(RVA = "0x28B210", Offset = "0x28A210", VA = "0x1028B210", Slot = "7")]
	public override void Show()
	{
	}

	// Token: 0x0600070E RID: 1806 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600070E")]
	[Address(RVA = "0x28B090", Offset = "0x28A090", VA = "0x1028B090")]
	public void Reflash()
	{
	}

	// Token: 0x0600070F RID: 1807 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600070F")]
	[Address(RVA = "0x28AA10", Offset = "0x289A10", VA = "0x1028AA10")]
	public void OnDeviceConnected(string address)
	{
	}

	// Token: 0x06000710 RID: 1808 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000710")]
	[Address(RVA = "0x28ABB0", Offset = "0x289BB0", VA = "0x1028ABB0")]
	public void OnDeviceDisconnect(string address)
	{
	}

	// Token: 0x06000711 RID: 1809 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000711")]
	[Address(RVA = "0x28AD00", Offset = "0x289D00", VA = "0x1028AD00")]
	public void OnDeviceFailToConnect(string address, string reason)
	{
	}

	// Token: 0x06000712 RID: 1810 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000712")]
	[Address(RVA = "0x28AEE0", Offset = "0x289EE0", VA = "0x1028AEE0")]
	public void OnDiscoverDevice(bool isBluetooth, string address, string deviceName)
	{
	}

	// Token: 0x06000713 RID: 1811 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000713")]
	[Address(RVA = "0x28A630", Offset = "0x289630", VA = "0x1028A630")]
	private void ConnectBLE(string address)
	{
	}

	// Token: 0x06000714 RID: 1812 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000714")]
	[Address(RVA = "0x28A740", Offset = "0x289740", VA = "0x1028A740")]
	private void DisconnectBLE(string address)
	{
	}

	// Token: 0x06000715 RID: 1813 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x6000715")]
	[Address(RVA = "0x28A120", Offset = "0x289120", VA = "0x1028A120")]
	private DeviceMgrItem AddListItem(string address, string deviceName)
	{
		return null;
	}

	// Token: 0x06000716 RID: 1814 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000716")]
	[Address(RVA = "0x28A840", Offset = "0x289840", VA = "0x1028A840")]
	private void FixedUpdate()
	{
	}

	// Token: 0x06000717 RID: 1815 RVA: 0x00002F10 File Offset: 0x00001110
	[Token(Token = "0x6000717")]
	[Address(RVA = "0x28A980", Offset = "0x289980", VA = "0x1028A980")]
	private int GetConnectedCount()
	{
		return 0;
	}

	// Token: 0x06000718 RID: 1816 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000718")]
	[Address(RVA = "0x28B060", Offset = "0x28A060", VA = "0x1028B060", Slot = "6")]
	protected override void OnPadEventUI(EInputDevice type, int deviceID, STInputEvent evt)
	{
	}

	// Token: 0x06000719 RID: 1817 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000719")]
	[Address(RVA = "0x277DD0", Offset = "0x276DD0", VA = "0x10277DD0", Slot = "5")]
	protected override void OnKeyboardEventUI(EInputDevice type, int deviceID, STInputEvent evt)
	{
	}

	// Token: 0x0600071A RID: 1818 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600071A")]
	[Address(RVA = "0x28B330", Offset = "0x28A330", VA = "0x1028B330")]
	public DeviceMgrUI()
	{
	}

	// Token: 0x040006C6 RID: 1734
	[Token(Token = "0x40006C6")]
	[FieldOffset(Offset = "0x0")]
	private static DeviceMgrUI m_Instance;

	// Token: 0x040006C7 RID: 1735
	[Token(Token = "0x40006C7")]
	[FieldOffset(Offset = "0x14")]
	public GameObject m_ItemTemp;

	// Token: 0x040006C8 RID: 1736
	[Token(Token = "0x40006C8")]
	[FieldOffset(Offset = "0x18")]
	public Button m_CloseButton;

	// Token: 0x040006C9 RID: 1737
	[Token(Token = "0x40006C9")]
	[FieldOffset(Offset = "0x1C")]
	public Button m_Mask;

	// Token: 0x040006CA RID: 1738
	[Token(Token = "0x40006CA")]
	[FieldOffset(Offset = "0x20")]
	public Button m_ScanButton;

	// Token: 0x040006CB RID: 1739
	[Token(Token = "0x40006CB")]
	[FieldOffset(Offset = "0x24")]
	public Text m_ScanStateLabel;

	// Token: 0x040006CC RID: 1740
	[Token(Token = "0x40006CC")]
	[FieldOffset(Offset = "0x28")]
	public Text m_ScanButtonText;

	// Token: 0x040006CD RID: 1741
	[Token(Token = "0x40006CD")]
	[FieldOffset(Offset = "0x2C")]
	public GameObject m_ScanStateAnim;

	// Token: 0x040006CE RID: 1742
	[Token(Token = "0x40006CE")]
	[FieldOffset(Offset = "0x30")]
	private System.Collections.Generic.List<DeviceMgrItem> m_ItemList;
}
