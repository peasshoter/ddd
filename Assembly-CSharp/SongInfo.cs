using System;
using Il2CppDummyDll;

// Token: 0x0200008B RID: 139
[Token(Token = "0x200008B")]
public class SongInfo
{
	// Token: 0x06000371 RID: 881 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000371")]
	[Address(RVA = "0x251170", Offset = "0x250170", VA = "0x10251170")]
	public SongInfo()
	{
	}

	// Token: 0x040003C8 RID: 968
	[Token(Token = "0x40003C8")]
	[FieldOffset(Offset = "0x8")]
	public int song_id;

	// Token: 0x040003C9 RID: 969
	[Token(Token = "0x40003C9")]
	[FieldOffset(Offset = "0xC")]
	public string title;

	// Token: 0x040003CA RID: 970
	[Token(Token = "0x40003CA")]
	[FieldOffset(Offset = "0x10")]
	public string songPath;
}
