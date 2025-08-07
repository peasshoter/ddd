using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

// Token: 0x020000B0 RID: 176
[Token(Token = "0x20000B0")]
public class InputManager : MonoBehaviour
{
	// Token: 0x0600045F RID: 1119 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600045F")]
	[Address(RVA = "0x25CEE0", Offset = "0x25BEE0", VA = "0x1025CEE0")]
	private void Awake()
	{
	}

	// Token: 0x06000460 RID: 1120 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000460")]
	[Address(RVA = "0x25D710", Offset = "0x25C710", VA = "0x1025D710")]
	public void Init()
	{
	}

	// Token: 0x06000461 RID: 1121 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000461")]
	[Address(RVA = "0x25D7B0", Offset = "0x25C7B0", VA = "0x1025D7B0")]
	private void OpenBleAndUsb()
	{
	}

	// Token: 0x06000462 RID: 1122 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000462")]
	[Address(RVA = "0x25D420", Offset = "0x25C420", VA = "0x1025D420")]
	public void DeviceSignal(string msg)
	{
	}

	// Token: 0x06000463 RID: 1123 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000463")]
	[Address(RVA = "0x25D310", Offset = "0x25C310", VA = "0x1025D310")]
	public void DeviceSignal(STInputEvent evt)
	{
	}

	// Token: 0x06000464 RID: 1124 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000464")]
	[Address(RVA = "0x25CFB0", Offset = "0x25BFB0", VA = "0x1025CFB0")]
	private void BroadcastPadEvent(STInputEvent evt)
	{
	}

	// Token: 0x06000465 RID: 1125 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000465")]
	[Address(RVA = "0x25D560", Offset = "0x25C560", VA = "0x1025D560")]
	public static void Dispose()
	{
	}

	// Token: 0x06000466 RID: 1126 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000466")]
	[Address(RVA = "0x25D930", Offset = "0x25C930", VA = "0x1025D930")]
	public InputManager()
	{
	}

	// Token: 0x040004F1 RID: 1265
	[Token(Token = "0x40004F1")]
	[FieldOffset(Offset = "0x0")]
	public static InputManager mInstance;

	// Token: 0x040004F2 RID: 1266
	[Token(Token = "0x40004F2")]
	[FieldOffset(Offset = "0x4")]
	public static string m_DeviceName;

	// Token: 0x040004F3 RID: 1267
	[Token(Token = "0x40004F3")]
	[FieldOffset(Offset = "0xC")]
	private System.Collections.Generic.Dictionary<EPad, float> m_HitTimer;
}
