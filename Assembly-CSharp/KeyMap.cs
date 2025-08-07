using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

// Token: 0x020000BD RID: 189
[Token(Token = "0x20000BD")]
public class KeyMap
{
	// Token: 0x0600049A RID: 1178 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600049A")]
	[Address(RVA = "0x2606C0", Offset = "0x25F6C0", VA = "0x102606C0")]
	public static void Init()
	{
	}

	// Token: 0x0600049B RID: 1179 RVA: 0x00002B20 File Offset: 0x00000D20
	[Token(Token = "0x600049B")]
	[Address(RVA = "0x2608E0", Offset = "0x25F8E0", VA = "0x102608E0")]
	public static int KeyCode2MidiValue(int keyCode)
	{
		return 0;
	}

	// Token: 0x0600049C RID: 1180 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600049C")]
	[Address(RVA = "0x1BFE80", Offset = "0x1BEE80", VA = "0x101BFE80")]
	public KeyMap()
	{
	}

	// Token: 0x04000515 RID: 1301
	[Token(Token = "0x4000515")]
	[FieldOffset(Offset = "0x0")]
	private static System.Collections.Generic.List<KeyCode> m_KeyCodeToPianoKey;
}
