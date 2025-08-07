using System;
using System.Collections;
using System.Collections.Generic;
using Il2CppDummyDll;
using LitJson;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200008F RID: 143
[Token(Token = "0x200008F")]
public class HomeUI : BaseUI
{
	// Token: 0x1700003B RID: 59
	// (get) Token: 0x06000373 RID: 883 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x1700003B")]
	public static HomeUI Instance
	{
		[Token(Token = "0x6000373")]
		[Address(RVA = "0x24E710", Offset = "0x24D710", VA = "0x1024E710")]
		get
		{
			return null;
		}
	}

	// Token: 0x06000374 RID: 884 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000374")]
	[Address(RVA = "0x249AF0", Offset = "0x248AF0", VA = "0x10249AF0", Slot = "4")]
	protected override void Awake()
	{
	}

	// Token: 0x06000375 RID: 885 RVA: 0x00002970 File Offset: 0x00000B70
	[Token(Token = "0x6000375")]
	[Address(RVA = "0x24AAD0", Offset = "0x249AD0", VA = "0x1024AAD0")]
	private int GetActivedItemCount(HomePanelType viewType)
	{
		return 0;
	}

	// Token: 0x06000376 RID: 886 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x6000376")]
	[Address(RVA = "0x24A590", Offset = "0x249590", VA = "0x1024A590")]
	private System.Collections.IEnumerator CoroutineCreate(HomePanelType viewType, System.Collections.Generic.List<Folder> dList, Folder backItem)
	{
		return null;
	}

	// Token: 0x06000377 RID: 887 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000377")]
	[Address(RVA = "0x24D3C0", Offset = "0x24C3C0", VA = "0x1024D3C0")]
	public void RemoveItem(HomePanelType viewType, ItemH item)
	{
	}

	// Token: 0x06000378 RID: 888 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000378")]
	[Address(RVA = "0x24A660", Offset = "0x249660", VA = "0x1024A660")]
	public void CreateItemList(HomePanelType viewType, System.Collections.Generic.List<Folder> dataList, Folder backItem, string songPkgName = "")
	{
	}

	// Token: 0x06000379 RID: 889 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000379")]
	[Address(RVA = "0x24E040", Offset = "0x24D040", VA = "0x1024E040")]
	public void StopCreateItemList()
	{
	}

	// Token: 0x0600037A RID: 890 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x600037A")]
	[Address(RVA = "0x24A600", Offset = "0x249600", VA = "0x1024A600")]
	private System.Collections.IEnumerator CoroutineShowScrollView(HomePanelType type)
	{
		return null;
	}

	// Token: 0x0600037B RID: 891 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600037B")]
	[Address(RVA = "0x24DFB0", Offset = "0x24CFB0", VA = "0x1024DFB0")]
	public void Show(HomePanelType type)
	{
	}

	// Token: 0x0600037C RID: 892 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600037C")]
	[Address(RVA = "0x24CE70", Offset = "0x24BE70", VA = "0x1024CE70")]
	public void RefreshRightPanel(Folder itemData)
	{
	}

	// Token: 0x0600037D RID: 893 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600037D")]
	[Address(RVA = "0x24CA30", Offset = "0x24BA30", VA = "0x1024CA30")]
	public void RefreshPKButton()
	{
	}

	// Token: 0x0600037E RID: 894 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600037E")]
	[Address(RVA = "0x24CC90", Offset = "0x24BC90", VA = "0x1024CC90")]
	public void RefreshRightAlbumImg(Sprite img)
	{
	}

	// Token: 0x0600037F RID: 895 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x600037F")]
	[Address(RVA = "0x24AA70", Offset = "0x249A70", VA = "0x1024AA70")]
	private System.Collections.IEnumerator FadeInSongLevel(System.Collections.Generic.List<string> dtxList)
	{
		return null;
	}

	// Token: 0x06000380 RID: 896 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000380")]
	[Address(RVA = "0x24D2F0", Offset = "0x24C2F0", VA = "0x1024D2F0")]
	public void RefreshSongLevelList(int idx)
	{
	}

	// Token: 0x06000381 RID: 897 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000381")]
	[Address(RVA = "0x24A940", Offset = "0x249940", VA = "0x1024A940")]
	public void DeactiveAllItem(HomePanelType viewType)
	{
	}

	// Token: 0x06000382 RID: 898 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000382")]
	[Address(RVA = "0x24ABF0", Offset = "0x249BF0", VA = "0x1024ABF0")]
	public void NotifyBuySongPkgDone()
	{
	}

