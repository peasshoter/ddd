using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

// Token: 0x02000099 RID: 153
[Token(Token = "0x2000099")]
public class HorseLamp : MonoBehaviour
{
	// Token: 0x17000044 RID: 68
	// (get) Token: 0x060003BF RID: 959 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x17000044")]
	public static HorseLamp Instance
	{
		[Token(Token = "0x60003BF")]
		[Address(RVA = "0x24F7C0", Offset = "0x24E7C0", VA = "0x1024F7C0")]
		get
		{
			return null;
		}
	}

	// Token: 0x060003C0 RID: 960 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60003C0")]
	[Address(RVA = "0x24EE80", Offset = "0x24DE80", VA = "0x1024EE80")]
	private void Awake()
	{
	}

	// Token: 0x060003C1 RID: 961 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60003C1")]
	[Address(RVA = "0x24EF00", Offset = "0x24DF00", VA = "0x1024EF00")]
	public static void CreateLabel(string text)
	{
	}

	// Token: 0x060003C2 RID: 962 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60003C2")]
	[Address(RVA = "0x24F0E0", Offset = "0x24E0E0", VA = "0x1024F0E0")]
	private void FixedUpdate()
	{
	}

	// Token: 0x060003C3 RID: 963 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60003C3")]
	[Address(RVA = "0x1C0B60", Offset = "0x1BFB60", VA = "0x101C0B60")]
	public HorseLamp()
	{
	}

	// Token: 0x04000437 RID: 1079
	[Token(Token = "0x4000437")]
	[FieldOffset(Offset = "0x0")]
	private static HorseLamp mInstance;

	// Token: 0x04000438 RID: 1080
	[Token(Token = "0x4000438")]
	[FieldOffset(Offset = "0xC")]
	public GameObject m_Root;

	// Token: 0x04000439 RID: 1081
	[Token(Token = "0x4000439")]
	[FieldOffset(Offset = "0x10")]
	public GameObject m_Viewport;

	// Token: 0x0400043A RID: 1082
	[Token(Token = "0x400043A")]
	[FieldOffset(Offset = "0x14")]
	public GameObject m_LabelTemp;

	// Token: 0x0400043B RID: 1083
	[Token(Token = "0x400043B")]
	[FieldOffset(Offset = "0x4")]
	private static System.Collections.Generic.List<GameObject> m_List;

	// Token: 0x0400043C RID: 1084
	[Token(Token = "0x400043C")]
	[FieldOffset(Offset = "0x8")]
	private static System.Collections.Generic.List<GameObject> m_ListTemp;
}
