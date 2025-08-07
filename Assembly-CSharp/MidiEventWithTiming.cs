using System;
using Il2CppDummyDll;

// Token: 0x020000AD RID: 173
[Token(Token = "0x20000AD")]
public class MidiEventWithTiming
{
	// Token: 0x06000450 RID: 1104 RVA: 0x00002AC0 File Offset: 0x00000CC0
	[Token(Token = "0x6000450")]
	[Address(RVA = "0x261420", Offset = "0x260420", VA = "0x10261420")]
	private long calculateEventFireTime(int timestamp)
	{
		return 0L;
	}

	// Token: 0x06000451 RID: 1105 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000451")]
	[Address(RVA = "0x261270", Offset = "0x260270", VA = "0x10261270")]
	public MidiEventWithTiming(int arg1, int arg2, int arg3, byte[] array, int timestamp, MidiEventWithTiming.RunCallback run)
	{
	}

	// Token: 0x06000452 RID: 1106 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000452")]
	[Address(RVA = "0x2611E0", Offset = "0x2601E0", VA = "0x102611E0")]
	public MidiEventWithTiming(int timestamp, MidiEventWithTiming.RunCallback run)
	{
	}

	// Token: 0x06000453 RID: 1107 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000453")]
	[Address(RVA = "0x261310", Offset = "0x260310", VA = "0x10261310")]
	public MidiEventWithTiming(int arg1, int timestamp, MidiEventWithTiming.RunCallback run)
	{
	}

	// Token: 0x06000454 RID: 1108 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000454")]
	[Address(RVA = "0x2613A0", Offset = "0x2603A0", VA = "0x102613A0")]
	public MidiEventWithTiming(int arg1, int arg2, int timestamp, MidiEventWithTiming.RunCallback run)
	{
	}

	// Token: 0x06000455 RID: 1109 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000455")]
	[Address(RVA = "0x2612C0", Offset = "0x2602C0", VA = "0x102612C0")]
	public MidiEventWithTiming(int arg1, int arg2, int arg3, int timestamp, MidiEventWithTiming.RunCallback run)
	{
	}

	// Token: 0x06000456 RID: 1110 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000456")]
	[Address(RVA = "0x261150", Offset = "0x260150", VA = "0x10261150")]
	public MidiEventWithTiming(byte[] array, int timestamp, MidiEventWithTiming.RunCallback run)
	{
	}

	// Token: 0x06000457 RID: 1111 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000457")]
	[Address(RVA = "0x2610F0", Offset = "0x2600F0", VA = "0x102610F0")]
	public void Run()
	{
	}

	// Token: 0x040004EA RID: 1258
	[Token(Token = "0x40004EA")]
	[FieldOffset(Offset = "0x0")]
	private static int INVALID;

	// Token: 0x040004EB RID: 1259
	[Token(Token = "0x40004EB")]
	[FieldOffset(Offset = "0x8")]
	private long timing;

	// Token: 0x040004EC RID: 1260
	[Token(Token = "0x40004EC")]
	[FieldOffset(Offset = "0x10")]
	private int arg1;

	// Token: 0x040004ED RID: 1261
	[Token(Token = "0x40004ED")]
	[FieldOffset(Offset = "0x14")]
	private int arg2;

	// Token: 0x040004EE RID: 1262
	[Token(Token = "0x40004EE")]
	[FieldOffset(Offset = "0x18")]
	private int arg3;

	// Token: 0x040004EF RID: 1263
	[Token(Token = "0x40004EF")]
	[FieldOffset(Offset = "0x1C")]
	private byte[] array;

	// Token: 0x040004F0 RID: 1264
	[Token(Token = "0x40004F0")]
	[FieldOffset(Offset = "0x20")]
	private MidiEventWithTiming.RunCallback runCallback;

	// Token: 0x020000AE RID: 174
	// (Invoke) Token: 0x0600045A RID: 1114
	[Token(Token = "0x20000AE")]
	public delegate void RunCallback();
}
