using System;
using Il2CppDummyDll;

// Token: 0x020000AC RID: 172
[Token(Token = "0x20000AC")]
public class BleMidiParser
{
	// Token: 0x06000438 RID: 1080 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000438")]
	[Address(RVA = "0x247CC0", Offset = "0x246CC0", VA = "0x10247CC0")]
	public BleMidiParser(string sender)
	{
	}

	// Token: 0x06000439 RID: 1081 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000439")]
	[Address(RVA = "0x222700", Offset = "0x221700", VA = "0x10222700")]
	public void setMidiInputEventListener(OnMidiInputEventListener midiInputEventListener)
	{
	}

	// Token: 0x0600043A RID: 1082 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600043A")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160")]
	public void stop()
	{
	}

	// Token: 0x0600043B RID: 1083 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600043B")]
	[Address(RVA = "0x247D60", Offset = "0x246D60", VA = "0x10247D60")]
	private void addEventToQueue(MidiEventWithTiming evt)
	{
	}

	// Token: 0x0600043C RID: 1084 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600043C")]
	[Address(RVA = "0x247D90", Offset = "0x246D90", VA = "0x10247D90")]
	private void parseMidiEvent(int header, byte Event)
	{
	}

	// Token: 0x0600043D RID: 1085 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600043D")]
	[Address(RVA = "0x247770", Offset = "0x246770", VA = "0x10247770")]
	public void Parse(byte[] data)
	{
	}

	// Token: 0x040004D2 RID: 1234
	[Token(Token = "0x40004D2")]
	[FieldOffset(Offset = "0x8")]
	private int midiEventKind;

	// Token: 0x040004D3 RID: 1235
	[Token(Token = "0x40004D3")]
	[FieldOffset(Offset = "0xC")]
	private int midiEventNote;

	// Token: 0x040004D4 RID: 1236
	[Token(Token = "0x40004D4")]
	[FieldOffset(Offset = "0x10")]
	private int midiEventVelocity;

	// Token: 0x040004D5 RID: 1237
	[Token(Token = "0x40004D5")]
	[FieldOffset(Offset = "0x0")]
	private static int RPN_STATUS_NONE;

	// Token: 0x040004D6 RID: 1238
	[Token(Token = "0x40004D6")]
	[FieldOffset(Offset = "0x4")]
	private static int RPN_STATUS_RPN;

	// Token: 0x040004D7 RID: 1239
	[Token(Token = "0x40004D7")]
	[FieldOffset(Offset = "0x8")]
	private static int RPN_STATUS_NRPN;

	// Token: 0x040004D8 RID: 1240
	[Token(Token = "0x40004D8")]
	[FieldOffset(Offset = "0x14")]
	private int rpnNrpnFunction;

	// Token: 0x040004D9 RID: 1241
	[Token(Token = "0x40004D9")]
	[FieldOffset(Offset = "0x18")]
	private int rpnNrpnValueMsb;

	// Token: 0x040004DA RID: 1242
	[Token(Token = "0x40004DA")]
	[FieldOffset(Offset = "0x1C")]
	private int rpnNrpnValueLsb;

	// Token: 0x040004DB RID: 1243
	[Token(Token = "0x40004DB")]
	[FieldOffset(Offset = "0x20")]
	private int rpnStatus;

	// Token: 0x040004DC RID: 1244
	[Token(Token = "0x40004DC")]
	[FieldOffset(Offset = "0x24")]
	private int rpnFunctionMsb;

	// Token: 0x040004DD RID: 1245
	[Token(Token = "0x40004DD")]
	[FieldOffset(Offset = "0x28")]
	private int rpnFunctionLsb;

	// Token: 0x040004DE RID: 1246
	[Token(Token = "0x40004DE")]
	[FieldOffset(Offset = "0x2C")]
	private int nrpnFunctionMsb;

	// Token: 0x040004DF RID: 1247
	[Token(Token = "0x40004DF")]
	[FieldOffset(Offset = "0x30")]
	private int nrpnFunctionLsb;

	// Token: 0x040004E0 RID: 1248
	[Token(Token = "0x40004E0")]
	[FieldOffset(Offset = "0xC")]
	private static int MIDI_STATE_TIMESTAMP;

	// Token: 0x040004E1 RID: 1249
	[Token(Token = "0x40004E1")]
	[FieldOffset(Offset = "0x10")]
	private static int MIDI_STATE_WAIT;

	// Token: 0x040004E2 RID: 1250
	[Token(Token = "0x40004E2")]
	[FieldOffset(Offset = "0x14")]
	private static int MIDI_STATE_SIGNAL_2BYTES_2;

	// Token: 0x040004E3 RID: 1251
	[Token(Token = "0x40004E3")]
	[FieldOffset(Offset = "0x18")]
	private static int MIDI_STATE_SIGNAL_3BYTES_2;

	// Token: 0x040004E4 RID: 1252
	[Token(Token = "0x40004E4")]
	[FieldOffset(Offset = "0x1C")]
	private static int MIDI_STATE_SIGNAL_3BYTES_3;

	// Token: 0x040004E5 RID: 1253
	[Token(Token = "0x40004E5")]
	[FieldOffset(Offset = "0x20")]
	private static int MIDI_STATE_SIGNAL_SYSEX;

	// Token: 0x040004E6 RID: 1254
	[Token(Token = "0x40004E6")]
	[FieldOffset(Offset = "0x34")]
	private int midiState;

	// Token: 0x040004E7 RID: 1255
	[Token(Token = "0x40004E7")]
	[FieldOffset(Offset = "0x38")]
	private int timestamp;

	// Token: 0x040004E8 RID: 1256
	[Token(Token = "0x40004E8")]
	[FieldOffset(Offset = "0x3C")]
	private OnMidiInputEventListener midiInputEventListener;

	// Token: 0x040004E9 RID: 1257
	[Token(Token = "0x40004E9")]
	[FieldOffset(Offset = "0x40")]
	private string sender;
}
