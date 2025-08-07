using System;
using System.Collections;
using System.Collections.Generic;
using Il2CppDummyDll;
using LitJson;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200013A RID: 314
[Token(Token = "0x200013A")]
public class RankListUI : BaseUI
{
	// Token: 0x170000A4 RID: 164
	// (get) Token: 0x06000807 RID: 2055 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x170000A4")]
	public static RankListUI Instance
	{
		[Token(Token = "0x6000807")]
		[Address(RVA = "0x2998C0", Offset = "0x2988C0", VA = "0x102998C0")]
		get
		{
			return null;
		}
	}

	// Token: 0x06000808 RID: 2056 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000808")]
	[Address(RVA = "0x2984E0", Offset = "0x2974E0", VA = "0x102984E0", Slot = "4")]
	protected override void Awake()
	{
	}

	// Token: 0x06000809 RID: 2057 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000809")]
	[Address(RVA = "0x2994B0", Offset = "0x2984B0", VA = "0x102994B0", Slot = "7")]
	public override void Show()
	{
	}

	// Token: 0x0600080A RID: 2058 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600080A")]
	[Address(RVA = "0x298680", Offset = "0x297680", VA = "0x10298680")]
	public void SetRankList(JsonData rankList, string type)
	{
	}

	// Token: 0x0600080B RID: 2059 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x600080B")]
	[Address(RVA = "0x299450", Offset = "0x298450", VA = "0x10299450")]
	private System.Collections.IEnumerator ShowItem()
	{
		return null;
	}

	// Token: 0x0600080C RID: 2060 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600080C")]
	[Address(RVA = "0x277DD0", Offset = "0x276DD0", VA = "0x10277DD0", Slot = "5")]
	protected override void OnKeyboardEventUI(EInputDevice type, int deviceID, STInputEvent evt)
	{
	}

	// Token: 0x0600080D RID: 2061 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600080D")]
	[Address(RVA = "0x2997D0", Offset = "0x2987D0", VA = "0x102997D0")]
	public RankListUI()
	{
	}

	// Token: 0x040007AF RID: 1967
	[Token(Token = "0x40007AF")]
	[FieldOffset(Offset = "0x0")]
	private static RankListUI m_Instance;

	// Token: 0x040007B0 RID: 1968
	[Token(Token = "0x40007B0")]
	[FieldOffset(Offset = "0x14")]
	public Button btnClose;

	// Token: 0x040007B1 RID: 1969
	[Token(Token = "0x40007B1")]
	[FieldOffset(Offset = "0x18")]
	public GameObject m_ItemScoreTemp;

	// Token: 0x040007B2 RID: 1970
	[Token(Token = "0x40007B2")]
	[FieldOffset(Offset = "0x1C")]
	public GameObject m_ItemSkillTemp;

	// Token: 0x040007B3 RID: 1971
	[Token(Token = "0x40007B3")]
	[FieldOffset(Offset = "0x20")]
	public Transform m_Content;

	// Token: 0x040007B4 RID: 1972
	[Token(Token = "0x40007B4")]
	[FieldOffset(Offset = "0x24")]
	public Toggle NavButton1;

	// Token: 0x040007B5 RID: 1973
	[Token(Token = "0x40007B5")]
	[FieldOffset(Offset = "0x28")]
	public Toggle NavButton2;

	// Token: 0x040007B6 RID: 1974
	[Token(Token = "0x40007B6")]
	[FieldOffset(Offset = "0x2C")]
	private Color m_Color1;

	// Token: 0x040007B7 RID: 1975
	[Token(Token = "0x40007B7")]
	[FieldOffset(Offset = "0x3C")]
	private Color m_Color2;

	// Token: 0x040007B8 RID: 1976
	[Token(Token = "0x40007B8")]
	[FieldOffset(Offset = "0x4C")]
	private float m_GetScoreTimer;

	// Token: 0x040007B9 RID: 1977
	[Token(Token = "0x40007B9")]
	[FieldOffset(Offset = "0x50")]
	private float m_GetSkillTimer;

	// Token: 0x040007BA RID: 1978
	[Token(Token = "0x40007BA")]
	[FieldOffset(Offset = "0x54")]
	private string currentType;

	// Token: 0x040007BB RID: 1979
	[Token(Token = "0x40007BB")]
	[FieldOffset(Offset = "0x58")]
	private System.Collections.Generic.List<GameObject> m_ItemList;

	// Token: 0x040007BC RID: 1980
	[Token(Token = "0x40007BC")]
	[FieldOffset(Offset = "0x5C")]
	private System.Collections.Generic.Dictionary<string, JsonData> m_JsonDataList;

	// Token: 0x040007BD RID: 1981
	[Token(Token = "0x40007BD")]
	[FieldOffset(Offset = "0x60")]
	private Coroutine m_CoroutineHandle;
}
