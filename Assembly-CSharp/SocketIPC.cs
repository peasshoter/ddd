using System;
using System.Net.Sockets;
using System.Threading;
using Il2CppDummyDll;
using UnityEngine;

// Token: 0x020000D0 RID: 208
[Token(Token = "0x20000D0")]
public class SocketIPC : MonoBehaviour
{
	// Token: 0x17000056 RID: 86
	// (get) Token: 0x06000546 RID: 1350 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x17000056")]
	public static SocketIPC Instance
	{
		[Token(Token = "0x6000546")]
		[Address(RVA = "0x26FB40", Offset = "0x26EB40", VA = "0x1026FB40")]
		get
		{
			return null;
		}
	}

	// Token: 0x06000547 RID: 1351 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000547")]
	[Address(RVA = "0x26F680", Offset = "0x26E680", VA = "0x1026F680")]
	private void Awake()
	{
	}

	// Token: 0x06000548 RID: 1352 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000548")]
	[Address(RVA = "0x26FDA0", Offset = "0x26EDA0", VA = "0x1026FDA0")]
	public void openServer()
	{
	}

	// Token: 0x06000549 RID: 1353 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000549")]
	[Address(RVA = "0x26FA50", Offset = "0x26EA50", VA = "0x1026FA50")]
	public static void Send(string str)
	{
	}

	// Token: 0x0600054A RID: 1354 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600054A")]
	[Address(RVA = "0x26FB70", Offset = "0x26EB70", VA = "0x1026FB70")]
	private void listen()
	{
	}

	// Token: 0x0600054B RID: 1355 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600054B")]
	[Address(RVA = "0x26F820", Offset = "0x26E820", VA = "0x1026F820")]
	private void Received(object o)
	{
	}

	// Token: 0x0600054C RID: 1356 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600054C")]
	[Address(RVA = "0x26F760", Offset = "0x26E760", VA = "0x1026F760")]
	private void ParsingMessage(string msg)
	{
	}

	// Token: 0x0600054D RID: 1357 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600054D")]
	[Address(RVA = "0x26F6C0", Offset = "0x26E6C0", VA = "0x1026F6C0")]
	private void OnDestroy()
	{
	}

	// Token: 0x0600054E RID: 1358 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600054E")]
	[Address(RVA = "0x26F6C0", Offset = "0x26E6C0", VA = "0x1026F6C0")]
	public void StopListeningThread()
	{
	}

	// Token: 0x0600054F RID: 1359 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600054F")]
	[Address(RVA = "0x26FB20", Offset = "0x26EB20", VA = "0x1026FB20")]
	public SocketIPC()
	{
	}

	// Token: 0x04000559 RID: 1369
	[Token(Token = "0x4000559")]
	[FieldOffset(Offset = "0x0")]
	private static SocketIPC m_Instance;

	// Token: 0x0400055A RID: 1370
	[Token(Token = "0x400055A")]
	[FieldOffset(Offset = "0xC")]
	private System.Threading.Thread thread_listen;

	// Token: 0x0400055B RID: 1371
	[Token(Token = "0x400055B")]
	[FieldOffset(Offset = "0x10")]
	private System.Threading.Thread thread_receive;

	// Token: 0x0400055C RID: 1372
	[Token(Token = "0x400055C")]
	[FieldOffset(Offset = "0x14")]
	private Socket socket_server;

	// Token: 0x0400055D RID: 1373
	[Token(Token = "0x400055D")]
	[FieldOffset(Offset = "0x18")]
	private Socket client;

	// Token: 0x0400055E RID: 1374
	[Token(Token = "0x400055E")]
	[FieldOffset(Offset = "0x1C")]
	private bool isRunning;
}
