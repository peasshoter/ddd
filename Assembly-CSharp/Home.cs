using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using Il2CppDummyDll;
using UnityEngine;

// Token: 0x02000074 RID: 116
[Token(Token = "0x2000074")]
public class Home
{
	// Token: 0x06000300 RID: 768 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x6000300")]
	[Address(RVA = "0x2382E0", Offset = "0x2372E0", VA = "0x102382E0")]
	private static string Encryption(string str)
	{
		return null;
	}

	// Token: 0x06000301 RID: 769 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x6000301")]
	[Address(RVA = "0x238B30", Offset = "0x237B30", VA = "0x10238B30")]
	private static string GetRelativePath(string path)
	{
		return null;
	}

	// Token: 0x06000302 RID: 770 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x6000302")]
	[Address(RVA = "0x238800", Offset = "0x237800", VA = "0x10238800")]
	private static string GetAbsolutePath(string path)
	{
		return null;
	}

	// Token: 0x06000303 RID: 771 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000303")]
	[Address(RVA = "0x23A5C0", Offset = "0x2395C0", VA = "0x1023A5C0")]
	public static void LoadFavorites()
	{
	}

	// Token: 0x06000304 RID: 772 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000304")]
	[Address(RVA = "0x23CAE0", Offset = "0x23BAE0", VA = "0x1023CAE0")]
	private static void SaveFavorites()
	{
	}

	// Token: 0x06000305 RID: 773 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000305")]
	[Address(RVA = "0x239FF0", Offset = "0x238FF0", VA = "0x10239FF0")]
	private static void LoadFavoritesSong(string backFolder)
	{
	}

	// Token: 0x06000306 RID: 774 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000306")]
	[Address(RVA = "0x23B830", Offset = "0x23A830", VA = "0x1023B830")]
	private static void OnClickDeleteFav(ItemH item)
	{
	}

	// Token: 0x06000307 RID: 775 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000307")]
	[Address(RVA = "0x237330", Offset = "0x236330", VA = "0x10237330")]
	public static void AddFavorites(Folder data)
	{
	}

	// Token: 0x06000308 RID: 776 RVA: 0x00002760 File Offset: 0x00000960
	[Token(Token = "0x6000308")]
	[Address(RVA = "0x238BC0", Offset = "0x237BC0", VA = "0x10238BC0")]
	public static bool IsFavorites(Folder data)
	{
		return default(bool);
	}

	// Token: 0x06000309 RID: 777 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000309")]
	[Address(RVA = "0x23E0E0", Offset = "0x23D0E0", VA = "0x1023E0E0")]
	public static void StopScanFolder()
	{
	}

	// Token: 0x0600030A RID: 778 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600030A")]
	[Address(RVA = "0x2383F0", Offset = "0x2373F0", VA = "0x102383F0")]
	public static void EnterSubFolder(string rootPath, string curFolder, ScrollViewType type)
	{
	}

	// Token: 0x0600030B RID: 779 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x600030B")]
	[Address(RVA = "0x23CE40", Offset = "0x23BE40", VA = "0x1023CE40")]
	public static System.Collections.IEnumerator ScanNetLibFolder(string rootPath, string curFolder, ScrollViewType type)
	{
		return null;
	}

	// Token: 0x0600030C RID: 780 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600030C")]
	[Address(RVA = "0x23B470", Offset = "0x23A470", VA = "0x1023B470")]
	public static void OnChangeView(ScrollViewType type, string genre = "")
	{
	}

	// Token: 0x0600030D RID: 781 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600030D")]
	[Address(RVA = "0x23BA30", Offset = "0x23AA30", VA = "0x1023BA30")]
	public static void OnFavorites()
	{
	}

	// Token: 0x0600030E RID: 782 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600030E")]
	[Address(RVA = "0x23BBF0", Offset = "0x23ABF0", VA = "0x1023BBF0")]
	public static void OnSearch(string keyword, bool includeCustom, bool deepSearch)
	{
	}

	// Token: 0x0600030F RID: 783 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600030F")]
	[Address(RVA = "0x23B930", Offset = "0x23A930", VA = "0x1023B930")]
	private static void OnClickDelete(ItemH item)
	{
	}

	// Token: 0x06000310 RID: 784 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000310")]
	[Address(RVA = "0x23BE50", Offset = "0x23AE50", VA = "0x1023BE50")]
	public static void OnSelectItem(ItemH item)
	{
	}

	// Token: 0x06000311 RID: 785 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x6000311")]
	[Address(RVA = "0x2389A0", Offset = "0x2379A0", VA = "0x102389A0")]
	private static Folder GetFolderFromCache(string songPkgName)
	{
		return null;
	}

