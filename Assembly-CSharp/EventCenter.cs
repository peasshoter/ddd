using System;
using System.Collections.Generic;
using Il2CppDummyDll;

// Token: 0x02000036 RID: 54
[Token(Token = "0x2000036")]
public class EventCenter
{
	// Token: 0x060000F1 RID: 241 RVA: 0x000024D8 File Offset: 0x000006D8
	[Token(Token = "0x60000F1")]
	[Address(RVA = "0x1C6810", Offset = "0x1C5810", VA = "0x101C6810")]
	public static bool ContainsKey(string eventKey)
	{
		return default(bool);
	}

	// Token: 0x060000F2 RID: 242 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60000F2")]
	[Address(RVA = "0x1C6880", Offset = "0x1C5880", VA = "0x101C6880")]
	private static void OnListenerAdding(string eventKey, System.Delegate callBack)
	{
	}

	// Token: 0x060000F3 RID: 243 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60000F3")]
	[Address(RVA = "0x1C6B40", Offset = "0x1C5B40", VA = "0x101C6B40")]
	private static void OnListenerRemoving(string eventKey, System.Delegate callBack)
	{
	}

	// Token: 0x060000F4 RID: 244 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60000F4")]
	[Address(RVA = "0x1C6A50", Offset = "0x1C5A50", VA = "0x101C6A50")]
	private static void OnListenerRemoved(string eventKey)
	{
	}

	// Token: 0x060000F5 RID: 245 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60000F5")]
	[Address(RVA = "0x1C6620", Offset = "0x1C5620", VA = "0x101C6620")]
	public static void AddListener(string eventKey, EventCenter.CallBack callBack)
	{
	}

	// Token: 0x060000F6 RID: 246 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60000F6")]
	public static void AddListener<T>(string eventKey, EventCenter.CallBack<T> callBack)
	{
	}

	// Token: 0x060000F7 RID: 247 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60000F7")]
	public static void AddListener<T, X>(string eventKey, EventCenter.CallBack<T, X> callBack)
	{
	}

	// Token: 0x060000F8 RID: 248 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60000F8")]
	public static void AddListener<T, X, Y>(string eventKey, EventCenter.CallBack<T, X, Y> callBack)
	{
	}

	// Token: 0x060000F9 RID: 249 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60000F9")]
	public static void AddListener<T, X, Y, Z>(string eventKey, EventCenter.CallBack<T, X, Y, Z> callBack)
	{
	}

	// Token: 0x060000FA RID: 250 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60000FA")]
	public static void AddListener<T, X, Y, Z, W>(string eventKey, EventCenter.CallBack<T, X, Y, Z, W> callBack)
	{
	}

	// Token: 0x060000FB RID: 251 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60000FB")]
	[Address(RVA = "0x1C6D20", Offset = "0x1C5D20", VA = "0x101C6D20")]
	public static void RemoveListener(string eventKey, EventCenter.CallBack callBack)
	{
	}

	// Token: 0x060000FC RID: 252 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60000FC")]
	public static void RemoveListener<T>(string eventKey, EventCenter.CallBack<T> callBack)
	{
	}

	// Token: 0x060000FD RID: 253 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60000FD")]
	public static void RemoveListener<T, X>(string eventKey, EventCenter.CallBack<T, X> callBack)
	{
	}

	// Token: 0x060000FE RID: 254 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60000FE")]
	public static void RemoveListener<T, X, Y>(string eventKey, EventCenter.CallBack<T, X, Y> callBack)
	{
	}

	// Token: 0x060000FF RID: 255 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60000FF")]
	public static void RemoveListener<T, X, Y, Z>(string eventKey, EventCenter.CallBack<T, X, Y, Z> callBack)
	{
	}

	// Token: 0x06000100 RID: 256 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000100")]
	public static void RemoveListener<T, X, Y, Z, W>(string eventKey, EventCenter.CallBack<T, X, Y, Z, W> callBack)
	{
	}

	// Token: 0x06000101 RID: 257 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000101")]
	[Address(RVA = "0x1C6F50", Offset = "0x1C5F50", VA = "0x101C6F50")]
	public static void RemoveListener(string eventKey)
	{
	}

	// Token: 0x06000102 RID: 258 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000102")]
	[Address(RVA = "0x1C6710", Offset = "0x1C5710", VA = "0x101C6710")]
	public static void Broadcast(string eventKey)
	{
	}

	// Token: 0x06000103 RID: 259 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000103")]
	public static void Broadcast<T>(string eventKey, T arg)
	{
	}

	// Token: 0x06000104 RID: 260 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000104")]
	public static void Broadcast<T, X>(string eventKey, T arg1, X arg2)
	{
	}

	// Token: 0x06000105 RID: 261 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000105")]
	public static void Broadcast<T, X, Y>(string eventKey, T arg1, X arg2, Y arg3)
	{
	}

	// Token: 0x06000106 RID: 262 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000106")]
	public static void Broadcast<T, X, Y, Z>(string eventKey, T arg1, X arg2, Y arg3, Z arg4)
	{
	}

	// Token: 0x06000107 RID: 263 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000107")]
	public static void Broadcast<T, X, Y, Z, W>(string eventKey, T arg1, X arg2, Y arg3, Z arg4, W arg5)
	{
	}

	// Token: 0x06000108 RID: 264 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000108")]
	[Address(RVA = "0x1BFE80", Offset = "0x1BEE80", VA = "0x101BFE80")]
	public EventCenter()
	{
	}

	// Token: 0x04000130 RID: 304
	[Token(Token = "0x4000130")]
	[FieldOffset(Offset = "0x0")]
	private static System.Collections.Generic.Dictionary<string, System.Delegate> m_EventTable;

	// Token: 0x02000037 RID: 55
	// (Invoke) Token: 0x0600010B RID: 267
	[Token(Token = "0x2000037")]
	public delegate void CallBack();

	// Token: 0x02000038 RID: 56
	// (Invoke) Token: 0x0600010F RID: 271
	[Token(Token = "0x2000038")]
	public delegate void CallBack<T>(T arg);

	// Token: 0x02000039 RID: 57
	// (Invoke) Token: 0x06000113 RID: 275
	[Token(Token = "0x2000039")]
	public delegate void CallBack<T, X>(T arg1, X arg2);

	// Token: 0x0200003A RID: 58
	// (Invoke) Token: 0x06000117 RID: 279
	[Token(Token = "0x200003A")]
	public delegate void CallBack<T, X, Y>(T arg1, X arg2, Y arg3);

	// Token: 0x0200003B RID: 59
	// (Invoke) Token: 0x0600011B RID: 283
	[Token(Token = "0x200003B")]
	public delegate void CallBack<T, X, Y, Z>(T arg1, X arg2, Y arg3, Z arg4);

	// Token: 0x0200003C RID: 60
	// (Invoke) Token: 0x0600011F RID: 287
	[Token(Token = "0x200003C")]
	public delegate void CallBack<T, X, Y, Z, W>(T arg1, X arg2, Y arg3, Z arg4, W arg5);
}
