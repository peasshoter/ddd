using System;
using System.Collections.Generic;
using Il2CppDummyDll;

// Token: 0x0200015E RID: 350
[Token(Token = "0x200015E")]
public class PlayerData
{
	// Token: 0x060008F3 RID: 2291 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60008F3")]
	[Address(RVA = "0x2A72C0", Offset = "0x2A62C0", VA = "0x102A72C0")]
	public void CalcAccurate(float time_ms)
	{
	}

	// Token: 0x060008F4 RID: 2292 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60008F4")]
	[Address(RVA = "0x2A7380", Offset = "0x2A6380", VA = "0x102A7380")]
	public void CalcStable(float time_ms)
	{
	}

	// Token: 0x060008F5 RID: 2293 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60008F5")]
	[Address(RVA = "0x2A75D0", Offset = "0x2A65D0", VA = "0x102A75D0")]
	public void CalculatePlayerScore(Judge judge)
	{
	}

	// Token: 0x060008F6 RID: 2294 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60008F6")]
	[Address(RVA = "0x2A78C0", Offset = "0x2A68C0", VA = "0x102A78C0")]
	public PlayerData()
	{
	}

	// Token: 0x040008BC RID: 2236
	[Token(Token = "0x40008BC")]
	[FieldOffset(Offset = "0x8")]
	public IntCrypto fullCredit;

	// Token: 0x040008BD RID: 2237
	[Token(Token = "0x40008BD")]
	[FieldOffset(Offset = "0xC")]
	public IntCrypto score;

	// Token: 0x040008BE RID: 2238
	[Token(Token = "0x40008BE")]
	[FieldOffset(Offset = "0x10")]
	public IntCrypto feverScore;

	// Token: 0x040008BF RID: 2239
	[Token(Token = "0x40008BF")]
	[FieldOffset(Offset = "0x14")]
	public IntCrypto combo;

	// Token: 0x040008C0 RID: 2240
	[Token(Token = "0x40008C0")]
	[FieldOffset(Offset = "0x18")]
	public IntCrypto perfectNum;

	// Token: 0x040008C1 RID: 2241
	[Token(Token = "0x40008C1")]
	[FieldOffset(Offset = "0x1C")]
	public IntCrypto goodNum;

	// Token: 0x040008C2 RID: 2242
	[Token(Token = "0x40008C2")]
	[FieldOffset(Offset = "0x20")]
	public IntCrypto missNum;

	// Token: 0x040008C3 RID: 2243
	[Token(Token = "0x40008C3")]
	[FieldOffset(Offset = "0x24")]
	public IntCrypto maxComboNum;

	// Token: 0x040008C4 RID: 2244
	[Token(Token = "0x40008C4")]
	[FieldOffset(Offset = "0x0")]
	public static IntCrypto bestPerfectNum;

	// Token: 0x040008C5 RID: 2245
	[Token(Token = "0x40008C5")]
	[FieldOffset(Offset = "0x4")]
	public static IntCrypto bestScore;

	// Token: 0x040008C6 RID: 2246
	[Token(Token = "0x40008C6")]
	[FieldOffset(Offset = "0x8")]
	public static IntCrypto bestCombo;

	// Token: 0x040008C7 RID: 2247
	[Token(Token = "0x40008C7")]
	[FieldOffset(Offset = "0xC")]
	public static IntCrypto bestHitRate;

	// Token: 0x040008C8 RID: 2248
	[Token(Token = "0x40008C8")]
	[FieldOffset(Offset = "0x10")]
	public static IntCrypto totalHitNum;

	// Token: 0x040008C9 RID: 2249
	[Token(Token = "0x40008C9")]
	[FieldOffset(Offset = "0x14")]
	public static float practiceDuration;

	// Token: 0x040008CA RID: 2250
	[Token(Token = "0x40008CA")]
	[FieldOffset(Offset = "0x28")]
	private System.Collections.Generic.List<float> m_HitOffset;

	// Token: 0x040008CB RID: 2251
	[Token(Token = "0x40008CB")]
	[FieldOffset(Offset = "0x2C")]
	private int m_HitOffsetCount;

	// Token: 0x040008CC RID: 2252
	[Token(Token = "0x40008CC")]
	[FieldOffset(Offset = "0x30")]
	private float m_HitOffsetSum;

	// Token: 0x040008CD RID: 2253
	[Token(Token = "0x40008CD")]
	[FieldOffset(Offset = "0x34")]
	private float m_HitVariance;

	// Token: 0x040008CE RID: 2254
	[Token(Token = "0x40008CE")]
	[FieldOffset(Offset = "0x38")]
	public FloatCrypto m_Accurate;

	// Token: 0x040008CF RID: 2255
	[Token(Token = "0x40008CF")]
	[FieldOffset(Offset = "0x3C")]
	public FloatCrypto m_Stable;

	// Token: 0x040008D0 RID: 2256
	[Token(Token = "0x40008D0")]
	[FieldOffset(Offset = "0x40")]
	public System.Collections.Generic.List<int> m_HitChipList;
}
