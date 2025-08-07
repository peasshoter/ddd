using System;
using System.Collections;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000004 RID: 4
[Token(Token = "0x2000004")]
public class AppManager : MonoBehaviour
{
	// Token: 0x17000006 RID: 6
	// (get) Token: 0x0600000F RID: 15 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x17000006")]
	public static AppManager Instance
	{
		[Token(Token = "0x600000F")]
		[Address(RVA = "0x1C0B70", Offset = "0x1BFB70", VA = "0x101C0B70")]
		get
		{
			return null;
		}
	}

	// Token: 0x17000007 RID: 7
	// (get) Token: 0x06000010 RID: 16 RVA: 0x00002070 File Offset: 0x00000270
	[Token(Token = "0x17000007")]
	public static bool isAspectChanged
	{
		[Token(Token = "0x6000010")]
		[Address(RVA = "0x1C0BA0", Offset = "0x1BFBA0", VA = "0x101C0BA0")]
		get
		{
			return default(bool);
		}
	}

	// Token: 0x06000011 RID: 17 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000011")]
	[Address(RVA = "0x1C09F0", Offset = "0x1BF9F0", VA = "0x101C09F0")]
	private void Update()
	{
	}

	// Token: 0x06000012 RID: 18 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000012")]
	[Address(RVA = "0x1C07D0", Offset = "0x1BF7D0", VA = "0x101C07D0")]
	private void FixedUpdate()
	{
	}

	// Token: 0x06000013 RID: 19 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000013")]
	[Address(RVA = "0x1C04F0", Offset = "0x1BF4F0", VA = "0x101C04F0")]
	private void Awake()
	{
	}

	// Token: 0x06000014 RID: 20 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x6000014")]
	[Address(RVA = "0x1C0990", Offset = "0x1BF990", VA = "0x101C0990")]
	private System.Collections.IEnumerator Start()
	{
		return null;
	}

	// Token: 0x06000015 RID: 21 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000015")]
	[Address(RVA = "0x1C0980", Offset = "0x1BF980", VA = "0x101C0980")]
	public static void Quit()
	{
	}

	// Token: 0x06000016 RID: 22 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000016")]
	[Address(RVA = "0x1C08C0", Offset = "0x1BF8C0", VA = "0x101C08C0")]
	[RuntimeInitializeOnLoadMethod]
	private static void Initialize()
	{
	}

	// Token: 0x06000017 RID: 23 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000017")]
	[Address(RVA = "0x1C0360", Offset = "0x1BF360", VA = "0x101C0360")]
	public void AlipayResult(string result)
	{
	}

	// Token: 0x06000018 RID: 24 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000018")]
	[Address(RVA = "0x1C0B60", Offset = "0x1BFB60", VA = "0x101C0B60")]
	public AppManager()
	{
	}

	// Token: 0x04000016 RID: 22
	[Token(Token = "0x4000016")]
	[FieldOffset(Offset = "0x0")]
	private static AppManager m_Instance;

	// Token: 0x04000017 RID: 23
	[Token(Token = "0x4000017")]
	[FieldOffset(Offset = "0xC")]
	public CanvasScaler m_CanvasScaler;

	// Token: 0x04000018 RID: 24
	[Token(Token = "0x4000018")]
	[FieldOffset(Offset = "0x4")]
	public static bool isAdvMode;

	// Token: 0x04000019 RID: 25
	[Token(Token = "0x4000019")]
	[FieldOffset(Offset = "0x10")]
	private float m_FPSTimer;

	// Token: 0x0400001A RID: 26
	[Token(Token = "0x400001A")]
	[FieldOffset(Offset = "0x14")]
	private int m_FrameCount;

	// Token: 0x0400001B RID: 27
	[Token(Token = "0x400001B")]
	[FieldOffset(Offset = "0x8")]
	public static float m_FPS;
}
