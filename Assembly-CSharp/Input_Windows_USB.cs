using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using NAudio.Midi;
using UnityEngine;

// Token: 0x020000BB RID: 187
[Token(Token = "0x20000BB")]
public class Input_Windows_USB : MonoBehaviour
{
	// Token: 0x0600048D RID: 1165 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600048D")]
	[Address(RVA = "0x25F3C0", Offset = "0x25E3C0", VA = "0x1025F3C0")]
	public void Awake()
	{
	}

	// Token: 0x0600048E RID: 1166 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600048E")]
	[Address(RVA = "0x25FCD0", Offset = "0x25ECD0", VA = "0x1025FCD0")]
	private void FixedUpdate()
	{
	}

	// Token: 0x0600048F RID: 1167 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x600048F")]
	[Address(RVA = "0x25FB40", Offset = "0x25EB40", VA = "0x1025FB40")]
	private static InputDevice FindDevice(System.IntPtr hMidiIn)
	{
		return null;
	}

	// Token: 0x06000490 RID: 1168 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000490")]
	[Address(RVA = "0x25FDB0", Offset = "0x25EDB0", VA = "0x1025FDB0")]
	[MonoPInvokeCallback]
	internal static void MidiInCallback(System.IntPtr hMidiIn, MidiInterop.MidiInMessage message, System.IntPtr userData, System.IntPtr dwParam1, System.IntPtr dwParam2)
	{
	}

	// Token: 0x06000491 RID: 1169 RVA: 0x00002B08 File Offset: 0x00000D08
	[Token(Token = "0x6000491")]
	[Address(RVA = "0x2601D0", Offset = "0x25F1D0", VA = "0x102601D0")]
	private System.ValueTuple<System.IntPtr, InputDeviceState> OpenMidiDevice(int midiIdx)
	{
		return default(System.ValueTuple<System.IntPtr, InputDeviceState>);
	}

	// Token: 0x06000492 RID: 1170 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000492")]
	[Address(RVA = "0x25F470", Offset = "0x25E470", VA = "0x1025F470")]
	private void CheckDeviceList()
	{
	}

	// Token: 0x06000493 RID: 1171 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000493")]
	[Address(RVA = "0x25F9C0", Offset = "0x25E9C0", VA = "0x1025F9C0")]
	public static void Dispose()
	{
	}

	// Token: 0x06000494 RID: 1172 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000494")]
	[Address(RVA = "0x1C0B60", Offset = "0x1BFB60", VA = "0x101C0B60")]
	public Input_Windows_USB()
	{
	}

	// Token: 0x0400050C RID: 1292
	[Token(Token = "0x400050C")]
	[FieldOffset(Offset = "0x0")]
	public static InputManager m_InputMgr;

	// Token: 0x0400050D RID: 1293
	[Token(Token = "0x400050D")]
	[FieldOffset(Offset = "0xC")]
	private MidiInterop.MidiInCallback callback;

	// Token: 0x0400050E RID: 1294
	[Token(Token = "0x400050E")]
	[FieldOffset(Offset = "0x4")]
	private static bool m_QuitFlag;

	// Token: 0x0400050F RID: 1295
	[Token(Token = "0x400050F")]
	[FieldOffset(Offset = "0x5")]
	private static bool m_WaitUserOperation;

	// Token: 0x04000510 RID: 1296
	[Token(Token = "0x4000510")]
	[FieldOffset(Offset = "0x8")]
	private static float midiCheckTimer;

	// Token: 0x04000511 RID: 1297
	[Token(Token = "0x4000511")]
	[FieldOffset(Offset = "0xC")]
	private static System.Collections.Generic.List<InputDevice> deviceList;
}
