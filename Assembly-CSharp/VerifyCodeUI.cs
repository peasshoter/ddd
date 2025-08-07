using System;
using Il2CppDummyDll;
using UnityEngine.UI;

// Token: 0x02000159 RID: 345
[Token(Token = "0x2000159")]
public class VerifyCodeUI : BaseUI
{
	// Token: 0x170000B5 RID: 181
	// (get) Token: 0x060008D2 RID: 2258 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x170000B5")]
	public static VerifyCodeUI Instance
	{
		[Token(Token = "0x60008D2")]
		[Address(RVA = "0x2B2CB0", Offset = "0x2B1CB0", VA = "0x102B2CB0")]
		get
		{
			return null;
		}
	}

	// Token: 0x060008D3 RID: 2259 RVA: 0x00003108 File Offset: 0x00001308
	[Token(Token = "0x60008D3")]
	[Address(RVA = "0x277DA0", Offset = "0x276DA0", VA = "0x10277DA0")]
	public static bool IsNumber(string input)
	{
		return default(bool);
	}

	// Token: 0x060008D4 RID: 2260 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60008D4")]
	[Address(RVA = "0x2B2770", Offset = "0x2B1770", VA = "0x102B2770", Slot = "4")]
	protected override void Awake()
	{
	}

	// Token: 0x060008D5 RID: 2261 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60008D5")]
	[Address(RVA = "0x2B2860", Offset = "0x2B1860", VA = "0x102B2860")]
	private void FixedUpdate()
	{
	}

	// Token: 0x060008D6 RID: 2262 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60008D6")]
	[Address(RVA = "0x2B2980", Offset = "0x2B1980", VA = "0x102B2980", Slot = "7")]
	public override void Show()
	{
	}

	// Token: 0x060008D7 RID: 2263 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60008D7")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "6")]
	protected override void OnPadEventUI(EInputDevice type, int deviceID, STInputEvent evt)
	{
	}

	// Token: 0x060008D8 RID: 2264 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60008D8")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "5")]
	protected override void OnKeyboardEventUI(EInputDevice type, int deviceID, STInputEvent evt)
	{
	}

	// Token: 0x060008D9 RID: 2265 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60008D9")]
	[Address(RVA = "0x2B2C60", Offset = "0x2B1C60", VA = "0x102B2C60")]
	public VerifyCodeUI()
	{
	}

	// Token: 0x040008A9 RID: 2217
	[Token(Token = "0x40008A9")]
	[FieldOffset(Offset = "0x14")]
	public Button m_ButRequestVerifyCode;

	// Token: 0x040008AA RID: 2218
	[Token(Token = "0x40008AA")]
	[FieldOffset(Offset = "0x18")]
	public Button m_ButVerify;

	// Token: 0x040008AB RID: 2219
	[Token(Token = "0x40008AB")]
	[FieldOffset(Offset = "0x1C")]
	public Text m_Mobile;

	// Token: 0x040008AC RID: 2220
	[Token(Token = "0x40008AC")]
	[FieldOffset(Offset = "0x20")]
	public Text m_SendButtonText;

	// Token: 0x040008AD RID: 2221
	[Token(Token = "0x40008AD")]
	[FieldOffset(Offset = "0x24")]
	public InputField m_VerifyCode;

	// Token: 0x040008AE RID: 2222
	[Token(Token = "0x40008AE")]
	[FieldOffset(Offset = "0x0")]
	private static VerifyCodeUI m_Instance;

	// Token: 0x040008AF RID: 2223
	[Token(Token = "0x40008AF")]
	[FieldOffset(Offset = "0x28")]
	private float m_Timer;
}
