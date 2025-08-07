using System;
using System.Collections;
using Il2CppDummyDll;
using UnityEngine.UI;

// Token: 0x0200015B RID: 347
[Token(Token = "0x200015B")]
public class WelcomeUI : BaseUI
{
	// Token: 0x170000B7 RID: 183
	// (get) Token: 0x060008E3 RID: 2275 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x170000B7")]
	public static WelcomeUI Instance
	{
		[Token(Token = "0x60008E3")]
		[Address(RVA = "0x2B33F0", Offset = "0x2B23F0", VA = "0x102B33F0")]
		get
		{
			return null;
		}
	}

	// Token: 0x060008E4 RID: 2276 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60008E4")]
	[Address(RVA = "0x2B3240", Offset = "0x2B2240", VA = "0x102B3240", Slot = "4")]
	protected override void Awake()
	{
	}

	// Token: 0x060008E5 RID: 2277 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x60008E5")]
	[Address(RVA = "0x2B32F0", Offset = "0x2B22F0", VA = "0x102B32F0")]
	public System.Collections.IEnumerator FadeOut()
	{
		return null;
	}

	// Token: 0x060008E6 RID: 2278 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60008E6")]
	[Address(RVA = "0x2B3350", Offset = "0x2B2350", VA = "0x102B3350", Slot = "8")]
	public override void Hide()
	{
	}

	// Token: 0x060008E7 RID: 2279 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60008E7")]
	[Address(RVA = "0x2B32B0", Offset = "0x2B22B0", VA = "0x102B32B0")]
	private void EnableShowMessageBox()
	{
	}

	// Token: 0x060008E8 RID: 2280 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60008E8")]
	[Address(RVA = "0x2B33A0", Offset = "0x2B23A0", VA = "0x102B33A0")]
	public WelcomeUI()
	{
	}

	// Token: 0x040008B2 RID: 2226
	[Token(Token = "0x40008B2")]
	[FieldOffset(Offset = "0x0")]
	private static WelcomeUI m_Instance;

	// Token: 0x040008B3 RID: 2227
	[Token(Token = "0x40008B3")]
	[FieldOffset(Offset = "0x14")]
	public Image bg;

	// Token: 0x040008B4 RID: 2228
	[Token(Token = "0x40008B4")]
	[FieldOffset(Offset = "0x18")]
	public Image logo;

	// Token: 0x040008B5 RID: 2229
	[Token(Token = "0x40008B5")]
	[FieldOffset(Offset = "0x1C")]
	private bool showLogo;
}
