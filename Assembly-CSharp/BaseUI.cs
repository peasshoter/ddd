using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

// Token: 0x0200004D RID: 77
[Token(Token = "0x200004D")]
public class BaseUI : MonoBehaviour
{
	// Token: 0x060001A0 RID: 416 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001A0")]
	[Address(RVA = "0x1D3700", Offset = "0x1D2700", VA = "0x101D3700", Slot = "4")]
	protected virtual void Awake()
	{
	}

	// Token: 0x060001A1 RID: 417 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x60001A1")]
	[Address(RVA = "0x1D3770", Offset = "0x1D2770", VA = "0x101D3770")]
	public static GameObject CreatePanel(string nameOfResources, bool receiveEvent = true)
	{
		return null;
	}

	// Token: 0x060001A2 RID: 418 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001A2")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "5")]
	protected virtual void OnKeyboardEventUI(EInputDevice type, int deviceID, STInputEvent evt)
	{
	}

	// Token: 0x060001A3 RID: 419 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001A3")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "6")]
	protected virtual void OnPadEventUI(EInputDevice type, int deviceID, STInputEvent evt)
	{
	}

	// Token: 0x060001A4 RID: 420 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001A4")]
	[Address(RVA = "0x1D3E90", Offset = "0x1D2E90", VA = "0x101D3E90")]
	public static void RegisterEvents()
	{
	}

	// Token: 0x060001A5 RID: 421 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001A5")]
	[Address(RVA = "0x1D3F90", Offset = "0x1D2F90", VA = "0x101D3F90")]
	public static void RemoveEvents()
	{
	}

	// Token: 0x060001A6 RID: 422 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001A6")]
	[Address(RVA = "0x1D4080", Offset = "0x1D3080", VA = "0x101D4080")]
	private static void SendKeyEvent(EInputDevice type, int deviceID, STInputEvent evt)
	{
	}

	// Token: 0x060001A7 RID: 423 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001A7")]
	[Address(RVA = "0x1D4150", Offset = "0x1D3150", VA = "0x101D4150")]
	private static void SendPadEvent(EInputDevice type, int deviceID, STInputEvent evt)
	{
	}

	// Token: 0x060001A8 RID: 424 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001A8")]
	[Address(RVA = "0x1D42D0", Offset = "0x1D32D0", VA = "0x101D42D0", Slot = "7")]
	public virtual void Show()
	{
	}

	// Token: 0x060001A9 RID: 425 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001A9")]
	[Address(RVA = "0x1D3D60", Offset = "0x1D2D60", VA = "0x101D3D60", Slot = "8")]
	public virtual void Hide()
	{
	}

	// Token: 0x060001AA RID: 426 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001AA")]
	[Address(RVA = "0x1D3C50", Offset = "0x1D2C50", VA = "0x101D3C50")]
	private void EventLayerToTop()
	{
	}

	// Token: 0x060001AB RID: 427 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001AB")]
	[Address(RVA = "0x1D3B40", Offset = "0x1D2B40", VA = "0x101D3B40")]
	private void EventLayerToBottom()
	{
	}

	// Token: 0x060001AC RID: 428 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001AC")]
	[Address(RVA = "0x1D3A40", Offset = "0x1D2A40", VA = "0x101D3A40", Slot = "9")]
	public virtual void Destroy()
	{
	}

	// Token: 0x060001AD RID: 429 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001AD")]
	[Address(RVA = "0x1C7F50", Offset = "0x1C6F50", VA = "0x101C7F50")]
	public void SetShortcut(string text)
	{
	}

	// Token: 0x060001AE RID: 430 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001AE")]
	[Address(RVA = "0x1D4220", Offset = "0x1D3220", VA = "0x101D4220")]
	private void ShowShortcut()
	{
	}

	// Token: 0x060001AF RID: 431 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001AF")]
	[Address(RVA = "0x1D4530", Offset = "0x1D3530", VA = "0x101D4530")]
	public BaseUI()
	{
	}

	// Token: 0x04000188 RID: 392
	[Token(Token = "0x4000188")]
	[FieldOffset(Offset = "0x0")]
	private static System.Collections.Generic.List<BaseUI> m_EventLayer;

	// Token: 0x04000189 RID: 393
	[Token(Token = "0x4000189")]
	[FieldOffset(Offset = "0xC")]
	private bool m_ReceiveEvent;

	// Token: 0x0400018A RID: 394
	[Token(Token = "0x400018A")]
	[FieldOffset(Offset = "0x10")]
	private string m_ShortcutText;
}
