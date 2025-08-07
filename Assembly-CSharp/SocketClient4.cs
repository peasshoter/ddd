using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Threading;
using Il2CppDummyDll;

// Token: 0x020000CC RID: 204
[Token(Token = "0x20000CC")]
public class SocketClient4
{
	// Token: 0x06000530 RID: 1328 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000530")]
	[Address(RVA = "0x26E530", Offset = "0x26D530", VA = "0x1026E530")]
	public void RegMessageCallback(string method, System.Action<string> callback)
	{
	}

	// Token: 0x06000531 RID: 1329 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000531")]
	[Address(RVA = "0x26DDD0", Offset = "0x26CDD0", VA = "0x1026DDD0")]
	public void Call(string method, string str)
	{
	}

	// Token: 0x06000532 RID: 1330 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000532")]
	[Address(RVA = "0x26EF50", Offset = "0x26DF50", VA = "0x1026EF50")]
	public SocketClient4(string host, int port)
	{
	}

	// Token: 0x06000533 RID: 1331 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000533")]
	[Address(RVA = "0x26DEA0", Offset = "0x26CEA0", VA = "0x1026DEA0")]
	public void ConnectServer()
	{
	}

	// Token: 0x06000534 RID: 1332 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000534")]
	[Address(RVA = "0x26E120", Offset = "0x26D120", VA = "0x1026E120")]
	private void ConnectedCallback(System.IAsyncResult iar)
	{
	}

	// Token: 0x06000535 RID: 1333 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000535")]
	[Address(RVA = "0x26E370", Offset = "0x26D370", VA = "0x1026E370")]
	private void OnReceive(byte[] bytes)
	{
	}

	// Token: 0x06000536 RID: 1334 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000536")]
	[Address(RVA = "0x26DE60", Offset = "0x26CE60", VA = "0x1026DE60")]
	public void CloseSocket()
	{
	}

	// Token: 0x17000054 RID: 84
	// (get) Token: 0x06000537 RID: 1335 RVA: 0x00002B38 File Offset: 0x00000D38
	[Token(Token = "0x17000054")]
	public bool IsConnected
	{
		[Token(Token = "0x6000537")]
		[Address(RVA = "0x26F000", Offset = "0x26E000", VA = "0x1026F000")]
		get
		{
			return default(bool);
		}
	}

	// Token: 0x06000538 RID: 1336 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000538")]
	[Address(RVA = "0x26E580", Offset = "0x26D580", VA = "0x1026E580")]
	public void SendMessage(string data)
	{
	}

	// Token: 0x04000546 RID: 1350
	[Token(Token = "0x4000546")]
	[FieldOffset(Offset = "0x8")]
	private string m_Host;

	// Token: 0x04000547 RID: 1351
	[Token(Token = "0x4000547")]
	[FieldOffset(Offset = "0xC")]
	private int m_Port;

	// Token: 0x04000548 RID: 1352
	[Token(Token = "0x4000548")]
	[FieldOffset(Offset = "0x10")]
	private Socket m_Socket;

	// Token: 0x04000549 RID: 1353
	[Token(Token = "0x4000549")]
	[FieldOffset(Offset = "0x14")]
	private System.Threading.Thread m_ThreadReceive;

	// Token: 0x0400054A RID: 1354
	[Token(Token = "0x400054A")]
	[FieldOffset(Offset = "0x18")]
	private bool isReceiveThreadRun;

	// Token: 0x0400054B RID: 1355
	[Token(Token = "0x400054B")]
	[FieldOffset(Offset = "0x1C")]
	private int m_ReceiveLen;

	// Token: 0x0400054C RID: 1356
	[Token(Token = "0x400054C")]
	private const int BUFFER_SIZE = 262144;

	// Token: 0x0400054D RID: 1357
	[Token(Token = "0x400054D")]
	[FieldOffset(Offset = "0x20")]
	private byte[] m_ReceiveBuffer;

	// Token: 0x0400054E RID: 1358
	[Token(Token = "0x400054E")]
	[FieldOffset(Offset = "0x28")]
	private long m_ClearBufferTimer;

	// Token: 0x0400054F RID: 1359
	[Token(Token = "0x400054F")]
	[FieldOffset(Offset = "0x30")]
	private System.Collections.Generic.Dictionary<string, System.Action<string>> m_MessageCallBack;
}
