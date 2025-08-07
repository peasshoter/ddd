using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200010D RID: 269
[Token(Token = "0x200010D")]
public class ChatItem : MonoBehaviour
{
	// Token: 0x060006FB RID: 1787 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60006FB")]
	[Address(RVA = "0x2799B0", Offset = "0x2789B0", VA = "0x102799B0")]
	public void SetText(string nickname, string content)
	{
	}

	// Token: 0x060006FC RID: 1788 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60006FC")]
	[Address(RVA = "0x279840", Offset = "0x278840", VA = "0x10279840")]
	public void CalculateSize()
	{
	}

	// Token: 0x1700008A RID: 138
	// (get) Token: 0x060006FD RID: 1789 RVA: 0x00002EF8 File Offset: 0x000010F8
	[Token(Token = "0x1700008A")]
	public float SizeY
	{
		[Token(Token = "0x60006FD")]
		[Address(RVA = "0x279A10", Offset = "0x278A10", VA = "0x10279A10")]
		get
		{
			return 0f;
		}
	}

	// Token: 0x060006FE RID: 1790 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60006FE")]
	[Address(RVA = "0x1C0B60", Offset = "0x1BFB60", VA = "0x101C0B60")]
	public ChatItem()
	{
	}

	// Token: 0x040006B1 RID: 1713
	[Token(Token = "0x40006B1")]
	[FieldOffset(Offset = "0xC")]
	public Image m_BG;

	// Token: 0x040006B2 RID: 1714
	[Token(Token = "0x40006B2")]
	[FieldOffset(Offset = "0x10")]
	public Text m_Nickname;

	// Token: 0x040006B3 RID: 1715
	[Token(Token = "0x40006B3")]
	[FieldOffset(Offset = "0x14")]
	public Text m_Content;

	// Token: 0x040006B4 RID: 1716
	[Token(Token = "0x40006B4")]
	[FieldOffset(Offset = "0x18")]
	public ContentSizeFitter m_SizeFitter;
}
