using System;
using Il2CppDummyDll;
using UnityEngine;

// Token: 0x020000B1 RID: 177
[Token(Token = "0x20000B1")]
public class Input_Bluetooth : MonoBehaviour
{
	// Token: 0x06000468 RID: 1128 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000468")]
	[Address(RVA = "0x25D9A0", Offset = "0x25C9A0", VA = "0x1025D9A0")]
	private void Awake()
	{
	}

	// Token: 0x06000469 RID: 1129 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000469")]
	[Address(RVA = "0x25DDE0", Offset = "0x25CDE0", VA = "0x1025DDE0")]
	public void OnBleDiscoverDevice(string jsonStr)
	{
	}

	// Token: 0x0600046A RID: 1130 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600046A")]
	[Address(RVA = "0x25DA70", Offset = "0x25CA70", VA = "0x1025DA70")]
	public void OnBleDeviceConnected(string jsonStr)
	{
	}

	// Token: 0x0600046B RID: 1131 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600046B")]
	[Address(RVA = "0x25DB10", Offset = "0x25CB10", VA = "0x1025DB10")]
	public void OnBleDeviceDisconnect(string jsonStr)
	{
	}

	// Token: 0x0600046C RID: 1132 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600046C")]
	[Address(RVA = "0x25DBB0", Offset = "0x25CBB0", VA = "0x1025DBB0")]
	public void OnBleDeviceFailToConnect(string jsonStr)
	{
	}

	// Token: 0x0600046D RID: 1133 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600046D")]
	[Address(RVA = "0x25DC90", Offset = "0x25CC90", VA = "0x1025DC90")]
	public void OnBleDeviceSignalParse(string jsonStr)
	{
	}

	// Token: 0x0600046E RID: 1134 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600046E")]
	[Address(RVA = "0x25DF00", Offset = "0x25CF00", VA = "0x1025DF00")]
	public void OnStopScanning(string str)
	{
	}

	// Token: 0x0600046F RID: 1135 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600046F")]
	[Address(RVA = "0x25DF50", Offset = "0x25CF50", VA = "0x1025DF50")]
	public static void SearchBLE()
	{
	}

	// Token: 0x06000470 RID: 1136 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000470")]
	[Address(RVA = "0x25E000", Offset = "0x25D000", VA = "0x1025E000")]
	public static void StopSearchBLE()
	{
	}

	// Token: 0x06000471 RID: 1137 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000471")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160")]
	public static void ConnectBLE(string address)
	{
	}

	// Token: 0x06000472 RID: 1138 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000472")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160")]
	public static void DisconnectBLE(string address)
	{
	}

	// Token: 0x06000473 RID: 1139 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000473")]
	[Address(RVA = "0x1C0B60", Offset = "0x1BFB60", VA = "0x101C0B60")]
	public Input_Bluetooth()
	{
	}

	// Token: 0x040004F4 RID: 1268
	[Token(Token = "0x40004F4")]
	[FieldOffset(Offset = "0x0")]
	public static Input_Bluetooth m_Instance;

	// Token: 0x040004F5 RID: 1269
	[Token(Token = "0x40004F5")]
	[FieldOffset(Offset = "0x4")]
	public static InputManager m_InputMgr;

	// Token: 0x040004F6 RID: 1270
	[Token(Token = "0x40004F6")]
	[FieldOffset(Offset = "0x8")]
	public static BleMidiParser m_MidiParser;

	// Token: 0x040004F7 RID: 1271
	[Token(Token = "0x40004F7")]
	[FieldOffset(Offset = "0xC")]
	public static bool m_IsScanning;

	// Token: 0x020000B2 RID: 178
	[Token(Token = "0x20000B2")]
	public class MyOnMidiInputEventListener : OnMidiInputEventListener
	{
		// Token: 0x06000474 RID: 1140 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000474")]
		[Address(RVA = "0x261560", Offset = "0x260560", VA = "0x10261560", Slot = "6")]
		public override void onMidiNoteOn(string sender, int channel, int note, int velocity)
		{
		}

		// Token: 0x06000475 RID: 1141 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000475")]
		[Address(RVA = "0x2614A0", Offset = "0x2604A0", VA = "0x102614A0", Slot = "5")]
		public override void onMidiNoteOff(string sender, int channel, int note, int velocity)
		{
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000476")]
		[Address(RVA = "0x1BFE80", Offset = "0x1BEE80", VA = "0x101BFE80")]
		public MyOnMidiInputEventListener()
		{
		}
	}
}
