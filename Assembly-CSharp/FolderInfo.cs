using System;
using System.Collections.Generic;
using Il2CppDummyDll;

// Token: 0x0200008C RID: 140
[Token(Token = "0x200008C")]
public class FolderInfo
{
	// Token: 0x06000372 RID: 882 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000372")]
	[Address(RVA = "0x2497B0", Offset = "0x2487B0", VA = "0x102497B0")]
	public FolderInfo()
	{
	}

	// Token: 0x040003CB RID: 971
	[Token(Token = "0x40003CB")]
	[FieldOffset(Offset = "0x8")]
	public int folderid;

	// Token: 0x040003CC RID: 972
	[Token(Token = "0x40003CC")]
	[FieldOffset(Offset = "0xC")]
	public string folderPath;

	// Token: 0x040003CD RID: 973
	[Token(Token = "0x40003CD")]
	[FieldOffset(Offset = "0x10")]
	public string folderName;

	// Token: 0x040003CE RID: 974
	[Token(Token = "0x40003CE")]
	[FieldOffset(Offset = "0x14")]
	public string folderZipPath;

	// Token: 0x040003CF RID: 975
	[Token(Token = "0x40003CF")]
	[FieldOffset(Offset = "0x18")]
	public string freeTime;

	// Token: 0x040003D0 RID: 976
	[Token(Token = "0x40003D0")]
	[FieldOffset(Offset = "0x1C")]
	public string uploadTime;

	// Token: 0x040003D1 RID: 977
	[Token(Token = "0x40003D1")]
	[FieldOffset(Offset = "0x20")]
	public string genre;

	// Token: 0x040003D2 RID: 978
	[Token(Token = "0x40003D2")]
	[FieldOffset(Offset = "0x24")]
	public int price;

	// Token: 0x040003D3 RID: 979
	[Token(Token = "0x40003D3")]
	[FieldOffset(Offset = "0x28")]
	public int isAppleAudit;

	// Token: 0x040003D4 RID: 980
	[Token(Token = "0x40003D4")]
	[FieldOffset(Offset = "0x2C")]
	public int size;

	// Token: 0x040003D5 RID: 981
	[Token(Token = "0x40003D5")]
	[FieldOffset(Offset = "0x30")]
	public int free;

	// Token: 0x040003D6 RID: 982
	[Token(Token = "0x40003D6")]
	[FieldOffset(Offset = "0x34")]
	public int level;

	// Token: 0x040003D7 RID: 983
	[Token(Token = "0x40003D7")]
	[FieldOffset(Offset = "0x38")]
	public int order;

	// Token: 0x040003D8 RID: 984
	[Token(Token = "0x40003D8")]
	[FieldOffset(Offset = "0x3C")]
	public System.Collections.Generic.List<FolderInfo> folderList;

	// Token: 0x040003D9 RID: 985
	[Token(Token = "0x40003D9")]
	[FieldOffset(Offset = "0x40")]
	public System.Collections.Generic.List<SongInfo> songList;
}
