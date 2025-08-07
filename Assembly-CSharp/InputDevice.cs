using System;
using Il2CppDummyDll;

// Token: 0x020000BA RID: 186
[Token(Token = "0x20000BA")]
public class InputDevice
{
	// Token: 0x0600048C RID: 1164 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600048C")]
	[Address(RVA = "0x25CEC0", Offset = "0x25BEC0", VA = "0x1025CEC0")]
	public InputDevice()
	{
	}

	// Token: 0x04000506 RID: 1286
	[Token(Token = "0x4000506")]
	[FieldOffset(Offset = "0x8")]
	public EInputDevice eInputDeviceType;

	// Token: 0x04000507 RID: 1287
	[Token(Token = "0x4000507")]
	[FieldOffset(Offset = "0xC")]
	public string GUID;

	// Token: 0x04000508 RID: 1288
	[Token(Token = "0x4000508")]
	[FieldOffset(Offset = "0x10")]
	public int DeviceID;

	// Token: 0x04000509 RID: 1289
	[Token(Token = "0x4000509")]
	[FieldOffset(Offset = "0x14")]
	public string ProductName;

	// Token: 0x0400050A RID: 1290
	[Token(Token = "0x400050A")]
	[FieldOffset(Offset = "0x18")]
	public System.IntPtr hMidiIn;

	// Token: 0x0400050B RID: 1291
	[Token(Token = "0x400050B")]
	[FieldOffset(Offset = "0x1C")]
	public InputDeviceState deviceState;
}
