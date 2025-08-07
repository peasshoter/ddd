using System;
using Il2CppDummyDll;
using UnityEngine;

// Token: 0x020000B3 RID: 179
[Token(Token = "0x20000B3")]
public class Input_Keyboard : MonoBehaviour
{
	// Token: 0x06000477 RID: 1143 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000477")]
	[Address(RVA = "0x25E0A0", Offset = "0x25D0A0", VA = "0x1025E0A0")]
	public void OnGUI()
	{
	}

	// Token: 0x06000478 RID: 1144 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000478")]
	[Address(RVA = "0x1C0B60", Offset = "0x1BFB60", VA = "0x101C0B60")]
	public Input_Keyboard()
	{
	}

	// Token: 0x040004F8 RID: 1272
	[Token(Token = "0x40004F8")]
	[FieldOffset(Offset = "0x0")]
	public static InputManager m_InputMgr;

	// Token: 0x040004F9 RID: 1273
	[Token(Token = "0x40004F9")]
	[FieldOffset(Offset = "0xC")]
	private float m_KeyDownTime;

	// Token: 0x040004FA RID: 1274
	[Token(Token = "0x40004FA")]
	[FieldOffset(Offset = "0x10")]
	private KeyCode lastKey;
}
