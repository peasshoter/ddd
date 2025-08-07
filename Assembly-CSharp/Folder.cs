using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

// Token: 0x0200008A RID: 138
[Token(Token = "0x200008A")]
public class Folder
{
	// Token: 0x0600036F RID: 879 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600036F")]
	[Address(RVA = "0x249890", Offset = "0x248890", VA = "0x10249890")]
	public Folder(FolderType type)
	{
	}

	// Token: 0x1700003A RID: 58
	// (get) Token: 0x06000370 RID: 880 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x1700003A")]
	public string PreviewImagePath
	{
		[Token(Token = "0x6000370")]
		[Address(RVA = "0x249A50", Offset = "0x248A50", VA = "0x10249A50")]
		get
		{
			return null;
		}
	}

	// Token: 0x0400039B RID: 923
	[Token(Token = "0x400039B")]
	[FieldOffset(Offset = "0x8")]
	public FolderType folderType;

	// Token: 0x0400039C RID: 924
	[Token(Token = "0x400039C")]
	[FieldOffset(Offset = "0xC")]
	public ItemH m_ItemUI;

	// Token: 0x0400039D RID: 925
	[Token(Token = "0x400039D")]
	[FieldOffset(Offset = "0x10")]
	public int song_id;

	// Token: 0x0400039E RID: 926
	[Token(Token = "0x400039E")]
	[FieldOffset(Offset = "0x14")]
	public string title;

	// Token: 0x0400039F RID: 927
	[Token(Token = "0x400039F")]
	[FieldOffset(Offset = "0x18")]
	public string curFolder;

	// Token: 0x040003A0 RID: 928
	[Token(Token = "0x40003A0")]
	[FieldOffset(Offset = "0x1C")]
	public string rootFolder;

	// Token: 0x040003A1 RID: 929
	[Token(Token = "0x40003A1")]
	[FieldOffset(Offset = "0x20")]
	public int folderid;

	// Token: 0x040003A2 RID: 930
	[Token(Token = "0x40003A2")]
	[FieldOffset(Offset = "0x24")]
	public int price;

	// Token: 0x040003A3 RID: 931
	[Token(Token = "0x40003A3")]
	[FieldOffset(Offset = "0x28")]
	public int free;

	// Token: 0x040003A4 RID: 932
	[Token(Token = "0x40003A4")]
	[FieldOffset(Offset = "0x2C")]
	public int level;

	// Token: 0x040003A5 RID: 933
	[Token(Token = "0x40003A5")]
	[FieldOffset(Offset = "0x30")]
	public int order;

	// Token: 0x040003A6 RID: 934
	[Token(Token = "0x40003A6")]
	[FieldOffset(Offset = "0x34")]
	public int size;

	// Token: 0x040003A7 RID: 935
	[Token(Token = "0x40003A7")]
	[FieldOffset(Offset = "0x38")]
	public string genre;

	// Token: 0x040003A8 RID: 936
	[Token(Token = "0x40003A8")]
	[FieldOffset(Offset = "0x3C")]
	public string freeTime;

	// Token: 0x040003A9 RID: 937
	[Token(Token = "0x40003A9")]
	[FieldOffset(Offset = "0x40")]
	public System.DateTime dtUploadTime;

	// Token: 0x040003AA RID: 938
	[Token(Token = "0x40003AA")]
	[FieldOffset(Offset = "0x48")]
	public string preImage;

	// Token: 0x040003AB RID: 939
	[Token(Token = "0x40003AB")]
	[FieldOffset(Offset = "0x4C")]
	public System.Collections.Generic.List<Folder> folderList;

	// Token: 0x040003AC RID: 940
	[Token(Token = "0x40003AC")]
	[FieldOffset(Offset = "0x50")]
	public bool isNew;

	// Token: 0x040003AD RID: 941
	[Token(Token = "0x40003AD")]
	[FieldOffset(Offset = "0x51")]
	public bool isLimitedTimeFree;

	// Token: 0x040003AE RID: 942
	[Token(Token = "0x40003AE")]
	[FieldOffset(Offset = "0x54")]
	public Sprite preImageSprite;

	// Token: 0x040003AF RID: 943
	[Token(Token = "0x40003AF")]
	[FieldOffset(Offset = "0x58")]
	public DownloadState state;

