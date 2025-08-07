using System;
using System.Net.Sockets;
using Il2CppDummyDll;
using UnityEngine;

// Token: 0x020000CE RID: 206
[Token(Token = "0x20000CE")]
public class SocketDebug : MonoBehaviour
{
	// Token: 0x17000055 RID: 85
	// (get) Token: 0x0600053E RID: 1342 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x17000055")]
	public static SocketDebug Instance
	{
		[Token(Token = "0x600053E")]
		[Address(RVA = "0x26F270", Offset = "0x26E270", VA = "0x1026F270")]
		get
		{
			return null;
		}
	}

	// Token: 0x0600053F RID: 1343 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600053F")]
	[Address(RVA = "0x26F020", Offset = "0x26E020", VA = "0x1026F020")]
	private void Awake()
	{
	}

	// Token: 0x06000540 RID: 1344 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000540")]
	[Address(RVA = "0x26F260", Offset = "0x26E260", VA = "0x1026F260")]
	private void Start()
	{
	}

	// Token: 0x06000541 RID: 1345 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000541")]
	[Address(RVA = "0x26F450", Offset = "0x26E450", VA = "0x1026F450")]
	public void openServer()
	{
	}

	// Token: 0x06000542 RID: 1346 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000542")]
	[Address(RVA = "0x26F190", Offset = "0x26E190", VA = "0x1026F190")]
	public static void Send(string str)
	{
	}

	// Token: 0x06000543 RID: 1347 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000543")]
	[Address(RVA = "0x26F2A0", Offset = "0x26E2A0", VA = "0x1026F2A0")]
	private void listen(object o)
	{
	}

	// Token: 0x06000544 RID: 1348 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000544")]
	[Address(RVA = "0x26F050", Offset = "0x26E050", VA = "0x1026F050")]
	private void Received(object o)
	{
	}

	// Token: 0x06000545 RID: 1349 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000545")]
	[Address(RVA = "0x1C0B60", Offset = "0x1BFB60", VA = "0x101C0B60")]
	public SocketDebug()
	{
	}

	// Token: 0x04000552 RID: 1362
	[Token(Token = "0x4000552")]
	[FieldOffset(Offset = "0x0")]
	private static SocketDebug m_Instance;

	// Token: 0x04000553 RID: 1363
	[Token(Token = "0x4000553")]
	[FieldOffset(Offset = "0xC")]
	private Socket socketSend;

	// Token: 0x020000CF RID: 207
	[Token(Token = "0x20000CF")]
	public enum RunEvent
	{
		// Token: 0x04000555 RID: 1365
		[Token(Token = "0x4000555")]
		EventSubFolder = 1,
		// Token: 0x04000556 RID: 1366
		[Token(Token = "0x4000556")]
		EventGameStart,
		// Token: 0x04000557 RID: 1367
		[Token(Token = "0x4000557")]
		EventSettlement,
		// Token: 0x04000558 RID: 1368
		[Token(Token = "0x4000558")]
		EventChip
	}
}
