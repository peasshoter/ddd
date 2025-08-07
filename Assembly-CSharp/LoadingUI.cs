using System;
using System.Collections;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000126 RID: 294
[Token(Token = "0x2000126")]
public class LoadingUI : BaseUI
{
	// Token: 0x17000094 RID: 148
	// (get) Token: 0x06000764 RID: 1892 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x17000094")]
	public static LoadingUI Instance
	{
		[Token(Token = "0x6000764")]
		[Address(RVA = "0x28FAE0", Offset = "0x28EAE0", VA = "0x1028FAE0")]
		get
		{
			return null;
		}
	}

	// Token: 0x06000765 RID: 1893 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000765")]
	[Address(RVA = "0x28F830", Offset = "0x28E830", VA = "0x1028F830", Slot = "4")]
	protected override void Awake()
	{
	}

	// Token: 0x06000766 RID: 1894 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000766")]
	[Address(RVA = "0x28F8F0", Offset = "0x28E8F0", VA = "0x1028F8F0")]
	private void FixedUpdate()
	{
	}

	// Token: 0x06000767 RID: 1895 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x6000767")]
	[Address(RVA = "0x28FA10", Offset = "0x28EA10", VA = "0x1028FA10")]
	public System.Collections.IEnumerator Show(LoadingUI.CutType type, string otherNickname = null)
	{
		return null;
	}

	// Token: 0x06000768 RID: 1896 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x6000768")]
	[Address(RVA = "0x28F9B0", Offset = "0x28E9B0", VA = "0x1028F9B0")]
	public new System.Collections.IEnumerator Hide()
	{
		return null;
	}

	// Token: 0x06000769 RID: 1897 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000769")]
	[Address(RVA = "0x28FA90", Offset = "0x28EA90", VA = "0x1028FA90")]
	public LoadingUI()
	{
	}

	// Token: 0x0400070B RID: 1803
	[Token(Token = "0x400070B")]
	[FieldOffset(Offset = "0x0")]
	private static LoadingUI m_Instance;

	// Token: 0x0400070C RID: 1804
	[Token(Token = "0x400070C")]
	[FieldOffset(Offset = "0x14")]
	public Text m_OtherNickname;

	// Token: 0x0400070D RID: 1805
	[Token(Token = "0x400070D")]
	[FieldOffset(Offset = "0x18")]
	public Image m_Mask;

	// Token: 0x0400070E RID: 1806
	[Token(Token = "0x400070E")]
	[FieldOffset(Offset = "0x1C")]
	public Animation m_PhotobombAnim;

	// Token: 0x0400070F RID: 1807
	[Token(Token = "0x400070F")]
	[FieldOffset(Offset = "0x20")]
	public Image m_TextScroll1;

	// Token: 0x04000710 RID: 1808
	[Token(Token = "0x4000710")]
	[FieldOffset(Offset = "0x24")]
	public Image m_TextScroll2;

	// Token: 0x04000711 RID: 1809
	[Token(Token = "0x4000711")]
	[FieldOffset(Offset = "0x28")]
	public Material m_MatTemp;

	// Token: 0x04000712 RID: 1810
	[Token(Token = "0x4000712")]
	[FieldOffset(Offset = "0x2C")]
	private Material m_Mat;

	// Token: 0x04000713 RID: 1811
	[Token(Token = "0x4000713")]
	[FieldOffset(Offset = "0x30")]
	private LoadingUI.CutType curType;

	// Token: 0x02000127 RID: 295
	[Token(Token = "0x2000127")]
	public enum CutType
	{
		// Token: 0x04000715 RID: 1813
		[Token(Token = "0x4000715")]
		Normal,
		// Token: 0x04000716 RID: 1814
		[Token(Token = "0x4000716")]
		PK,
		// Token: 0x04000717 RID: 1815
		[Token(Token = "0x4000717")]
		Photobomb
	}
}
