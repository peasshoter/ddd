using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using MidiJack;
using UnityEngine;

// Token: 0x020000B4 RID: 180
[Token(Token = "0x20000B4")]
public class Input_Mac_USB : MonoBehaviour
{
	// Token: 0x06000479 RID: 1145 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000479")]
	[Address(RVA = "0x25E240", Offset = "0x25D240", VA = "0x1025E240")]
	private void Awake()
	{
	}

	// Token: 0x0600047A RID: 1146 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600047A")]
	[Address(RVA = "0x25E4E0", Offset = "0x25D4E0", VA = "0x1025E4E0")]
	private void FixedUpdate()
	{
	}

	// Token: 0x0600047B RID: 1147 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600047B")]
	[Address(RVA = "0x25E3B0", Offset = "0x25D3B0", VA = "0x1025E3B0")]
	public static void Dispose()
	{
	}

	// Token: 0x0600047C RID: 1148 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600047C")]
	[Address(RVA = "0x25EE20", Offset = "0x25DE20", VA = "0x1025EE20")]
	private void NoteOn(MidiChannel channel, int note, float velocity, uint source)
	{
	}

	// Token: 0x0600047D RID: 1149 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600047D")]
	[Address(RVA = "0x25ED50", Offset = "0x25DD50", VA = "0x1025ED50")]
	private void NoteOff(MidiChannel channel, int note)
	{
	}

	// Token: 0x0600047E RID: 1150
	[Token(Token = "0x600047E")]
	[Address(RVA = "0x25E350", Offset = "0x25D350", VA = "0x1025E350")]
	[System.Runtime.InteropServices.PreserveSig]
	private static extern int CountEndpoints();

	// Token: 0x0600047F RID: 1151
	[Token(Token = "0x600047F")]
	[Address(RVA = "0x25EBD0", Offset = "0x25DBD0", VA = "0x1025EBD0")]
	[System.Runtime.InteropServices.PreserveSig]
	private static extern uint GetEndpointIdAtIndex(int index);

	// Token: 0x06000480 RID: 1152
	[Token(Token = "0x6000480")]
	[Address(RVA = "0x25ECF0", Offset = "0x25DCF0", VA = "0x1025ECF0")]
	[System.Runtime.InteropServices.PreserveSig]
	private static extern System.IntPtr MidiJackGetEndpointName(uint id);

	// Token: 0x06000481 RID: 1153 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x6000481")]
	[Address(RVA = "0x25EC30", Offset = "0x25DC30", VA = "0x1025EC30")]
	private static string GetEndpointName(uint id)
	{
		return null;
	}

	// Token: 0x06000482 RID: 1154 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000482")]
	[Address(RVA = "0x1C0B60", Offset = "0x1BFB60", VA = "0x101C0B60")]
	public Input_Mac_USB()
	{
	}

	// Token: 0x040004FB RID: 1275
	[Token(Token = "0x40004FB")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	public static InputManager m_InputMgr;

	// Token: 0x040004FC RID: 1276
	[Token(Token = "0x40004FC")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x4")]
	private static bool m_QuitFlag;

	// Token: 0x040004FD RID: 1277
	[Token(Token = "0x40004FD")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
	private static float midiCheckTimer;

	// Token: 0x040004FE RID: 1278
	[Token(Token = "0x40004FE")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xC")]
	private static System.Collections.Generic.List<InputDevice> deviceList;
}