	// Token: 0x06000312 RID: 786 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000312")]
	[Address(RVA = "0x23D200", Offset = "0x23C200", VA = "0x1023D200")]
	public static void StartDownload(string songPkgName, ProgressListener listener = null, bool retry = false)
	{
	}

	// Token: 0x06000313 RID: 787 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000313")]
	[Address(RVA = "0x23D090", Offset = "0x23C090", VA = "0x1023D090")]
	private static void StartDownload(Folder folder, ProgressListener listener, bool retry)
	{
	}

	// Token: 0x06000314 RID: 788 RVA: 0x00002778 File Offset: 0x00000978
	[Token(Token = "0x6000314")]
	[Address(RVA = "0x2375C0", Offset = "0x2365C0", VA = "0x102375C0")]
	public static bool ChooseSongLevel(int idx)
	{
		return default(bool);
	}

	// Token: 0x06000315 RID: 789 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000315")]
	[Address(RVA = "0x23D960", Offset = "0x23C960", VA = "0x1023D960")]
	public static void StartGame(bool isCreateRoom)
	{
	}

	// Token: 0x06000316 RID: 790 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000316")]
	[Address(RVA = "0x23CF90", Offset = "0x23BF90", VA = "0x1023CF90")]
	public static void SetRightPreviewImage(ItemH item)
	{
	}

	// Token: 0x06000317 RID: 791 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000317")]
	[Address(RVA = "0x2377C0", Offset = "0x2367C0", VA = "0x102377C0")]
	public static void CombineServerFolderInfo(FolderInfo serverInfo)
	{
	}

	// Token: 0x06000318 RID: 792 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x6000318")]
	[Address(RVA = "0x238200", Offset = "0x237200", VA = "0x10238200")]
	public static System.Collections.IEnumerator CoroutineReflashNetDtxFiles(FolderInfo serverInfo)
	{
		return null;
	}

	// Token: 0x06000319 RID: 793 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000319")]
	[Address(RVA = "0x23C980", Offset = "0x23B980", VA = "0x1023C980")]
	public static void ReDownloadCurrentSongPkg(string msg, string songPkgName, bool retry = false)
	{
	}

	// Token: 0x0600031A RID: 794 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600031A")]
	[Address(RVA = "0x23C8C0", Offset = "0x23B8C0", VA = "0x1023C8C0")]
	public static void RandomStart()
	{
	}

	// Token: 0x0600031B RID: 795 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x600031B")]
	[Address(RVA = "0x23CA90", Offset = "0x23BA90", VA = "0x1023CA90")]
	private static System.Collections.IEnumerator RealRandomStart()
	{
		return null;
	}

	// Token: 0x0600031C RID: 796 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x600031C")]
	[Address(RVA = "0x23CDD0", Offset = "0x23BDD0", VA = "0x1023CDD0")]
	public static System.Collections.IEnumerator ScanLocalFolder(string rootPath, string curFolder, ScrollViewType type, bool isLoadSetFile)
	{
		return null;
	}

	// Token: 0x0600031D RID: 797 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x600031D")]
	[Address(RVA = "0x23CD60", Offset = "0x23BD60", VA = "0x1023CD60")]
	private static System.Collections.IEnumerator ScanLocalFolderThread(string rootPath, string parentFolderPath, Folder localFolder, bool isLoadSetFile)
	{
		return null;
	}

	// Token: 0x0600031E RID: 798 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600031E")]
	[Address(RVA = "0x238CE0", Offset = "0x237CE0", VA = "0x10238CE0")]
	private static void LoadBoxDef(System.IO.DirectoryInfo directoryInfo, ref Folder localFolder)
	{
	}

	// Token: 0x0600031F RID: 799 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x600031F")]
	[Address(RVA = "0x23ABE0", Offset = "0x239BE0", VA = "0x1023ABE0")]
	public static Folder LoadSongInfo(string absolutePath, Folder song = null)
	{
		return null;
	}

	// Token: 0x06000320 RID: 800 RVA: 0x00002790 File Offset: 0x00000990
	[Token(Token = "0x6000320")]
	[Address(RVA = "0x238F60", Offset = "0x237F60", VA = "0x10238F60")]
	private static bool LoadDefaultSongInfo(ref Folder song, System.IO.DirectoryInfo directoryInfo)
	{
		return default(bool);
	}

	// Token: 0x06000321 RID: 801 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x6000321")]
	[Address(RVA = "0x239AB0", Offset = "0x238AB0", VA = "0x10239AB0")]
	public static string LoadDtxBgmMD5(string fullDtxpath)
	{
		return null;
	}

