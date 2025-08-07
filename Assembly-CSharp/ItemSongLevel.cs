using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200009C RID: 156
[Token(Token = "0x200009C")]
public class ItemSongLevel : MonoBehaviour
{
	// Token: 0x060003D6 RID: 982 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60003D6")]
	[Address(RVA = "0x250910", Offset = "0x24F910", VA = "0x10250910")]
	private void Awake()
	{
	}

	// Token: 0x060003D7 RID: 983 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60003D7")]
	[Address(RVA = "0x250990", Offset = "0x24F990", VA = "0x10250990")]
	public void OnClick()
	{
	}

	// Token: 0x060003D8 RID: 984 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60003D8")]
	[Address(RVA = "0x250AA0", Offset = "0x24FAA0", VA = "0x10250AA0")]
	public void Refresh(bool isSelected = false)
	{
	}

	// Token: 0x060003D9 RID: 985 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60003D9")]
	[Address(RVA = "0x250C70", Offset = "0x24FC70", VA = "0x10250C70")]
	public ItemSongLevel()
	{
	}

	// Token: 0x0400045C RID: 1116
	[Token(Token = "0x400045C")]
	[FieldOffset(Offset = "0xC")]
	public Button m_Button;

	// Token: 0x0400045D RID: 1117
	[Token(Token = "0x400045D")]
	[FieldOffset(Offset = "0x10")]
	public GameObject m_Bg;

	// Token: 0x0400045E RID: 1118
	[Token(Token = "0x400045E")]
	[FieldOffset(Offset = "0x14")]
	public GameObject m_BgSelected;

	// Token: 0x0400045F RID: 1119
	[Token(Token = "0x400045F")]
	[FieldOffset(Offset = "0x18")]
	public GameObject m_BgDisabled;

	// Token: 0x04000460 RID: 1120
	[Token(Token = "0x4000460")]
	[FieldOffset(Offset = "0x1C")]
	public Text m_Text;

	// Token: 0x04000461 RID: 1121
	[Token(Token = "0x4000461")]
	[FieldOffset(Offset = "0x20")]
	public string m_Label;

	// Token: 0x04000462 RID: 1122
	[Token(Token = "0x4000462")]
	[FieldOffset(Offset = "0x24")]
	public string m_DtxFile;

	// Token: 0x04000463 RID: 1123
	[Token(Token = "0x4000463")]
	[FieldOffset(Offset = "0x28")]
	public Folder m_Data;

	// Token: 0x04000464 RID: 1124
	[Token(Token = "0x4000464")]
	[FieldOffset(Offset = "0x2C")]
	public int m_Index;
}
