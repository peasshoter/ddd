using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine.UI;

// Token: 0x0200014F RID: 335
[Token(Token = "0x200014F")]
public class SystemSettingUI : BaseUI
{
	// Token: 0x170000AF RID: 175
	// (get) Token: 0x0600088A RID: 2186 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x170000AF")]
	public static SystemSettingUI Instance
	{
		[Token(Token = "0x600088A")]
		[Address(RVA = "0x2AEFF0", Offset = "0x2ADFF0", VA = "0x102AEFF0")]
		get
		{
			return null;
		}
	}

	// Token: 0x0600088B RID: 2187 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600088B")]
	[Address(RVA = "0x2AD120", Offset = "0x2AC120", VA = "0x102AD120", Slot = "4")]
	protected override void Awake()
	{
	}

	// Token: 0x0600088C RID: 2188 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600088C")]
	[Address(RVA = "0x2AE640", Offset = "0x2AD640", VA = "0x102AE640", Slot = "7")]
	public override void Show()
	{
	}

	// Token: 0x0600088D RID: 2189 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600088D")]
	[Address(RVA = "0x2AE570", Offset = "0x2AD570", VA = "0x102AE570", Slot = "8")]
	public override void Hide()
	{
	}

	// Token: 0x0600088E RID: 2190 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600088E")]
	[Address(RVA = "0x2AE6D0", Offset = "0x2AD6D0", VA = "0x102AE6D0")]
	public void SwitchGeneralPanel()
	{
	}

	// Token: 0x0600088F RID: 2191 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600088F")]
	[Address(RVA = "0x2AE750", Offset = "0x2AD750", VA = "0x102AE750")]
	public void SwitchSetPanel()
	{
	}

	// Token: 0x06000890 RID: 2192 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000890")]
	[Address(RVA = "0x2AE7D0", Offset = "0x2AD7D0", VA = "0x102AE7D0")]
	public void SwitchTimePanel()
	{
	}

	// Token: 0x06000891 RID: 2193 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000891")]
	[Address(RVA = "0x2AE850", Offset = "0x2AD850", VA = "0x102AE850")]
	public void SwitchTonePanel()
	{
	}

	// Token: 0x06000892 RID: 2194 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000892")]
	[Address(RVA = "0x277DD0", Offset = "0x276DD0", VA = "0x10277DD0", Slot = "5")]
	protected override void OnKeyboardEventUI(EInputDevice type, int deviceID, STInputEvent evt)
	{
	}

	// Token: 0x06000893 RID: 2195 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000893")]
	[Address(RVA = "0x2AEC70", Offset = "0x2ADC70", VA = "0x102AEC70")]
	public SystemSettingUI()
	{
	}

	// Token: 0x04000851 RID: 2129
	[Token(Token = "0x4000851")]
	[FieldOffset(Offset = "0x0")]
	private static SystemSettingUI m_Instance;

	// Token: 0x04000852 RID: 2130
	[Token(Token = "0x4000852")]
	[FieldOffset(Offset = "0x14")]
	public PadSettingUI padSetPanel;

	// Token: 0x04000853 RID: 2131
	[Token(Token = "0x4000853")]
	[FieldOffset(Offset = "0x18")]
	public GeneralSettingUI generalSetPanel;

	// Token: 0x04000854 RID: 2132
	[Token(Token = "0x4000854")]
	[FieldOffset(Offset = "0x1C")]
	public DelayTestUI delaySetPanel;

	// Token: 0x04000855 RID: 2133
	[Token(Token = "0x4000855")]
	[FieldOffset(Offset = "0x20")]
	public ToneSettingUI toneSetPanel;

	// Token: 0x04000856 RID: 2134
	[Token(Token = "0x4000856")]
	[FieldOffset(Offset = "0x24")]
	public Button m_ButClose;

	// Token: 0x04000857 RID: 2135
	[Token(Token = "0x4000857")]
	[FieldOffset(Offset = "0x28")]
	private string[][] m_ToggleText;

	// Token: 0x04000858 RID: 2136
	[Token(Token = "0x4000858")]
	[FieldOffset(Offset = "0x2C")]
	private System.Collections.Generic.List<string> m_Language;

	// Token: 0x04000859 RID: 2137
	[Token(Token = "0x4000859")]
	[FieldOffset(Offset = "0x30")]
	public System.Collections.Generic.List<TopToggle> m_Toggles;
}
