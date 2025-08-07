using System;
using Il2CppDummyDll;

// Token: 0x020000BE RID: 190
[Token(Token = "0x20000BE")]
public class OnMidiInputEventListener
{
	// Token: 0x0600049E RID: 1182 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600049E")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "4")]
	public virtual void onMidiSystemExclusive(string sender, byte[] systemExclusive)
	{
	}

	// Token: 0x0600049F RID: 1183 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600049F")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "5")]
	public virtual void onMidiNoteOff(string sender, int channel, int note, int velocity)
	{
	}

	// Token: 0x060004A0 RID: 1184 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004A0")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "6")]
	public virtual void onMidiNoteOn(string sender, int channel, int note, int velocity)
	{
	}

	// Token: 0x060004A1 RID: 1185 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004A1")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "7")]
	public virtual void onMidiPolyphonicAftertouch(string sender, int channel, int note, int pressure)
	{
	}

	// Token: 0x060004A2 RID: 1186 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004A2")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "8")]
	public virtual void onMidiControlChange(string sender, int channel, int function, int value)
	{
	}

	// Token: 0x060004A3 RID: 1187 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004A3")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "9")]
	public virtual void onMidiProgramChange(string sender, int channel, int program)
	{
	}

	// Token: 0x060004A4 RID: 1188 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004A4")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "10")]
	public virtual void onMidiChannelAftertouch(string sender, int channel, int pressure)
	{
	}

	// Token: 0x060004A5 RID: 1189 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004A5")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "11")]
	public virtual void onMidiPitchWheel(string sender, int channel, int amount)
	{
	}

	// Token: 0x060004A6 RID: 1190 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004A6")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "12")]
	public virtual void onMidiTimeCodeQuarterFrame(string sender, int timing)
	{
	}

	// Token: 0x060004A7 RID: 1191 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004A7")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "13")]
	public virtual void onMidiSongSelect(string sender, int song)
	{
	}

	// Token: 0x060004A8 RID: 1192 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004A8")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "14")]
	public virtual void onMidiSongPositionPointer(string sender, int position)
	{
	}

	// Token: 0x060004A9 RID: 1193 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004A9")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "15")]
	public virtual void onMidiTuneRequest(string sender)
	{
	}

	// Token: 0x060004AA RID: 1194 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004AA")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "16")]
	public virtual void onMidiTimingClock(string sender)
	{
	}

	// Token: 0x060004AB RID: 1195 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004AB")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "17")]
	public virtual void onMidiStart(string sender)
	{
	}

	// Token: 0x060004AC RID: 1196 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004AC")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "18")]
	public virtual void onMidiContinue(string sender)
	{
	}

	// Token: 0x060004AD RID: 1197 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004AD")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "19")]
	public virtual void onMidiStop(string sender)
	{
	}

	// Token: 0x060004AE RID: 1198 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004AE")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "20")]
	public virtual void onMidiActiveSensing(string sender)
	{
	}

	// Token: 0x060004AF RID: 1199 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004AF")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "21")]
	public virtual void onMidiReset(string sender)
	{
	}

	// Token: 0x060004B0 RID: 1200 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004B0")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "22")]
	public virtual void onRPNMessage(string sender, int channel, int function, int value)
	{
	}

	// Token: 0x060004B1 RID: 1201 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004B1")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "23")]
	public virtual void onNRPNMessage(string sender, int channel, int function, int value)
	{
	}

	// Token: 0x060004B2 RID: 1202 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004B2")]
	[Address(RVA = "0x1BFE80", Offset = "0x1BEE80", VA = "0x101BFE80")]
	public OnMidiInputEventListener()
	{
	}
}
