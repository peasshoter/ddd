using System;
using Il2CppDummyDll;
using UnityEngine.UI;

// Token: 0x02000140 RID: 320
[Token(Token = "0x2000140")]
public class SearchUI : BaseUI
{
	// Token: 0x170000AB RID: 171
	// (get) Token: 0x06000832 RID: 2098 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x170000AB")]
	public static SearchUI Instance
	{
		[Token(Token = "0x6000832")]
		[Address(RVA = "0x29AC50", Offset = "0x299C50", VA = "0x1029AC50")]
		get
		{
			return null;
		}
	}

	// Token: 0x06000833 RID: 2099 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000833")]
	[Address(RVA = "0x29A900", Offset = "0x299900", VA = "0x1029A900", Slot = "4")]
	protected override void Awake()
	{
	}

	// Token: 0x06000834 RID: 2100 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000834")]
	[Address(RVA = "0x29A9F0", Offset = "0x2999F0", VA = "0x1029A9F0", Slot = "5")]
	protected override void OnKeyboardEventUI(EInputDevice type, int deviceID, STInputEvent evt)
	{
	}

	// Token: 0x06000835 RID: 2101 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000835")]
	[Address(RVA = "0x29AC00", Offset = "0x299C00", VA = "0x1029AC00")]
	public SearchUI()
	{
	}

	// Token: 0x040007E1 RID: 2017
	[Token(Token = "0x40007E1")]
	[FieldOffset(Offset = "0x0")]
	private static SearchUI m_Instance;

	// Token: 0x040007E2 RID: 2018
	[Token(Token = "0x40007E2")]
	[FieldOffset(Offset = "0x14")]
	public Button btnSearch;

	// Token: 0x040007E3 RID: 2019
	[Token(Token = "0x40007E3")]
	[FieldOffset(Offset = "0x18")]
	public Button btnClose;

	// Token: 0x040007E4 RID: 2020
	[Token(Token = "0x40007E4")]
	[FieldOffset(Offset = "0x1C")]
	public Toggle toggle1;

	// Token: 0x040007E5 RID: 2021
	[Token(Token = "0x40007E5")]
	[FieldOffset(Offset = "0x20")]
	public Toggle toggle2;

	// Token: 0x040007E6 RID: 2022
	[Token(Token = "0x40007E6")]
	[FieldOffset(Offset = "0x24")]
	public InputField m_InputSongName;
}