	// Token: 0x06000322 RID: 802 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000322")]
	[Address(RVA = "0x23CBC0", Offset = "0x23BBC0", VA = "0x1023CBC0")]
	private static void ScanFolder(ref System.Collections.Generic.List<Folder> tempPath, string keyword, string rootPath, string path, bool deepSearch, int deep = 0)
	{
	}

	// Token: 0x06000323 RID: 803 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x6000323")]
	[Address(RVA = "0x238260", Offset = "0x237260", VA = "0x10238260")]
	private static System.Collections.IEnumerator CoroutineSearchSong(ScrollViewType viewType, string netDtxRoot, string dtxRoot, string keyword, bool includeLocal, bool deepSearch)
	{
		return null;
	}

	// Token: 0x06000324 RID: 804 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000324")]
	[Address(RVA = "0x23CEA0", Offset = "0x23BEA0", VA = "0x1023CEA0")]
	public static void SearchSong(ScrollViewType viewType, string netDtxRoot, string dtxRoot, string keyword, bool includeCustom, bool deepSearch)
	{
	}

	// Token: 0x06000325 RID: 805 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000325")]
	[Address(RVA = "0x1BFE80", Offset = "0x1BEE80", VA = "0x101BFE80")]
	public Home()
	{
	}

	// Token: 0x04000346 RID: 838
	[Token(Token = "0x4000346")]
	[FieldOffset(Offset = "0x0")]
	private static System.Collections.Generic.List<string> m_Favorites;

	// Token: 0x04000347 RID: 839
	[Token(Token = "0x4000347")]
	[FieldOffset(Offset = "0x4")]
	public static FolderInfo serverFolderInfo;

	// Token: 0x04000348 RID: 840
	[Token(Token = "0x4000348")]
	[FieldOffset(Offset = "0x8")]
	public static System.Collections.Generic.Dictionary<string, int> m_SongNameToID;

	// Token: 0x04000349 RID: 841
	[Token(Token = "0x4000349")]
	[FieldOffset(Offset = "0xC")]
	public static System.Collections.Generic.Dictionary<string, System.Collections.Generic.List<Folder>> cacheList;

	// Token: 0x0400034A RID: 842
	[Token(Token = "0x400034A")]
	[FieldOffset(Offset = "0x10")]
	public static ScrollViewType m_CurrentScrollView;

	// Token: 0x0400034B RID: 843
	[Token(Token = "0x400034B")]
	[FieldOffset(Offset = "0x14")]
	public static string m_CurrentSelectGenre;

	// Token: 0x0400034C RID: 844
	[Token(Token = "0x400034C")]
	[FieldOffset(Offset = "0x18")]
	public static Coroutine m_ScanFolderCoroutine;

	// Token: 0x0400034D RID: 845
	[Token(Token = "0x400034D")]
	[FieldOffset(Offset = "0x1C")]
	public static System.Collections.Generic.List<ItemH> selectItemPath;

	// Token: 0x0400034E RID: 846
	[Token(Token = "0x400034E")]
	[FieldOffset(Offset = "0x20")]
	public static ItemH selectedItem;

	// Token: 0x0400034F RID: 847
	[Token(Token = "0x400034F")]
	[FieldOffset(Offset = "0x24")]
	private static int EnterGameCount;

	// Token: 0x04000350 RID: 848
	[Token(Token = "0x4000350")]
	[FieldOffset(Offset = "0x28")]
	private static float LastEnterGameTime;

	// Token: 0x04000351 RID: 849
	[Token(Token = "0x4000351")]
	[FieldOffset(Offset = "0x2C")]
	private static float m_ScanFolderPercent;

	// Token: 0x04000352 RID: 850
	[Token(Token = "0x4000352")]
	[FieldOffset(Offset = "0x30")]
	private static System.Threading.Thread m_ThreadScanFolder;

	// Token: 0x04000353 RID: 851
	[Token(Token = "0x4000353")]
	[FieldOffset(Offset = "0x34")]
	private static bool isDone;

	// Token: 0x02000075 RID: 117
	[Token(Token = "0x2000075")]
	private class SongPkgCompare : System.Collections.Generic.IComparer<Folder>
	{
		// Token: 0x06000327 RID: 807 RVA: 0x000027A8 File Offset: 0x000009A8
		[Token(Token = "0x6000327")]
		[Address(RVA = "0x2511C0", Offset = "0x2501C0", VA = "0x102511C0", Slot = "4")]
		public int Compare(Folder a, Folder b)
		{
			return 0;
		}

		// Token: 0x06000328 RID: 808 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000328")]
		[Address(RVA = "0x1BFE80", Offset = "0x1BEE80", VA = "0x101BFE80")]
		public SongPkgCompare()
		{
		}
	}
}
