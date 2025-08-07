using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000142 RID: 322
[Token(Token = "0x2000142")]
public class GeneralSettingItem : MonoBehaviour
{
	// Token: 0x06000848 RID: 2120 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000848")]
	[Address(RVA = "0x29FC20", Offset = "0x29EC20", VA = "0x1029FC20")]
	private void Start()
	{
	}

	// Token: 0x06000849 RID: 2121 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000849")]
	[Address(RVA = "0x1C0B60", Offset = "0x1BFB60", VA = "0x101C0B60")]
	public GeneralSettingItem()
	{
	}

	// Token: 0x040007FF RID: 2047
	[Token(Token = "0x40007FF")]
	[FieldOffset(Offset = "0xC")]
	public Button m_Button;

	// Token: 0x04000800 RID: 2048
	[Token(Token = "0x4000800")]
	[FieldOffset(Offset = "0x10")]
	public GeneralSettingUI m_UI;

	// Token: 0x04000801 RID: 2049
	[Token(Token = "0x4000801")]
	[FieldOffset(Offset = "0x14")]
	public Text m_Title;

	// Token: 0x04000802 RID: 2050
	[Token(Token = "0x4000802")]
	[FieldOffset(Offset = "0x18")]
	public Text m_OnOff;

	// Token: 0x04000803 RID: 2051
	[Token(Token = "0x4000803")]
	[FieldOffset(Offset = "0x1C")]
	public GameObject m_Selected;
}
