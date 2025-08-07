using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000151 RID: 337
[Token(Token = "0x2000151")]
public class ToneSettingUI : BaseUI
{
	// Token: 0x170000B0 RID: 176
	// (get) Token: 0x0600089C RID: 2204 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x170000B0")]
	public static ToneSettingUI Instance
	{
		[Token(Token = "0x600089C")]
		[Address(RVA = "0x2AF820", Offset = "0x2AE820", VA = "0x102AF820")]
		get
		{
			return null;
		}
	}

	// Token: 0x0600089D RID: 2205 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600089D")]
	[Address(RVA = "0x2AF5A0", Offset = "0x2AE5A0", VA = "0x102AF5A0", Slot = "4")]
	protected override void Awake()
	{
	}

	// Token: 0x0600089E RID: 2206 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600089E")]
	[Address(RVA = "0x28FA80", Offset = "0x28EA80", VA = "0x1028FA80", Slot = "7")]
	public override void Show()
	{
	}

	// Token: 0x0600089F RID: 2207 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600089F")]
	[Address(RVA = "0x273F80", Offset = "0x272F80", VA = "0x10273F80")]
	public void Hide(GameObject go)
	{
	}

	// Token: 0x060008A0 RID: 2208 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60008A0")]
	[Address(RVA = "0x27DE60", Offset = "0x27CE60", VA = "0x1027DE60", Slot = "8")]
	public override void Hide()
	{
	}

	// Token: 0x060008A1 RID: 2209 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60008A1")]
	[Address(RVA = "0x2AF090", Offset = "0x2AE090", VA = "0x102AF090")]
	private void AudioCreator()
	{
	}

	// Token: 0x060008A2 RID: 2210 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60008A2")]
	[Address(RVA = "0x2AF660", Offset = "0x2AE660", VA = "0x102AF660", Slot = "5")]
	protected override void OnKeyboardEventUI(EInputDevice device, int deviceID, STInputEvent evt)
	{
	}

	// Token: 0x060008A3 RID: 2211 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60008A3")]
	[Address(RVA = "0x2AF6F0", Offset = "0x2AE6F0", VA = "0x102AF6F0")]
	public ToneSettingUI()
	{
	}

	// Token: 0x04000862 RID: 2146
	[Token(Token = "0x4000862")]
	[FieldOffset(Offset = "0x0")]
	private static ToneSettingUI m_Instance;

	// Token: 0x04000863 RID: 2147
	[Token(Token = "0x4000863")]
	[FieldOffset(Offset = "0x14")]
	public Toggle toneToggle;

	// Token: 0x04000864 RID: 2148
	[Token(Token = "0x4000864")]
	[FieldOffset(Offset = "0x18")]
	private System.Collections.Generic.List<string> toneNameList;

	// Token: 0x04000865 RID: 2149
	[Token(Token = "0x4000865")]
	[FieldOffset(Offset = "0x1C")]
	private System.Collections.Generic.List<string> toneLuanguageList;

	// Token: 0x04000866 RID: 2150
	[Token(Token = "0x4000866")]
	[FieldOffset(Offset = "0x20")]
	private System.Collections.Generic.List<GameObject> toneToggleList;

	// Token: 0x04000867 RID: 2151
	[Token(Token = "0x4000867")]
	[FieldOffset(Offset = "0x24")]
	private bool isOne;
}
