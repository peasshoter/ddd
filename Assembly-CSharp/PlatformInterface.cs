using System;
using Il2CppDummyDll;

// Token: 0x020000E5 RID: 229
[Token(Token = "0x20000E5")]
public class PlatformInterface
{
	// Token: 0x060005D3 RID: 1491 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60005D3")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160")]
	public static void AndroidAppUpdate(string json)
	{
	}

	// Token: 0x060005D4 RID: 1492 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60005D4")]
	[Address(RVA = "0x27C100", Offset = "0x27B100", VA = "0x1027C100")]
	public static void OpenAlipay(string str)
	{
	}

	// Token: 0x060005D5 RID: 1493 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60005D5")]
	[Address(RVA = "0x27C150", Offset = "0x27B150", VA = "0x1027C150")]
	public static void OpenBrowser(string url)
	{
	}

	// Token: 0x060005D6 RID: 1494 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60005D6")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160")]
	public static void URLRequest(string url)
	{
	}

	// Token: 0x060005D7 RID: 1495 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60005D7")]
	[Address(RVA = "0x27C250", Offset = "0x27B250", VA = "0x1027C250")]
	public static void OpenTaobao(string taoBaoShopId)
	{
	}

	// Token: 0x060005D8 RID: 1496 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60005D8")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160")]
	public static void OpenUsbMidi()
	{
	}

	// Token: 0x060005D9 RID: 1497 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60005D9")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160")]
	public static void tryGetStoragePermission()
	{
	}

	// Token: 0x060005DA RID: 1498 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60005DA")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160")]
	public static void CheckExternalStorage()
	{
	}

	// Token: 0x060005DB RID: 1499 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x60005DB")]
	[Address(RVA = "0x27BEF0", Offset = "0x27AEF0", VA = "0x1027BEF0")]
	public static string GetMacFromHardware()
	{
		return null;
	}

	// Token: 0x060005DC RID: 1500 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60005DC")]
	[Address(RVA = "0x27C370", Offset = "0x27B370", VA = "0x1027C370")]
	public static void StartLauncherExe()
	{
	}

	// Token: 0x060005DD RID: 1501 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60005DD")]
	[Address(RVA = "0x27BE50", Offset = "0x27AE50", VA = "0x1027BE50")]
	public static void FixedTimeZoneError()
	{
	}

	// Token: 0x17000063 RID: 99
	// (get) Token: 0x060005DE RID: 1502 RVA: 0x00002BF8 File Offset: 0x00000DF8
	[Token(Token = "0x17000063")]
	public static bool IsChineseSystem
	{
		[Token(Token = "0x60005DE")]
		[Address(RVA = "0x27C410", Offset = "0x27B410", VA = "0x1027C410")]
		get
		{
			return default(bool);
		}
	}

	// Token: 0x060005DF RID: 1503 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60005DF")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160")]
	public static void IsDeviceSilenced()
	{
	}

	// Token: 0x060005E0 RID: 1504 RVA: 0x00002C10 File Offset: 0x00000E10
	[Token(Token = "0x60005E0")]
	[Address(RVA = "0x2262B0", Offset = "0x2252B0", VA = "0x102262B0")]
	public static bool IsIPhoneX()
	{
		return default(bool);
	}

	// Token: 0x060005E1 RID: 1505 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60005E1")]
	[Address(RVA = "0x1BFE80", Offset = "0x1BEE80", VA = "0x101BFE80")]
	public PlatformInterface()
	{
	}

	// Token: 0x040005B1 RID: 1457
	[Token(Token = "0x40005B1")]
	[FieldOffset(Offset = "0x0")]
	public static bool useExternalStorage;

	// Token: 0x040005B2 RID: 1458
	[Token(Token = "0x40005B2")]
	[FieldOffset(Offset = "0x4")]
	public static string externalStorage;

	// Token: 0x040005B3 RID: 1459
	[Token(Token = "0x40005B3")]
	public const string internalStorage = "/storage/emulated/0/";
}