	// Token: 0x06000383 RID: 899 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000383")]
	[Address(RVA = "0x24C870", Offset = "0x24B870", VA = "0x1024C870")]
	public void RefreshBuyPkgRoot(Folder folder)
	{
	}

	// Token: 0x06000384 RID: 900 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000384")]
	[Address(RVA = "0x24DF40", Offset = "0x24CF40", VA = "0x1024DF40", Slot = "7")]
	public override void Show()
	{
	}

	// Token: 0x06000385 RID: 901 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000385")]
	[Address(RVA = "0x24D4E0", Offset = "0x24C4E0", VA = "0x1024D4E0")]
	public void ResetStartButton()
	{
	}

	// Token: 0x06000386 RID: 902 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000386")]
	[Address(RVA = "0x24B730", Offset = "0x24A730", VA = "0x1024B730")]
	public void OnLeft()
	{
	}

	// Token: 0x06000387 RID: 903 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000387")]
	[Address(RVA = "0x24BDF0", Offset = "0x24ADF0", VA = "0x1024BDF0")]
	public void OnRight()
	{
	}

	// Token: 0x06000388 RID: 904 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000388")]
	[Address(RVA = "0x24C300", Offset = "0x24B300", VA = "0x1024C300")]
	public void OnUp()
	{
	}

	// Token: 0x06000389 RID: 905 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000389")]
	[Address(RVA = "0x24AC80", Offset = "0x249C80", VA = "0x1024AC80")]
	public void OnDown()
	{
	}

	// Token: 0x0600038A RID: 906 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600038A")]
	[Address(RVA = "0x24D550", Offset = "0x24C550", VA = "0x1024D550")]
	private void SelectLevel()
	{
	}

	// Token: 0x0600038B RID: 907 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600038B")]
	[Address(RVA = "0x24B290", Offset = "0x24A290", VA = "0x1024B290", Slot = "5")]
	protected override void OnKeyboardEventUI(EInputDevice type, int deviceID, STInputEvent evt)
	{
	}

	// Token: 0x0600038C RID: 908 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600038C")]
	[Address(RVA = "0x24BCF0", Offset = "0x24ACF0", VA = "0x1024BCF0", Slot = "6")]
	protected override void OnPadEventUI(EInputDevice type, int deviceID, STInputEvent evt)
	{
	}

	// Token: 0x0600038D RID: 909 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600038D")]
	[Address(RVA = "0x24D750", Offset = "0x24C750", VA = "0x1024D750")]
	public void SetIPhoneXScreen(bool isIPhoneX)
	{
	}

	// Token: 0x0600038E RID: 910 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600038E")]
	[Address(RVA = "0x24D7C0", Offset = "0x24C7C0", VA = "0x1024D7C0")]
	public void SetSongRankList(JsonData rankList)
	{
	}

	// Token: 0x0600038F RID: 911 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x600038F")]
	[Address(RVA = "0x24DEE0", Offset = "0x24CEE0", VA = "0x1024DEE0")]
	private System.Collections.IEnumerator ShowItem()
	{
		return null;
	}

	// Token: 0x06000390 RID: 912 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000390")]
	[Address(RVA = "0x24E660", Offset = "0x24D660", VA = "0x1024E660")]
	public HomeUI()
	{
	}

	// Token: 0x040003E1 RID: 993
	[Token(Token = "0x40003E1")]
	[FieldOffset(Offset = "0x0")]
	private static HomeUI m_Instance;

	// Token: 0x040003E2 RID: 994
	[Token(Token = "0x40003E2")]
	[FieldOffset(Offset = "0x14")]
	public GameObject m_Panel1;

	// Token: 0x040003E3 RID: 995
	[Token(Token = "0x40003E3")]
	[FieldOffset(Offset = "0x18")]
	public GameObject m_Panel2;

	// Token: 0x040003E4 RID: 996
	[Token(Token = "0x40003E4")]
	[FieldOffset(Offset = "0x1C")]
	public RectTransform[] m_ScrollView;

	// Token: 0x040003E5 RID: 997
	[Token(Token = "0x40003E5")]
	[FieldOffset(Offset = "0x20")]
	public ScrollRect[] m_ScrollRect;

	// Token: 0x040003E6 RID: 998
	[Token(Token = "0x40003E6")]
	[FieldOffset(Offset = "0x24")]
	public GridLayoutGroup[] m_LayoutGroup;

