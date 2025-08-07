using System;
using Il2CppDummyDll;
using UnityEngine;

// Token: 0x020000B7 RID: 183
[Token(Token = "0x20000B7")]
public class Input_Mobile_USB : MonoBehaviour
{
	// Token: 0x06000488 RID: 1160 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000488")]
	[Address(RVA = "0x25F060", Offset = "0x25E060", VA = "0x1025F060")]
	public void DeviceWasConnected(string jsonStr)
	{
	}

	// Token: 0x06000489 RID: 1161 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000489")]
	[Address(RVA = "0x25F250", Offset = "0x25E250", VA = "0x1025F250")]
	public void DeviceWasDisconnected(string jsonStr)
	{
	}

	// Token: 0x0600048A RID: 1162 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600048A")]
	[Address(RVA = "0x1C0B60", Offset = "0x1BFB60", VA = "0x101C0B60")]
	public Input_Mobile_USB()
	{
	}

	// Token: 0x04000501 RID: 1281
	[Token(Token = "0x4000501")]
	[FieldOffset(Offset = "0x0")]
	public static InputManager m_InputMgr;
}