	// Token: 0x040003B0 RID: 944
	[Token(Token = "0x40003B0")]
	[FieldOffset(Offset = "0x5C")]
	public DownloadTask downloadTask;

	// Token: 0x040003B1 RID: 945
	[Token(Token = "0x40003B1")]
	[FieldOffset(Offset = "0x60")]
	public System.Action<ItemH> onClick;

	// Token: 0x040003B2 RID: 946
	[Token(Token = "0x40003B2")]
	[FieldOffset(Offset = "0x64")]
	public System.Action<ItemH> onClickDelete;

	// Token: 0x040003B3 RID: 947
	[Token(Token = "0x40003B3")]
	[FieldOffset(Offset = "0x68")]
	public System.Action<float, string> onDownloadProgress;

	// Token: 0x040003B4 RID: 948
	[Token(Token = "0x40003B4")]
	[FieldOffset(Offset = "0x6C")]
	public System.Action onDownloadFinish;

	// Token: 0x040003B5 RID: 949
	[Token(Token = "0x40003B5")]
	[FieldOffset(Offset = "0x70")]
	public string mpeg;

	// Token: 0x040003B6 RID: 950
	[Token(Token = "0x40003B6")]
	[FieldOffset(Offset = "0x74")]
	public string comboPath;

	// Token: 0x040003B7 RID: 951
	[Token(Token = "0x40003B7")]
	[FieldOffset(Offset = "0x78")]
	public string skin;

	// Token: 0x040003B8 RID: 952
	[Token(Token = "0x40003B8")]
	[FieldOffset(Offset = "0x7C")]
	public string metro;

	// Token: 0x040003B9 RID: 953
	[Token(Token = "0x40003B9")]
	[FieldOffset(Offset = "0x80")]
	public string is3D;

	// Token: 0x040003BA RID: 954
	[Token(Token = "0x40003BA")]
	[FieldOffset(Offset = "0x84")]
	public string dtxLabel;

	// Token: 0x040003BB RID: 955
	[Token(Token = "0x40003BB")]
	[FieldOffset(Offset = "0x88")]
	public string dtxFile;

	// Token: 0x040003BC RID: 956
	[Token(Token = "0x40003BC")]
	[FieldOffset(Offset = "0x8C")]
	public string dtxFullPath;

	// Token: 0x040003BD RID: 957
	[Token(Token = "0x40003BD")]
	[FieldOffset(Offset = "0x90")]
	public string md5;

	// Token: 0x040003BE RID: 958
	[Token(Token = "0x40003BE")]
	[FieldOffset(Offset = "0x94")]
	public string artist;

	// Token: 0x040003BF RID: 959
	[Token(Token = "0x40003BF")]
	[FieldOffset(Offset = "0x98")]
	public string dlevel;

	// Token: 0x040003C0 RID: 960
	[Token(Token = "0x40003C0")]
	[FieldOffset(Offset = "0x9C")]
	public string preSound;

	// Token: 0x040003C1 RID: 961
	[Token(Token = "0x40003C1")]
	[FieldOffset(Offset = "0xA0")]
	public string bpm;

	// Token: 0x040003C2 RID: 962
	[Token(Token = "0x40003C2")]
	[FieldOffset(Offset = "0xA4")]
	public string bgmFile;

	// Token: 0x040003C3 RID: 963
	[Token(Token = "0x40003C3")]
	[FieldOffset(Offset = "0xA8")]
	public int bgmOffset;

	// Token: 0x040003C4 RID: 964
	[Token(Token = "0x40003C4")]
	[FieldOffset(Offset = "0xAC")]
	public string bgImage;

	// Token: 0x040003C5 RID: 965
	[Token(Token = "0x40003C5")]
	[FieldOffset(Offset = "0xB0")]
	public int directoryTime;

	// Token: 0x040003C6 RID: 966
	[Token(Token = "0x40003C6")]
	[FieldOffset(Offset = "0xB4")]
	public System.Collections.Generic.List<string> dtxLabels;

	// Token: 0x040003C7 RID: 967
	[Token(Token = "0x40003C7")]
	[FieldOffset(Offset = "0xB8")]
	public System.Collections.Generic.List<string> dtxFiles;
}