	// Token: 0x040003E7 RID: 999
	[Token(Token = "0x40003E7")]
	[FieldOffset(Offset = "0x28")]
	public Text m_LocalFolderHelp;

	// Token: 0x040003E8 RID: 1000
	[Token(Token = "0x40003E8")]
	[FieldOffset(Offset = "0x2C")]
	public GameObject m_ItemH;

	// Token: 0x040003E9 RID: 1001
	[Token(Token = "0x40003E9")]
	[FieldOffset(Offset = "0x30")]
	public GameObject m_ItemV;

	// Token: 0x040003EA RID: 1002
	[Token(Token = "0x40003EA")]
	[FieldOffset(Offset = "0x34")]
	public GameObject m_ItemSongLevel;

	// Token: 0x040003EB RID: 1003
	[Token(Token = "0x40003EB")]
	[FieldOffset(Offset = "0x38")]
	public GameObject m_RightLightRoot;

	// Token: 0x040003EC RID: 1004
	[Token(Token = "0x40003EC")]
	[FieldOffset(Offset = "0x3C")]
	public GameObject m_TopRoot;

	// Token: 0x040003ED RID: 1005
	[Token(Token = "0x40003ED")]
	[FieldOffset(Offset = "0x40")]
	public GameObject m_NavRoot;

	// Token: 0x040003EE RID: 1006
	[Token(Token = "0x40003EE")]
	[FieldOffset(Offset = "0x44")]
	public GameObject m_RightPanel;

	// Token: 0x040003EF RID: 1007
	[Token(Token = "0x40003EF")]
	[FieldOffset(Offset = "0x48")]
	public GameObject m_StartGameTips;

	// Token: 0x040003F0 RID: 1008
	[Token(Token = "0x40003F0")]
	[FieldOffset(Offset = "0x4C")]
	public GameObject m_DownloadTips;

	// Token: 0x040003F1 RID: 1009
	[Token(Token = "0x40003F1")]
	[FieldOffset(Offset = "0x50")]
	private GameObject m_SongLevelRoot;

	// Token: 0x040003F2 RID: 1010
	[Token(Token = "0x40003F2")]
	[FieldOffset(Offset = "0x54")]
	private GameObject m_SongInfoRoot;

	// Token: 0x040003F3 RID: 1011
	[Token(Token = "0x40003F3")]
	[FieldOffset(Offset = "0x58")]
	private GameObject m_RandomPanelRoot;

	// Token: 0x040003F4 RID: 1012
	[Token(Token = "0x40003F4")]
	[FieldOffset(Offset = "0x5C")]
	public ShortcutPads m_ShortcutPads;

	// Token: 0x040003F5 RID: 1013
	[Token(Token = "0x40003F5")]
	[FieldOffset(Offset = "0x60")]
	public GameObject m_BuyPkgRoot;

	// Token: 0x040003F6 RID: 1014
	[Token(Token = "0x40003F6")]
	[FieldOffset(Offset = "0x64")]
	private Button m_BuySongPkgButton;

	// Token: 0x040003F7 RID: 1015
	[Token(Token = "0x40003F7")]
	[FieldOffset(Offset = "0x68")]
	public Image[] m_RightAlbumImg;

	// Token: 0x040003F8 RID: 1016
	[Token(Token = "0x40003F8")]
	[FieldOffset(Offset = "0x6C")]
	public Text m_Composer;

	// Token: 0x040003F9 RID: 1017
	[Token(Token = "0x40003F9")]
	[FieldOffset(Offset = "0x70")]
	public Text m_SongNumber;

	// Token: 0x040003FA RID: 1018
	[Token(Token = "0x40003FA")]
	[FieldOffset(Offset = "0x74")]
	public ItemH m_SubFolderBack;

	// Token: 0x040003FB RID: 1019
	[Token(Token = "0x40003FB")]
	[FieldOffset(Offset = "0x78")]
	public ItemSongLevel[] m_SongLevelItemList;

	// Token: 0x040003FC RID: 1020
	[Token(Token = "0x40003FC")]
	[FieldOffset(Offset = "0x7C")]
	public Transform m_SongRankContent;

	// Token: 0x040003FD RID: 1021
	[Token(Token = "0x40003FD")]
	[FieldOffset(Offset = "0x80")]
	public GameObject m_SongRankRoot;

