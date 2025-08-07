using System;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000158 RID: 344
[Token(Token = "0x2000158")]
public class StatementUI : BaseUI
{
	// Token: 0x170000B4 RID: 180
	// (get) Token: 0x060008C9 RID: 2249 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x170000B4")]
	public static StatementUI Instance
	{
		[Token(Token = "0x60008C9")]
		[Address(RVA = "0x2AD080", Offset = "0x2AC080", VA = "0x102AD080")]
		get
		{
			return null;
		}
	}

	// Token: 0x060008CA RID: 2250 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60008CA")]
	[Address(RVA = "0x2ACAD0", Offset = "0x2ABAD0", VA = "0x102ACAD0", Slot = "4")]
	protected override void Awake()
	{
	}

	// Token: 0x060008CB RID: 2251 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60008CB")]
	[Address(RVA = "0x2ACDE0", Offset = "0x2ABDE0", VA = "0x102ACDE0")]
	public void OnAgree(GameObject go)
	{
	}

	// Token: 0x060008CC RID: 2252 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60008CC")]
	[Address(RVA = "0x1C0980", Offset = "0x1BF980", VA = "0x101C0980")]
	public void OnDisagree(GameObject go)
	{
	}

	// Token: 0x060008CD RID: 2253 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60008CD")]
	[Address(RVA = "0x1C0980", Offset = "0x1BF980", VA = "0x101C0980")]
	private void Quit()
	{
	}

	// Token: 0x060008CE RID: 2254 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60008CE")]
	[Address(RVA = "0x2ACFA0", Offset = "0x2ABFA0", VA = "0x102ACFA0")]
	private void OnSelect(int idx)
	{
	}

	// Token: 0x060008CF RID: 2255 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60008CF")]
	[Address(RVA = "0x2ACEF0", Offset = "0x2ABEF0", VA = "0x102ACEF0", Slot = "6")]
	protected override void OnPadEventUI(EInputDevice type, int deviceID, STInputEvent evt)
	{
	}

	// Token: 0x060008D0 RID: 2256 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60008D0")]
	[Address(RVA = "0x2ACE30", Offset = "0x2ABE30", VA = "0x102ACE30", Slot = "5")]
	protected override void OnKeyboardEventUI(EInputDevice type, int deviceID, STInputEvent evt)
	{
	}

	// Token: 0x060008D1 RID: 2257 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60008D1")]
	[Address(RVA = "0x2AD030", Offset = "0x2AC030", VA = "0x102AD030")]
	public StatementUI()
	{
	}

	// Token: 0x040008A3 RID: 2211
	[Token(Token = "0x40008A3")]
	[FieldOffset(Offset = "0x0")]
	private static StatementUI m_Instance;

	// Token: 0x040008A4 RID: 2212
	[Token(Token = "0x40008A4")]
	[FieldOffset(Offset = "0x14")]
	private Toggle consentToggle;

	// Token: 0x040008A5 RID: 2213
	[Token(Token = "0x40008A5")]
	[FieldOffset(Offset = "0x18")]
	private TextMeshProUGUI statementText;

	// Token: 0x040008A6 RID: 2214
	[Token(Token = "0x40008A6")]
	[FieldOffset(Offset = "0x1C")]
	public bool isGo;

	// Token: 0x040008A7 RID: 2215
	[Token(Token = "0x40008A7")]
	[FieldOffset(Offset = "0x20")]
	public GameObject[] m_SelectedPic;

	// Token: 0x040008A8 RID: 2216
	[Token(Token = "0x40008A8")]
	[FieldOffset(Offset = "0x24")]
	private int m_CurSelected;
}
