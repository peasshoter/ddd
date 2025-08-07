using System;
using System.Collections;
using System.Collections.Generic;
using Il2CppDummyDll;
using LitJson;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200012E RID: 302
[Token(Token = "0x200012E")]
public class PKRoomListUI : BaseUI
{
	// Token: 0x170000A0 RID: 160
	// (get) Token: 0x06000794 RID: 1940 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x170000A0")]
	public static PKRoomListUI Instance
	{
		[Token(Token = "0x6000794")]
		[Address(RVA = "0x292670", Offset = "0x291670", VA = "0x10292670")]
		get
		{
			return null;
		}
	}

	// Token: 0x06000795 RID: 1941 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000795")]
	[Address(RVA = "0x290E20", Offset = "0x28FE20", VA = "0x10290E20", Slot = "4")]
	protected override void Awake()
	{
	}

	// Token: 0x06000796 RID: 1942 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x6000796")]
	[Address(RVA = "0x2913C0", Offset = "0x2903C0", VA = "0x102913C0")]
	private PKRoomListItem CreateItem(JsonData item)
	{
		return null;
	}

	// Token: 0x06000797 RID: 1943 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000797")]
	[Address(RVA = "0x2924E0", Offset = "0x2914E0", VA = "0x102924E0", Slot = "7")]
	public override void Show()
	{
	}

	// Token: 0x06000798 RID: 1944 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000798")]
	[Address(RVA = "0x2912E0", Offset = "0x2902E0", VA = "0x102912E0")]
	public void ClearAll()
	{
	}

	// Token: 0x06000799 RID: 1945 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000799")]
	[Address(RVA = "0x292170", Offset = "0x291170", VA = "0x10292170")]
	public void Show(JsonData roomList)
	{
	}

	// Token: 0x0600079A RID: 1946 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x600079A")]
	[Address(RVA = "0x292110", Offset = "0x291110", VA = "0x10292110")]
	private System.Collections.IEnumerator ShowItem()
	{
		return null;
	}

	// Token: 0x0600079B RID: 1947 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600079B")]
	[Address(RVA = "0x292050", Offset = "0x291050", VA = "0x10292050")]
	public void OnNewRoom(JsonData room)
	{
	}

	// Token: 0x0600079C RID: 1948 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600079C")]
	[Address(RVA = "0x291D70", Offset = "0x290D70", VA = "0x10291D70")]
	public void OnCloseRoom(string id, string reason)
	{
	}

	// Token: 0x0600079D RID: 1949 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x600079D")]
	[Address(RVA = "0x290F90", Offset = "0x28FF90", VA = "0x10290F90")]
	public Folder CheckLocalSong(PKRoomListItem item)
	{
		return null;
	}

	// Token: 0x0600079E RID: 1950 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600079E")]
	[Address(RVA = "0x2925D0", Offset = "0x2915D0", VA = "0x102925D0")]
	public PKRoomListUI()
	{
	}

	// Token: 0x0400074B RID: 1867
	[Token(Token = "0x400074B")]
	[FieldOffset(Offset = "0x0")]
	private static PKRoomListUI m_Instance;

	// Token: 0x0400074C RID: 1868
	[Token(Token = "0x400074C")]
	[FieldOffset(Offset = "0x14")]
	private Color m_Color1;

	// Token: 0x0400074D RID: 1869
	[Token(Token = "0x400074D")]
	[FieldOffset(Offset = "0x24")]
	private Color m_Color2;

	// Token: 0x0400074E RID: 1870
	[Token(Token = "0x400074E")]
	[FieldOffset(Offset = "0x34")]
	public Button m_CloseButton;

	// Token: 0x0400074F RID: 1871
	[Token(Token = "0x400074F")]
	[FieldOffset(Offset = "0x38")]
	public Button m_ButtonHelp;

	// Token: 0x04000750 RID: 1872
	[Token(Token = "0x4000750")]
	[FieldOffset(Offset = "0x3C")]
	public Transform m_Content;

	// Token: 0x04000751 RID: 1873
	[Token(Token = "0x4000751")]
	[FieldOffset(Offset = "0x40")]
	public GameObject m_ItemTemp;

	// Token: 0x04000752 RID: 1874
	[Token(Token = "0x4000752")]
	[FieldOffset(Offset = "0x44")]
	private System.Collections.Generic.List<PKRoomListItem> m_ItemList;

	// Token: 0x04000753 RID: 1875
	[Token(Token = "0x4000753")]
	[FieldOffset(Offset = "0x48")]
	private Coroutine m_CoroutineHandle;
}