	// Token: 0x040003FE RID: 1022
	[Token(Token = "0x40003FE")]
	[FieldOffset(Offset = "0x84")]
	public GameObject m_SongRankItemTemp;

	// Token: 0x040003FF RID: 1023
	[Token(Token = "0x40003FF")]
	[FieldOffset(Offset = "0x88")]
	public Button m_SongRankListButton;

	// Token: 0x04000400 RID: 1024
	[Token(Token = "0x4000400")]
	[FieldOffset(Offset = "0x8C")]
	public Button m_SongRankListCloseButton;

	// Token: 0x04000401 RID: 1025
	[Token(Token = "0x4000401")]
	[FieldOffset(Offset = "0x90")]
	public Button m_RandomStart;

	// Token: 0x04000402 RID: 1026
	[Token(Token = "0x4000402")]
	[FieldOffset(Offset = "0x4")]
	public static System.Collections.Generic.Dictionary<HomePanelType, System.Collections.Generic.List<ItemH>> m_ItemPools;

	// Token: 0x04000403 RID: 1027
	[Token(Token = "0x4000403")]
	[FieldOffset(Offset = "0x8")]
	public static System.Collections.Generic.Dictionary<string, Sprite> m_PreImagePools;

	// Token: 0x04000404 RID: 1028
	[Token(Token = "0x4000404")]
	[FieldOffset(Offset = "0xC")]
	public static int m_CurSongLevelIndex;

	// Token: 0x04000405 RID: 1029
	[Token(Token = "0x4000405")]
	[FieldOffset(Offset = "0x10")]
	public static HomePanelType m_PanelType;

	// Token: 0x04000406 RID: 1030
	[Token(Token = "0x4000406")]
	[FieldOffset(Offset = "0x14")]
	public static string m_CurSongPkgName;

	// Token: 0x04000407 RID: 1031
	[Token(Token = "0x4000407")]
	[FieldOffset(Offset = "0x18")]
	private static Sprite m_DefaultPreviewImage;

	// Token: 0x04000408 RID: 1032
	[Token(Token = "0x4000408")]
	[FieldOffset(Offset = "0x94")]
	public int lastIndexOfRootFolder;

	// Token: 0x04000409 RID: 1033
	[Token(Token = "0x4000409")]
	[FieldOffset(Offset = "0x98")]
	public Button m_StartGameButton;

	// Token: 0x0400040A RID: 1034
	[Token(Token = "0x400040A")]
	[FieldOffset(Offset = "0x9C")]
	public Button m_CreateRoomButton;

	// Token: 0x0400040B RID: 1035
	[Token(Token = "0x400040B")]
	[FieldOffset(Offset = "0xA0")]
	public Button m_LeaveRoomButton;

	// Token: 0x0400040C RID: 1036
	[Token(Token = "0x400040C")]
	[FieldOffset(Offset = "0xA4")]
	private Coroutine m_CreateCoroutine;

	// Token: 0x0400040D RID: 1037
	[Token(Token = "0x400040D")]
	[FieldOffset(Offset = "0xA8")]
	private Coroutine m_FadeInSongLevelCoroutine;

	// Token: 0x0400040E RID: 1038
	[Token(Token = "0x400040E")]
	[FieldOffset(Offset = "0xAC")]
	private int curAlbumIdx;

	// Token: 0x0400040F RID: 1039
	[Token(Token = "0x400040F")]
	[FieldOffset(Offset = "0xB0")]
	private Folder curNotPurchasedSongPkg;

	// Token: 0x04000410 RID: 1040
	[Token(Token = "0x4000410")]
	[FieldOffset(Offset = "0xB4")]
	private float m_KeyPressTime;

	// Token: 0x04000411 RID: 1041
	[Token(Token = "0x4000411")]
	[FieldOffset(Offset = "0xB8")]
	private Coroutine m_CoroutineHandle;

	// Token: 0x04000412 RID: 1042
	[Token(Token = "0x4000412")]
	[FieldOffset(Offset = "0xBC")]
	private System.Collections.Generic.List<GameObject> m_RankList;

	// Token: 0x04000413 RID: 1043
	[Token(Token = "0x4000413")]
	[FieldOffset(Offset = "0xC0")]
	private Color m_Color1;

	// Token: 0x04000414 RID: 1044
	[Token(Token = "0x4000414")]
	[FieldOffset(Offset = "0xD0")]
	private Color m_Color2;
}
