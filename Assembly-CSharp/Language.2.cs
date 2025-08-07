using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

// Token: 0x020000C1 RID: 193
[Token(Token = "0x20000C1")]
public class Language : MonoBehaviour
{
	// Token: 0x17000053 RID: 83
	// (get) Token: 0x060004B6 RID: 1206 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x17000053")]
	public static Language Instance
	{
		[Token(Token = "0x60004B6")]
		[Address(RVA = "0x2610C0", Offset = "0x2600C0", VA = "0x102610C0")]
		get
		{
			return null;
		}
	}

	// Token: 0x060004B7 RID: 1207 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004B7")]
	[Address(RVA = "0x260BC0", Offset = "0x25FBC0", VA = "0x10260BC0")]
	public void Awake()
	{
	}

	// Token: 0x060004B8 RID: 1208 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004B8")]
	[Address(RVA = "0x260F90", Offset = "0x25FF90", VA = "0x10260F90")]
	public void SetCurrentLanguageValue(LANGUAGE language)
	{
	}

	// Token: 0x060004B9 RID: 1209 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x60004B9")]
	[Address(RVA = "0x260DC0", Offset = "0x25FDC0", VA = "0x10260DC0")]
	public string GetLanguageText(string key, string gameObjName = "")
	{
		return null;
	}

	// Token: 0x060004BA RID: 1210 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x60004BA")]
	[Address(RVA = "0x260F00", Offset = "0x25FF00", VA = "0x10260F00")]
	public static string Get(string key)
	{
		return null;
	}

	// Token: 0x060004BB RID: 1211 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004BB")]
	[Address(RVA = "0x261030", Offset = "0x260030", VA = "0x10261030")]
	public Language()
	{
	}

	// Token: 0x0400051B RID: 1307
	[Token(Token = "0x400051B")]
	[FieldOffset(Offset = "0xC")]
	[SerializeField]
	public LANGUAGE currentLanguage;

	// Token: 0x0400051C RID: 1308
	[Token(Token = "0x400051C")]
	[FieldOffset(Offset = "0x10")]
	public System.Collections.Generic.Dictionary<string, string> ChineseDictionary;

	// Token: 0x0400051D RID: 1309
	[Token(Token = "0x400051D")]
	[FieldOffset(Offset = "0x14")]
	public System.Collections.Generic.Dictionary<string, string> EnglishDictionary;

	// Token: 0x0400051E RID: 1310
	[Token(Token = "0x400051E")]
	[FieldOffset(Offset = "0x0")]
	private static Language m_Instance;
}
