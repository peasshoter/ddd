using System;
using System.Collections.Generic;
using System.Threading;
using Il2CppDummyDll;
using UnityEngine;

// Token: 0x02000018 RID: 24
[Token(Token = "0x2000018")]
public class Loom : MonoBehaviour
{
	// Token: 0x17000019 RID: 25
	// (get) Token: 0x06000087 RID: 135 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x17000019")]
	public static Loom Current
	{
		[Token(Token = "0x6000087")]
		[Address(RVA = "0x1CD5F0", Offset = "0x1CC5F0", VA = "0x101CD5F0")]
		get
		{
			return null;
		}
	}

	// Token: 0x06000088 RID: 136 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000088")]
	[Address(RVA = "0x1CC670", Offset = "0x1CB670", VA = "0x101CC670")]
	private void Awake()
	{
	}

	// Token: 0x06000089 RID: 137 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000089")]
	[Address(RVA = "0x1CC700", Offset = "0x1CB700", VA = "0x101CC700")]
	public static void Initialize()
	{
	}

	// Token: 0x0600008A RID: 138 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600008A")]
	[Address(RVA = "0x1CCC30", Offset = "0x1CBC30", VA = "0x101CCC30")]
	public static void QueueOnMainThread(System.Action action)
	{
	}

	// Token: 0x0600008B RID: 139 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600008B")]
	[Address(RVA = "0x1CC880", Offset = "0x1CB880", VA = "0x101CC880")]
	public static void QueueOnMainThread(System.Action action, float time)
	{
	}

	// Token: 0x0600008C RID: 140 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x600008C")]
	[Address(RVA = "0x1CCDF0", Offset = "0x1CBDF0", VA = "0x101CCDF0")]
	public static System.Threading.Thread RunAsync(System.Action a)
	{
		return null;
	}

	// Token: 0x0600008D RID: 141 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600008D")]
	[Address(RVA = "0x1CCC80", Offset = "0x1CBC80", VA = "0x101CCC80")]
	private static void RunAction(object action)
	{
	}

	// Token: 0x0600008E RID: 142 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600008E")]
	[Address(RVA = "0x1CC7E0", Offset = "0x1CB7E0", VA = "0x101CC7E0")]
	private void OnDisable()
	{
	}

	// Token: 0x0600008F RID: 143 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600008F")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160")]
	private void Start()
	{
	}

	// Token: 0x06000090 RID: 144 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000090")]
	[Address(RVA = "0x1CCEE0", Offset = "0x1CBEE0", VA = "0x101CCEE0")]
	private void Update()
	{
	}

	// Token: 0x06000091 RID: 145 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000091")]
	[Address(RVA = "0x1CD500", Offset = "0x1CC500", VA = "0x101CD500")]
	public Loom()
	{
	}

	// Token: 0x04000064 RID: 100
	[Token(Token = "0x4000064")]
	[FieldOffset(Offset = "0x0")]
	public static int maxThreads;

	// Token: 0x04000065 RID: 101
	[Token(Token = "0x4000065")]
	[FieldOffset(Offset = "0x4")]
	private static int numThreads;

	// Token: 0x04000066 RID: 102
	[Token(Token = "0x4000066")]
	[FieldOffset(Offset = "0x8")]
	private static Loom _current;

	// Token: 0x04000067 RID: 103
	[Token(Token = "0x4000067")]
	[FieldOffset(Offset = "0xC")]
	private int _count;

	// Token: 0x04000068 RID: 104
	[Token(Token = "0x4000068")]
	[FieldOffset(Offset = "0xC")]
	private static bool initialized;

	// Token: 0x04000069 RID: 105
	[Token(Token = "0x4000069")]
	[FieldOffset(Offset = "0x10")]
	private System.Collections.Generic.List<System.Action> _actions;

	// Token: 0x0400006A RID: 106
	[Token(Token = "0x400006A")]
	[FieldOffset(Offset = "0x14")]
	private System.Collections.Generic.List<Loom.DelayedQueueItem> _delayed;

	// Token: 0x0400006B RID: 107
	[Token(Token = "0x400006B")]
	[FieldOffset(Offset = "0x18")]
	private System.Collections.Generic.List<Loom.DelayedQueueItem> _currentDelayed;

	// Token: 0x0400006C RID: 108
	[Token(Token = "0x400006C")]
	[FieldOffset(Offset = "0x1C")]
	private System.Collections.Generic.List<System.Action> _currentActions;

	// Token: 0x02000019 RID: 25
	[Token(Token = "0x2000019")]
	public struct DelayedQueueItem
	{
		// Token: 0x0400006D RID: 109
		[Token(Token = "0x400006D")]
		[FieldOffset(Offset = "0x0")]
		public float time;

		// Token: 0x0400006E RID: 110
		[Token(Token = "0x400006E")]
		[FieldOffset(Offset = "0x4")]
		public System.Action action;
	}
}
