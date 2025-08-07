using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020000C3 RID: 195
[Token(Token = "0x20000C3")]
public class SelectLanguageToggle : MonoBehaviour
{
	// Token: 0x060004C1 RID: 1217 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004C1")]
	[Address(RVA = "0x26DC80", Offset = "0x26CC80", VA = "0x1026DC80")]
	private void Start()
	{
	}

	// Token: 0x060004C2 RID: 1218 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004C2")]
	[Address(RVA = "0x26DAF0", Offset = "0x26CAF0", VA = "0x1026DAF0")]
	private void SetChineseLanguageIsOn(bool isOn)
	{
	}

	// Token: 0x060004C3 RID: 1219 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004C3")]
	[Address(RVA = "0x26DB10", Offset = "0x26CB10", VA = "0x1026DB10")]
	private void SetEnglishLanguageIsOn(bool isOn)
	{
	}

	// Token: 0x060004C4 RID: 1220 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004C4")]
	[Address(RVA = "0x26DB30", Offset = "0x26CB30", VA = "0x1026DB30")]
	private void SetLanguage(LANGUAGE language)
	{
	}

	// Token: 0x060004C5 RID: 1221 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004C5")]
	[Address(RVA = "0x1C0B60", Offset = "0x1BFB60", VA = "0x101C0B60")]
	public SelectLanguageToggle()
	{
	}

	// Token: 0x04000520 RID: 1312
	[Token(Token = "0x4000520")]
	[FieldOffset(Offset = "0xC")]
	public Toggle Chinese_Toggle;

	// Token: 0x04000521 RID: 1313
	[Token(Token = "0x4000521")]
	[FieldOffset(Offset = "0x10")]
	public Toggle English_Toggle;
}
