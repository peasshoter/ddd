using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200009A RID: 154
[Token(Token = "0x200009A")]
public class HorseLamp2 : MonoBehaviour
{
	// Token: 0x17000045 RID: 69
	// (get) Token: 0x060003C5 RID: 965 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x17000045")]
	public static HorseLamp2 Instance
	{
		[Token(Token = "0x60003C5")]
		[Address(RVA = "0x24EE40", Offset = "0x24DE40", VA = "0x1024EE40")]
		get
		{
			return null;
		}
	}

	// Token: 0x060003C6 RID: 966 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60003C6")]
	[Address(RVA = "0x24E750", Offset = "0x24D750", VA = "0x1024E750")]
	private void Awake()
	{
	}

	// Token: 0x060003C7 RID: 967 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60003C7")]
	[Address(RVA = "0x24E7B0", Offset = "0x24D7B0", VA = "0x1024E7B0")]
	public static void CreateLabel(string text)
	{
	}

	// Token: 0x060003C8 RID: 968 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60003C8")]
	[Address(RVA = "0x24E850", Offset = "0x24D850", VA = "0x1024E850")]
	private void Update()
	{
	}

	// Token: 0x060003C9 RID: 969 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60003C9")]
	[Address(RVA = "0x1C0B60", Offset = "0x1BFB60", VA = "0x101C0B60")]
	public HorseLamp2()
	{
	}

	// Token: 0x0400043D RID: 1085
	[Token(Token = "0x400043D")]
	[FieldOffset(Offset = "0x0")]
	private static HorseLamp2 mInstance;

	// Token: 0x0400043E RID: 1086
	[Token(Token = "0x400043E")]
	[FieldOffset(Offset = "0xC")]
	public GameObject m_Root;

	// Token: 0x0400043F RID: 1087
	[Token(Token = "0x400043F")]
	[FieldOffset(Offset = "0x10")]
	public Text m_MoveText;

	// Token: 0x04000440 RID: 1088
	[Token(Token = "0x4000440")]
	[FieldOffset(Offset = "0x14")]
	public RectTransform m_MoveTextRect;

	// Token: 0x04000441 RID: 1089
	[Token(Token = "0x4000441")]
	[FieldOffset(Offset = "0x4")]
	private static System.Collections.Generic.List<string> m_ListTemp;

	// Token: 0x04000442 RID: 1090
	[Token(Token = "0x4000442")]
	private const float spaceWidth = 8f;

	// Token: 0x04000443 RID: 1091
	[Token(Token = "0x4000443")]
	private const string spaceStr = "                ";

	// Token: 0x04000444 RID: 1092
	[Token(Token = "0x4000444")]
	[FieldOffset(Offset = "0x18")]
	private bool isTooManyCharacters;
}
