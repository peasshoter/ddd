using System;
using Il2CppDummyDll;

// Token: 0x0200005C RID: 92
[Token(Token = "0x200005C")]
public class GameRunConfig
{
	// Token: 0x06000219 RID: 537 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000219")]
	[Address(RVA = "0x1D8710", Offset = "0x1D7710", VA = "0x101D8710")]
	public GameRunConfig(Folder folder)
	{
	}

	// Token: 0x04000209 RID: 521
	[Token(Token = "0x4000209")]
	[FieldOffset(Offset = "0x8")]
	public Folder song;

	// Token: 0x0400020A RID: 522
	[Token(Token = "0x400020A")]
	[FieldOffset(Offset = "0xC")]
	public float speed;

	// Token: 0x0400020B RID: 523
	[Token(Token = "0x400020B")]
	[FieldOffset(Offset = "0x10")]
	public float scrollSpeed;

	// Token: 0x0400020C RID: 524
	[Token(Token = "0x400020C")]
	[FieldOffset(Offset = "0x14")]
	public float volume;

	// Token: 0x0400020D RID: 525
	[Token(Token = "0x400020D")]
	[FieldOffset(Offset = "0x18")]
	public bool isPK;

	// Token: 0x0400020E RID: 526
	[Token(Token = "0x400020E")]
	[FieldOffset(Offset = "0x19")]
	public bool isNoBG;

	// Token: 0x0400020F RID: 527
	[Token(Token = "0x400020F")]
	[FieldOffset(Offset = "0x1A")]
	public bool isMute;

	// Token: 0x04000210 RID: 528
	[Token(Token = "0x4000210")]
	[FieldOffset(Offset = "0x1B")]
	public bool isCheat;

	// Token: 0x04000211 RID: 529
	[Token(Token = "0x4000211")]
	[FieldOffset(Offset = "0x1C")]
	public bool isTouch;

	// Token: 0x04000212 RID: 530
	[Token(Token = "0x4000212")]
	[FieldOffset(Offset = "0x1D")]
	public bool isAutoPlay;

	// Token: 0x04000213 RID: 531
	[Token(Token = "0x4000213")]
	[FieldOffset(Offset = "0x1E")]
	public bool is3D;

	// Token: 0x04000214 RID: 532
	[Token(Token = "0x4000214")]
	[FieldOffset(Offset = "0x20")]
	public BoolCrypto isEnableStaff;

	// Token: 0x04000215 RID: 533
	[Token(Token = "0x4000215")]
	[FieldOffset(Offset = "0x24")]
	public bool isShowBarLine;

	// Token: 0x04000216 RID: 534
	[Token(Token = "0x4000216")]
	[FieldOffset(Offset = "0x25")]
	public bool isShowLaneLine;

	// Token: 0x04000217 RID: 535
	[Token(Token = "0x4000217")]
	[FieldOffset(Offset = "0x26")]
	public bool isShowBgMask;

	// Token: 0x04000218 RID: 536
	[Token(Token = "0x4000218")]
	[FieldOffset(Offset = "0x27")]
	public bool isPhotobomb;

	// Token: 0x04000219 RID: 537
	[Token(Token = "0x4000219")]
	[FieldOffset(Offset = "0x28")]
	public bool isStrictHH;

	// Token: 0x0400021A RID: 538
	[Token(Token = "0x400021A")]
	[FieldOffset(Offset = "0x29")]
	public bool isBlueBG;

	// Token: 0x0400021B RID: 539
	[Token(Token = "0x400021B")]
	[FieldOffset(Offset = "0x2A")]
	public bool isPointer;

	// Token: 0x0400021C RID: 540
	[Token(Token = "0x400021C")]
	[FieldOffset(Offset = "0x2B")]
	public bool isRedDot;

	// Token: 0x0400021D RID: 541
	[Token(Token = "0x400021D")]
	[FieldOffset(Offset = "0x2C")]
	public bool isMetronome;

	// Token: 0x0400021E RID: 542
	[Token(Token = "0x400021E")]
	[FieldOffset(Offset = "0x2D")]
	public bool isSkipEmptyBar;

	// Token: 0x0400021F RID: 543
	[Token(Token = "0x400021F")]
	[FieldOffset(Offset = "0x2E")]
	public bool isWaitUserInput;

	// Token: 0x04000220 RID: 544
	[Token(Token = "0x4000220")]
	[FieldOffset(Offset = "0x30")]
	public GameViewMode gameViewMode;

	// Token: 0x04000221 RID: 545
	[Token(Token = "0x4000221")]
	[FieldOffset(Offset = "0x34")]
	public int deviceNumber;

	// Token: 0x04000222 RID: 546
	[Token(Token = "0x4000222")]
	[FieldOffset(Offset = "0x38")]
	public int laneNumber;

	// Token: 0x04000223 RID: 547
	[Token(Token = "0x4000223")]
	[FieldOffset(Offset = "0x3C")]
	public int midiInOffset_ms;

	// Token: 0x04000224 RID: 548
	[Token(Token = "0x4000224")]
	[FieldOffset(Offset = "0x40")]
	public string roomID;

	// Token: 0x04000225 RID: 549
	[Token(Token = "0x4000225")]
	[FieldOffset(Offset = "0x44")]
	public string otherNickname;
}
