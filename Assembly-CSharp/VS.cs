using System;
using Il2CppDummyDll;
using LitJson;

// Token: 0x020000D2 RID: 210
[Token(Token = "0x20000D2")]
public class VS
{
	// Token: 0x06000552 RID: 1362 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000552")]
	[Address(RVA = "0x270F40", Offset = "0x26FF40", VA = "0x10270F40")]
	public static void Init()
	{
	}

	// Token: 0x06000553 RID: 1363 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000553")]
	[Address(RVA = "0x2738A0", Offset = "0x2728A0", VA = "0x102738A0")]
	public static void _FixedUpdate()
	{
	}

	// Token: 0x06000554 RID: 1364 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000554")]
	[Address(RVA = "0x273650", Offset = "0x272650", VA = "0x10273650")]
	public static void Send(JsonData data)
	{
	}

	// Token: 0x06000555 RID: 1365 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000555")]
	[Address(RVA = "0x270C30", Offset = "0x26FC30", VA = "0x10270C30")]
	public static void Connect(System.Action onLoginCallback)
	{
	}

	// Token: 0x06000556 RID: 1366 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000556")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160")]
	public static void Reconnect()
	{
	}

	// Token: 0x06000557 RID: 1367 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000557")]
	[Address(RVA = "0x271BF0", Offset = "0x270BF0", VA = "0x10271BF0")]
	public static void Login(string mac)
	{
	}

	// Token: 0x06000558 RID: 1368 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000558")]
	[Address(RVA = "0x271DF0", Offset = "0x270DF0", VA = "0x10271DF0")]
	public static void Logout()
	{
	}

	// Token: 0x06000559 RID: 1369 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000559")]
	[Address(RVA = "0x270DE0", Offset = "0x26FDE0", VA = "0x10270DE0")]
	public static void GetRoomList()
	{
	}

	// Token: 0x0600055A RID: 1370 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600055A")]
	[Address(RVA = "0x272230", Offset = "0x271230", VA = "0x10272230")]
	public static void RealGetRoomList()
	{
	}

	// Token: 0x0600055B RID: 1371 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600055B")]
	[Address(RVA = "0x270CE0", Offset = "0x26FCE0", VA = "0x10270CE0")]
	public static void CreateRoom(GameRunConfig config)
	{
	}

	// Token: 0x0600055C RID: 1372 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600055C")]
	[Address(RVA = "0x271F30", Offset = "0x270F30", VA = "0x10271F30")]
	public static void RealCreateRoom()
	{
	}

	// Token: 0x0600055D RID: 1373 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600055D")]
	[Address(RVA = "0x2719B0", Offset = "0x2709B0", VA = "0x102719B0")]
	public static void JoinRoom(GameRunConfig config)
	{
	}

	// Token: 0x0600055E RID: 1374 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600055E")]
	[Address(RVA = "0x271E90", Offset = "0x270E90", VA = "0x10271E90")]
	public static void ReadyToWork()
	{
	}

	// Token: 0x0600055F RID: 1375 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600055F")]
	[Address(RVA = "0x273590", Offset = "0x272590", VA = "0x10273590")]
	public static void SendEvent(JsonData content)
	{
	}

	// Token: 0x06000560 RID: 1376 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000560")]
	[Address(RVA = "0x273720", Offset = "0x272720", VA = "0x10273720")]
	public static void Settlement(JsonData content)
	{
	}

	// Token: 0x06000561 RID: 1377 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000561")]
	[Address(RVA = "0x271B00", Offset = "0x270B00", VA = "0x10271B00")]
	public static void LeaveRoom(bool forceQuit = false)
	{
	}

	// Token: 0x17000057 RID: 87
	// (get) Token: 0x06000562 RID: 1378 RVA: 0x00002B50 File Offset: 0x00000D50
	[Token(Token = "0x17000057")]
	public static bool IsConnected
	{
		[Token(Token = "0x6000562")]
		[Address(RVA = "0x273A80", Offset = "0x272A80", VA = "0x10273A80")]
		get
		{
			return default(bool);
		}
	}

	// Token: 0x06000563 RID: 1379 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000563")]
	[Address(RVA = "0x2737E0", Offset = "0x2727E0", VA = "0x102737E0")]
	public static void SocketClose()
	{
	}

	// Token: 0x06000564 RID: 1380 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000564")]
	[Address(RVA = "0x1BFE80", Offset = "0x1BEE80", VA = "0x101BFE80")]
	public VS()
	{
	}

	// Token: 0x04000560 RID: 1376
	[Token(Token = "0x4000560")]
	[FieldOffset(Offset = "0x0")]
	public static string m_Host;

	// Token: 0x04000561 RID: 1377
	[Token(Token = "0x4000561")]
	[FieldOffset(Offset = "0x4")]
	public static int m_Port;

	// Token: 0x04000562 RID: 1378
	[Token(Token = "0x4000562")]
	[FieldOffset(Offset = "0x8")]
	private static SocketClient4 tcpSocket;

	// Token: 0x04000563 RID: 1379
	[Token(Token = "0x4000563")]
	[FieldOffset(Offset = "0xC")]
	private static float m_HeartBeatTimer;

	// Token: 0x04000564 RID: 1380
	[Token(Token = "0x4000564")]
	[FieldOffset(Offset = "0x10")]
	public static bool IsLocalPK;

	// Token: 0x04000565 RID: 1381
	[Token(Token = "0x4000565")]
	[FieldOffset(Offset = "0x14")]
	public static GameRunConfig m_CurrentSongPK;
}
