using System;
using System.Collections.Generic;
using Il2CppDummyDll;

// Token: 0x020000D3 RID: 211
[Token(Token = "0x20000D3")]
public class VS_Rsp
{
	// Token: 0x06000566 RID: 1382 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000566")]
	[Address(RVA = "0x2723F0", Offset = "0x2713F0", VA = "0x102723F0")]
	public static void OnConnected(string data)
	{
	}

	// Token: 0x06000567 RID: 1383 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000567")]
	[Address(RVA = "0x2723D0", Offset = "0x2713D0", VA = "0x102723D0")]
	public static void OnConnectFailed(string data)
	{
	}

	// Token: 0x06000568 RID: 1384 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000568")]
	[Address(RVA = "0x2723D0", Offset = "0x2713D0", VA = "0x102723D0")]
	public static void OnDisconnect(string data)
	{
	}

	// Token: 0x06000569 RID: 1385 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000569")]
	[Address(RVA = "0x2727D0", Offset = "0x2717D0", VA = "0x102727D0")]
	public static void OnLoginRsp(string str)
	{
	}

	// Token: 0x0600056A RID: 1386 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600056A")]
	[Address(RVA = "0x2725D0", Offset = "0x2715D0", VA = "0x102725D0")]
	public static void OnGetRoomListRsp(string str)
	{
	}

	// Token: 0x0600056B RID: 1387 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600056B")]
	[Address(RVA = "0x272460", Offset = "0x271460", VA = "0x10272460")]
	public static void OnEnterTheHallRsp(string str)
	{
	}

	// Token: 0x0600056C RID: 1388 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600056C")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160")]
	public static void OnJoinFromHallRsp(string str)
	{
	}

	// Token: 0x0600056D RID: 1389 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600056D")]
	[Address(RVA = "0x2728D0", Offset = "0x2718D0", VA = "0x102728D0")]
	public static void OnNewRoomNotify(string str)
	{
	}

	// Token: 0x0600056E RID: 1390 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600056E")]
	[Address(RVA = "0x2722D0", Offset = "0x2712D0", VA = "0x102722D0")]
	public static void OnCloseRoomNotify(string str)
	{
	}

	// Token: 0x0600056F RID: 1391 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600056F")]
	[Address(RVA = "0x272FF0", Offset = "0x271FF0", VA = "0x10272FF0")]
	public static void OnStartGameNotify(string str)
	{
	}

	// Token: 0x06000570 RID: 1392 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000570")]
	[Address(RVA = "0x272980", Offset = "0x271980", VA = "0x10272980")]
	public static void OnReadyToWorkNotify(string str)
	{
	}

	// Token: 0x06000571 RID: 1393 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000571")]
	[Address(RVA = "0x272680", Offset = "0x271680", VA = "0x10272680")]
	public static void OnLeaveRoomNotify(string str)
	{
	}

	// Token: 0x06000572 RID: 1394 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000572")]
	[Address(RVA = "0x272EA0", Offset = "0x271EA0", VA = "0x10272EA0")]
	public static void OnSettlementNotify(string str)
	{
	}

	// Token: 0x06000573 RID: 1395 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000573")]
	[Address(RVA = "0x2729E0", Offset = "0x2719E0", VA = "0x102729E0")]
	public static void OnSendEventNotify(string str)
	{
	}

	// Token: 0x06000574 RID: 1396 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000574")]
	[Address(RVA = "0x272DA0", Offset = "0x271DA0", VA = "0x10272DA0")]
	public static void OnServerNotifyRsp(string str)
	{
	}

	// Token: 0x06000575 RID: 1397 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000575")]
	[Address(RVA = "0x1BFE80", Offset = "0x1BEE80", VA = "0x101BFE80")]
	public VS_Rsp()
	{
	}

	// Token: 0x04000566 RID: 1382
	[Token(Token = "0x4000566")]
	[FieldOffset(Offset = "0x0")]
	public static GameScene5 m_Scene;

	// Token: 0x04000567 RID: 1383
	[Token(Token = "0x4000567")]
	[FieldOffset(Offset = "0x4")]
	public static int clientID;

	// Token: 0x04000568 RID: 1384
	[Token(Token = "0x4000568")]
	[FieldOffset(Offset = "0x8")]
	public static long serverTimeMs;

	// Token: 0x04000569 RID: 1385
	[Token(Token = "0x4000569")]
	[FieldOffset(Offset = "0x10")]
	public static System.Collections.Generic.Dictionary<int, string> playerList;

	// Token: 0x0400056A RID: 1386
	[Token(Token = "0x400056A")]
	[FieldOffset(Offset = "0x14")]
	public static System.Action OnLoginCallback;
}
