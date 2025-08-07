using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

// Token: 0x020000EC RID: 236
[Token(Token = "0x20000EC")]
public class ScreenLog : MonoBehaviour
{
	// Token: 0x06000603 RID: 1539 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000603")]
	[Address(RVA = "0x27F710", Offset = "0x27E710", VA = "0x1027F710")]
	private void Awake()
	{
	}

	// Token: 0x06000604 RID: 1540 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000604")]
	[Address(RVA = "0x27FCA0", Offset = "0x27ECA0", VA = "0x1027FCA0")]
	private void HandleLog(string logString, string stackTrace, LogType type)
	{
	}

	// Token: 0x06000605 RID: 1541 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000605")]
	[Address(RVA = "0x27FF70", Offset = "0x27EF70", VA = "0x1027FF70")]
	public void Log(string msg)
	{
	}

	// Token: 0x06000606 RID: 1542 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000606")]
	[Address(RVA = "0x27FF90", Offset = "0x27EF90", VA = "0x1027FF90")]
	public void Log(string logString, LogType type)
	{
	}

	// Token: 0x06000607 RID: 1543 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000607")]
	[Address(RVA = "0x280160", Offset = "0x27F160", VA = "0x10280160")]
	private void OnGUI()
	{
	}

	// Token: 0x06000608 RID: 1544 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000608")]
	[Address(RVA = "0x27F8B0", Offset = "0x27E8B0", VA = "0x1027F8B0")]
	public void BeginUIResizing()
	{
	}

	// Token: 0x06000609 RID: 1545 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000609")]
	[Address(RVA = "0x27FB70", Offset = "0x27EB70", VA = "0x1027FB70")]
	public void EndUIResizing()
	{
	}

	// Token: 0x0600060A RID: 1546 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600060A")]
	[Address(RVA = "0x2805C0", Offset = "0x27F5C0", VA = "0x102805C0")]
	public static void ShowLog()
	{
	}

	// Token: 0x0600060B RID: 1547 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600060B")]
	[Address(RVA = "0x27FF30", Offset = "0x27EF30", VA = "0x1027FF30")]
	public static void HideLog()
	{
	}

	// Token: 0x0600060C RID: 1548 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600060C")]
	[Address(RVA = "0x280730", Offset = "0x27F730", VA = "0x10280730")]
	public ScreenLog()
	{
	}

	// Token: 0x040005C9 RID: 1481
	[Token(Token = "0x40005C9")]
	[FieldOffset(Offset = "0x0")]
	public static bool isShowScreenLog;

	// Token: 0x040005CA RID: 1482
	[Token(Token = "0x40005CA")]
	[FieldOffset(Offset = "0x4")]
	private static System.Collections.Generic.List<object> m_Lines;

	// Token: 0x040005CB RID: 1483
	[Token(Token = "0x40005CB")]
	[FieldOffset(Offset = "0x8")]
	private static System.Collections.Generic.Dictionary<string, int> m_ErrorDic;

	// Token: 0x040005CC RID: 1484
	[Token(Token = "0x40005CC")]
	[FieldOffset(Offset = "0xC")]
	private Texture2D tex;

	// Token: 0x040005CD RID: 1485
	[Token(Token = "0x40005CD")]
	[FieldOffset(Offset = "0x10")]
	private readonly GUIStyle view;

	// Token: 0x040005CE RID: 1486
	[Token(Token = "0x40005CE")]
	[FieldOffset(Offset = "0x14")]
	private readonly GUIStyle black;

	// Token: 0x040005CF RID: 1487
	[Token(Token = "0x40005CF")]
	[FieldOffset(Offset = "0x18")]
	private readonly GUIStyle red;

	// Token: 0x040005D0 RID: 1488
	[Token(Token = "0x40005D0")]
	[FieldOffset(Offset = "0x1C")]
	private readonly GUIStyle yellow;

	// Token: 0x040005D1 RID: 1489
	[Token(Token = "0x40005D1")]
	private const int maxCount = 100;

	// Token: 0x040005D2 RID: 1490
	[Token(Token = "0x40005D2")]
	private const int perMaxNum = 500;

	// Token: 0x040005D3 RID: 1491
	[Token(Token = "0x40005D3")]
	[FieldOffset(Offset = "0x20")]
	public Vector2 scrollPosition;

	// Token: 0x040005D4 RID: 1492
	[Token(Token = "0x40005D4")]
	[FieldOffset(Offset = "0xC")]
	private static Vector2 NativeResolution;

	// Token: 0x040005D5 RID: 1493
	[Token(Token = "0x40005D5")]
	[FieldOffset(Offset = "0x14")]
	private static float fy;

	// Token: 0x040005D6 RID: 1494
	[Token(Token = "0x40005D6")]
	[FieldOffset(Offset = "0x18")]
	private static System.Collections.Generic.List<Matrix4x4> stack;
}
