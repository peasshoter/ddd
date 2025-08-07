using System;
using System.Text;
using Il2CppDummyDll;

// Token: 0x02000003 RID: 3
[Token(Token = "0x2000003")]
public class AppConst
{
	// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000001")]
	[Address(RVA = "0x1BF950", Offset = "0x1BE950", VA = "0x101BF950")]
	public static void Initialize(ServerAndress host)
	{
	}

	// Token: 0x17000001 RID: 1
	// (get) Token: 0x06000002 RID: 2 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x17000001")]
	public static string DataPath
	{
		[Token(Token = "0x6000002")]
		[Address(RVA = "0x1BFFA0", Offset = "0x1BEFA0", VA = "0x101BFFA0")]
		get
		{
			return null;
		}
	}

	// Token: 0x17000002 RID: 2
	// (get) Token: 0x06000003 RID: 3 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x17000002")]
	public static string SkinPath
	{
		[Token(Token = "0x6000003")]
		[Address(RVA = "0x1C0260", Offset = "0x1BF260", VA = "0x101C0260")]
		get
		{
			return null;
		}
	}

	// Token: 0x17000003 RID: 3
	// (get) Token: 0x06000004 RID: 4 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x17000003")]
	public static string CustomConfigPath
	{
		[Token(Token = "0x6000004")]
		[Address(RVA = "0x1BFE90", Offset = "0x1BEE90", VA = "0x101BFE90")]
		get
		{
			return null;
		}
	}

	// Token: 0x17000004 RID: 4
	// (get) Token: 0x06000005 RID: 5 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x17000004")]
	public static string DtxFilePath
	{
		[Token(Token = "0x6000005")]
		[Address(RVA = "0x1C0060", Offset = "0x1BF060", VA = "0x101C0060")]
		get
		{
			return null;
		}
	}

	// Token: 0x17000005 RID: 5
	// (get) Token: 0x06000006 RID: 6 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x17000005")]
	public static string NetDtxFilePath
	{
		[Token(Token = "0x6000006")]
		[Address(RVA = "0x1C0160", Offset = "0x1BF160", VA = "0x101C0160")]
		get
		{
			return null;
		}
	}

	// Token: 0x06000007 RID: 7 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x6000007")]
	[Address(RVA = "0x1BF3F0", Offset = "0x1BE3F0", VA = "0x101BF3F0")]
	public static string GetDeviceInformation()
	{
		return null;
	}

	// Token: 0x06000008 RID: 8 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x6000008")]
	[Address(RVA = "0x1BF290", Offset = "0x1BE290", VA = "0x101BF290")]
	public static string ConvertToUTF8(byte[] buff)
	{
		return null;
	}

	// Token: 0x06000009 RID: 9 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x6000009")]
	[Address(RVA = "0x1BF820", Offset = "0x1BE820", VA = "0x101BF820")]
	public static System.Text.Encoding GetType(string filePath)
	{
		return null;
	}

	// Token: 0x0600000A RID: 10 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x600000A")]
	[Address(RVA = "0x1BF690", Offset = "0x1BE690", VA = "0x101BF690")]
	public static System.Text.Encoding GetType(byte[] ss)
	{
		return null;
	}

	// Token: 0x0600000B RID: 11 RVA: 0x00002058 File Offset: 0x00000258
	[Token(Token = "0x600000B")]
	[Address(RVA = "0x1BFC20", Offset = "0x1BEC20", VA = "0x101BFC20")]
	private static bool IsUTF8Bytes(byte[] data)
	{
		return default(bool);
	}

	// Token: 0x0600000C RID: 12 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x600000C")]
	[Address(RVA = "0x1BFCE0", Offset = "0x1BECE0", VA = "0x101BFCE0")]
	public static string ReplaceSeparatorChar(string path)
	{
		return null;
	}

	// Token: 0x0600000D RID: 13 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600000D")]
	[Address(RVA = "0x1BFE80", Offset = "0x1BEE80", VA = "0x101BFE80")]
	public AppConst()
	{
	}

	// Token: 0x04000006 RID: 6
	[Token(Token = "0x4000006")]
	public const string defaultUpdateWeb = "http://www.dtx2020.com";

	// Token: 0x04000007 RID: 7
	[Token(Token = "0x4000007")]
	public const string appStoreUrl = "https://apps.apple.com/cn/app/dtx2020/id1514582995";

	// Token: 0x04000008 RID: 8
	[Token(Token = "0x4000008")]
	public const string LocalHost = "127.0.0.1";

	// Token: 0x04000009 RID: 9
	[Token(Token = "0x4000009")]
	public const string ProductionHost = "47.102.118.66";

	// Token: 0x0400000A RID: 10
	[Token(Token = "0x400000A")]
	public const string OuterTestHost = "121.89.208.251";

	// Token: 0x0400000B RID: 11
	[Token(Token = "0x400000B")]
	public const string InnerTestHost = "192.168.10.146";

	// Token: 0x0400000C RID: 12
	[Token(Token = "0x400000C")]
	[FieldOffset(Offset = "0x0")]
	public static string GameSrvHost;

	// Token: 0x0400000D RID: 13
	[Token(Token = "0x400000D")]
	public const int GameSrvPort = 8714;

	// Token: 0x0400000E RID: 14
	[Token(Token = "0x400000E")]
	public const int GameSrvWebPort = 8715;

	// Token: 0x0400000F RID: 15
	[Token(Token = "0x400000F")]
	[FieldOffset(Offset = "0x4")]
	private static string _dataPath;

	// Token: 0x04000010 RID: 16
	[Token(Token = "0x4000010")]
	[FieldOffset(Offset = "0x8")]
	private static string _skinPath;

	// Token: 0x04000011 RID: 17
	[Token(Token = "0x4000011")]
	[FieldOffset(Offset = "0xC")]
	private static string _customConfigPath;

	// Token: 0x04000012 RID: 18
	[Token(Token = "0x4000012")]
	[FieldOffset(Offset = "0x10")]
	private static string _dtxFilePath;

	// Token: 0x04000013 RID: 19
	[Token(Token = "0x4000013")]
	[FieldOffset(Offset = "0x14")]
	private static string _netDtxFilePath;

	// Token: 0x04000014 RID: 20
	[Token(Token = "0x4000014")]
	[FieldOffset(Offset = "0x18")]
	public static string defaultSoundPath;

	// Token: 0x04000015 RID: 21
	[Token(Token = "0x4000015")]
	[FieldOffset(Offset = "0x1C")]
	public static string streamingAssetsPath;
}
