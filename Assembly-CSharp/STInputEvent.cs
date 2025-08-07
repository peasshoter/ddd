using System;
using Il2CppDummyDll;
using MidiParser;

// Token: 0x02000008 RID: 8
[Token(Token = "0x2000008")]
public struct STInputEvent
{
	// Token: 0x1700000C RID: 12
	// (get) Token: 0x06000028 RID: 40 RVA: 0x000020D0 File Offset: 0x000002D0
	[Token(Token = "0x1700000C")]
	public MidiEventType MidiEventType
	{
		[Token(Token = "0x6000028")]
		[Address(RVA = "0x1CD740", Offset = "0x1CC740", VA = "0x101CD740")]
		get
		{
			return (MidiEventType)0;
		}
	}

	// Token: 0x1700000D RID: 13
	// (get) Token: 0x06000029 RID: 41 RVA: 0x000020E8 File Offset: 0x000002E8
	[Token(Token = "0x1700000D")]
	public int KeyCode
	{
		[Token(Token = "0x6000029")]
		[Address(RVA = "0x1C7EB0", Offset = "0x1C6EB0", VA = "0x101C7EB0")]
		get
		{
			return 0;
		}
	}

	// Token: 0x04000027 RID: 39
	[Token(Token = "0x4000027")]
	[FieldOffset(Offset = "0x0")]
	public int DeviceID;

	// Token: 0x04000028 RID: 40
	[Token(Token = "0x4000028")]
	[FieldOffset(Offset = "0x4")]
	public EInputDevice DeviceType;

	// Token: 0x04000029 RID: 41
	[Token(Token = "0x4000029")]
	[FieldOffset(Offset = "0x8")]
	public EPad Pad;

	// Token: 0x0400002A RID: 42
	[Token(Token = "0x400002A")]
	[FieldOffset(Offset = "0xC")]
	public byte Type;

	// Token: 0x0400002B RID: 43
	[Token(Token = "0x400002B")]
	[FieldOffset(Offset = "0x10")]
	public int Note;

	// Token: 0x0400002C RID: 44
	[Token(Token = "0x400002C")]
	[FieldOffset(Offset = "0x14")]
	public int Velocity;

	// Token: 0x0400002D RID: 45
	[Token(Token = "0x400002D")]
	[FieldOffset(Offset = "0x18")]
	public float TimeStamp_ms;

	// Token: 0x0400002E RID: 46
	[Token(Token = "0x400002E")]
	[FieldOffset(Offset = "0x1C")]
	public bool Alt;

	// Token: 0x0400002F RID: 47
	[Token(Token = "0x400002F")]
	[FieldOffset(Offset = "0x1D")]
	public bool Control;

	// Token: 0x04000030 RID: 48
	[Token(Token = "0x4000030")]
	[FieldOffset(Offset = "0x1E")]
	public bool Shift;
}
