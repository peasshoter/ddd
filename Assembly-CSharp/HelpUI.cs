using System;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000118 RID: 280
[Token(Token = "0x2000118")]
public class HelpUI : BaseUI
{
	// Token: 0x1700008D RID: 141
	// (get) Token: 0x0600072B RID: 1835 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x1700008D")]
	public static HelpUI Instance
	{
		[Token(Token = "0x600072B")]
		[Address(RVA = "0x28B7B0", Offset = "0x28A7B0", VA = "0x1028B7B0")]
		get
		{
			return null;
		}
	}

	// Token: 0x0600072C RID: 1836 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600072C")]
	[Address(RVA = "0x28B480", Offset = "0x28A480", VA = "0x1028B480", Slot = "4")]
	protected override void Awake()
	{
	}

	// Token: 0x0600072D RID: 1837 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600072D")]
	[Address(RVA = "0x28B520", Offset = "0x28A520", VA = "0x1028B520")]
	public static void Show(string title, string helpFile, int fontSize = 30, float lineSpacing = 1.1f)
	{
	}

	// Token: 0x0600072E RID: 1838 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600072E")]
	[Address(RVA = "0x28B760", Offset = "0x28A760", VA = "0x1028B760")]
	public HelpUI()
	{
	}

	// Token: 0x040006D8 RID: 1752
	[Token(Token = "0x40006D8")]
	[FieldOffset(Offset = "0x0")]
	private static HelpUI m_Instance;

	// Token: 0x040006D9 RID: 1753
	[Token(Token = "0x40006D9")]
	[FieldOffset(Offset = "0x14")]
	public RectTransform m_Content;

	// Token: 0x040006DA RID: 1754
	[Token(Token = "0x40006DA")]
	[FieldOffset(Offset = "0x18")]
	public TextMeshProUGUI m_Text;

	// Token: 0x040006DB RID: 1755
	[Token(Token = "0x40006DB")]
	[FieldOffset(Offset = "0x1C")]
	public Text m_Title;

	// Token: 0x040006DC RID: 1756
	[Token(Token = "0x40006DC")]
	[FieldOffset(Offset = "0x20")]
	public Button m_MaskButton;

	// Token: 0x040006DD RID: 1757
	[Token(Token = "0x40006DD")]
	[FieldOffset(Offset = "0x24")]
	public Button m_CloseButton;
}
