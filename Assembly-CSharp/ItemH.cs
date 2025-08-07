using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200009B RID: 155
[Token(Token = "0x200009B")]
public class ItemH : ProgressListener
{
	// Token: 0x060003CB RID: 971 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60003CB")]
	[Address(RVA = "0x24F800", Offset = "0x24E800", VA = "0x1024F800")]
	private void Awake()
	{
	}

	// Token: 0x060003CC RID: 972 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60003CC")]
	[Address(RVA = "0x24FC20", Offset = "0x24EC20", VA = "0x1024FC20")]
	public void OnClick()
	{
	}

	// Token: 0x060003CD RID: 973 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60003CD")]
	[Address(RVA = "0x24FC50", Offset = "0x24EC50", VA = "0x1024FC50")]
	public void OnDelete()
	{
	}

	// Token: 0x060003CE RID: 974 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60003CE")]
	[Address(RVA = "0x24FBC0", Offset = "0x24EBC0", VA = "0x1024FBC0")]
	public void OnAddFavorites()
	{
	}

	// Token: 0x060003CF RID: 975 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60003CF")]
	[Address(RVA = "0x24FC80", Offset = "0x24EC80", VA = "0x1024FC80")]
	public void OnSelect(bool isSelected)
	{
	}

	// Token: 0x060003D0 RID: 976 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60003D0")]
	[Address(RVA = "0x24FE80", Offset = "0x24EE80", VA = "0x1024FE80")]
	public void Refresh()
	{
	}

	// Token: 0x060003D1 RID: 977 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60003D1")]
	[Address(RVA = "0x24FA10", Offset = "0x24EA10", VA = "0x1024FA10")]
	public void LoadPreviewImage(bool isScale)
	{
	}

	// Token: 0x060003D2 RID: 978 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60003D2")]
	[Address(RVA = "0x250510", Offset = "0x24F510", VA = "0x10250510")]
	public void SetPreviewImage(Sprite previewImage, bool isFadeOut)
	{
	}

	// Token: 0x060003D3 RID: 979 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60003D3")]
	[Address(RVA = "0x2508F0", Offset = "0x24F8F0", VA = "0x102508F0")]
	public ItemH()
	{
	}

	// Token: 0x04000445 RID: 1093
	[Token(Token = "0x4000445")]
	[FieldOffset(Offset = "0x14")]
	public HomePanelType m_SongItemType;

	// Token: 0x04000446 RID: 1094
	[Token(Token = "0x4000446")]
	[FieldOffset(Offset = "0x18")]
	public GameObject m_BGSelected;

	// Token: 0x04000447 RID: 1095
	[Token(Token = "0x4000447")]
	[FieldOffset(Offset = "0x1C")]
	public GameObject m_BG;

	// Token: 0x04000448 RID: 1096
	[Token(Token = "0x4000448")]
	[FieldOffset(Offset = "0x20")]
	public Image m_AlbumImg;

	// Token: 0x04000449 RID: 1097
	[Token(Token = "0x4000449")]
	[FieldOffset(Offset = "0x24")]
	public Image m_DefaultImg;

	// Token: 0x0400044A RID: 1098
	[Token(Token = "0x400044A")]
	[FieldOffset(Offset = "0x28")]
	public Text m_AlbumName;

	// Token: 0x0400044B RID: 1099
	[Token(Token = "0x400044B")]
	[FieldOffset(Offset = "0x2C")]
	public Text m_Size;

	// Token: 0x0400044C RID: 1100
	[Token(Token = "0x400044C")]
	[FieldOffset(Offset = "0x30")]
	public GameObject m_FreeFlag;

	// Token: 0x0400044D RID: 1101
	[Token(Token = "0x400044D")]
	[FieldOffset(Offset = "0x34")]
	public GameObject m_FreeTime;

	// Token: 0x0400044E RID: 1102
	[Token(Token = "0x400044E")]
	[FieldOffset(Offset = "0x38")]
	public GameObject m_NewFlag;

	// Token: 0x0400044F RID: 1103
	[Token(Token = "0x400044F")]
	[FieldOffset(Offset = "0x3C")]
	public GameObject m_BuyFlag;

	// Token: 0x04000450 RID: 1104
	[Token(Token = "0x4000450")]
	[FieldOffset(Offset = "0x40")]
	public Button m_DelButton;

	// Token: 0x04000451 RID: 1105
	[Token(Token = "0x4000451")]
	[FieldOffset(Offset = "0x44")]
	public Button m_Button;

	// Token: 0x04000452 RID: 1106
	[Token(Token = "0x4000452")]
	[FieldOffset(Offset = "0x48")]
	public Button m_FavButton;

	// Token: 0x04000453 RID: 1107
	[Token(Token = "0x4000453")]
	[FieldOffset(Offset = "0x4C")]
	public GameObject m_FavOn;

	// Token: 0x04000454 RID: 1108
	[Token(Token = "0x4000454")]
	[FieldOffset(Offset = "0x50")]
	public GameObject m_FavOff;

	// Token: 0x04000455 RID: 1109
	[Token(Token = "0x4000455")]
	[FieldOffset(Offset = "0x54")]
	public Image m_Mask;

	// Token: 0x04000456 RID: 1110
	[Token(Token = "0x4000456")]
	[FieldOffset(Offset = "0x58")]
	public GameObject m_UnzipProgressRoot;

	// Token: 0x04000457 RID: 1111
	[Token(Token = "0x4000457")]
	[FieldOffset(Offset = "0x5C")]
	public Image m_UnzipProgress;

	// Token: 0x04000458 RID: 1112
	[Token(Token = "0x4000458")]
	[FieldOffset(Offset = "0x60")]
	public Text m_UnzipProgressText;

	// Token: 0x04000459 RID: 1113
	[Token(Token = "0x4000459")]
	[FieldOffset(Offset = "0x64")]
	public GameObject[] m_Stars;

	// Token: 0x0400045A RID: 1114
	[Token(Token = "0x400045A")]
	[FieldOffset(Offset = "0x68")]
	public int m_Index;

	// Token: 0x0400045B RID: 1115
	[Token(Token = "0x400045B")]
	[FieldOffset(Offset = "0x6C")]
	public Folder m_Folder;
}
