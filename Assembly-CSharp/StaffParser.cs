using System;
using System.Collections.Generic;
using DTXLite;
using Il2CppDummyDll;

// Token: 0x02000033 RID: 51
[Token(Token = "0x2000033")]
public class StaffParser
{
	// Token: 0x060000E1 RID: 225 RVA: 0x00002430 File Offset: 0x00000630
	[Token(Token = "0x60000E1")]
	[Address(RVA = "0x1D0880", Offset = "0x1CF880", VA = "0x101D0880")]
	private static EDuration TickToDurationLink(int tick, EDuration baseDuration)
	{
		return EDuration.Unknown;
	}

	// Token: 0x060000E2 RID: 226 RVA: 0x00002448 File Offset: 0x00000648
	[Token(Token = "0x60000E2")]
	[Address(RVA = "0x1D0900", Offset = "0x1CF900", VA = "0x101D0900")]
	private static EDuration TickToDuration(int tick, EDuration baseDuration)
	{
		return EDuration.Unknown;
	}

	// Token: 0x060000E3 RID: 227 RVA: 0x00002460 File Offset: 0x00000660
	[Token(Token = "0x60000E3")]
	[Address(RVA = "0x1CF6D0", Offset = "0x1CE6D0", VA = "0x101CF6D0")]
	private static int GetBaseLen(int chipSize, EDuration baseDuration)
	{
		return 0;
	}

	// Token: 0x060000E4 RID: 228 RVA: 0x00002478 File Offset: 0x00000678
	[Token(Token = "0x60000E4")]
	[Address(RVA = "0x1CF720", Offset = "0x1CE720", VA = "0x101CF720")]
	private static int GetChipLenFromLeftSpace(int right_space)
	{
		return 0;
	}

	// Token: 0x060000E5 RID: 229 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60000E5")]
	[Address(RVA = "0x1CF110", Offset = "0x1CE110", VA = "0x101CF110")]
	private static void FillRest(ref System.Collections.Generic.List<CChip> listChip, int startPos, int endPos, EDuration baseDuration, double barLen, int barNumber, EChannel channel)
	{
	}

	// Token: 0x060000E6 RID: 230 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60000E6")]
	[Address(RVA = "0x1CF050", Offset = "0x1CE050", VA = "0x101CF050")]
	private static void FillLinkRest(ref System.Collections.Generic.List<CChip> listChip, int startPos, int endPos, EDuration baseDuration, double barLen, int barNumber, EChannel channel, int linkFlag)
	{
	}

	// Token: 0x060000E7 RID: 231 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60000E7")]
	[Address(RVA = "0x1CEAD0", Offset = "0x1CDAD0", VA = "0x101CEAD0")]
	private static void FillChip(ref System.Collections.Generic.List<CChip> listChip, System.Collections.Generic.List<CChip> chipList, int endPos, EDuration baseDuration, double barLen, int barNumber, EChannel channel)
	{
	}

	// Token: 0x060000E8 RID: 232 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60000E8")]
	[Address(RVA = "0x1CF300", Offset = "0x1CE300", VA = "0x101CF300")]
	private static void FillSpaceAtEndOfBeat(ref System.Collections.Generic.List<CChip> listChip, System.Collections.Generic.List<CChip> chipList, int endPos, EDuration baseDuration, double barLen, int barNumber, EChannel channel)
	{
	}

	// Token: 0x060000E9 RID: 233 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60000E9")]
	[Address(RVA = "0x1CEEA0", Offset = "0x1CDEA0", VA = "0x101CEEA0")]
	private void FillLinkChip(System.Collections.Generic.List<CChip> chipList, EDuration baseDuration, double barLen, int linkTick)
	{
	}

	// Token: 0x060000EA RID: 234 RVA: 0x00002490 File Offset: 0x00000690
	[Token(Token = "0x60000EA")]
	[Address(RVA = "0x1CF7D0", Offset = "0x1CE7D0", VA = "0x101CF7D0")]
	private static bool IsLinkChip(System.Collections.Generic.List<CChip> temp)
	{
		return default(bool);
	}

	// Token: 0x060000EB RID: 235 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60000EB")]
	[Address(RVA = "0x1CF860", Offset = "0x1CE860", VA = "0x101CF860")]
	public static void Parser(ref System.Collections.Generic.List<CChip> listChip, ref System.Collections.Generic.Dictionary<int, System.Collections.Generic.List<CChip>> listChipOfPosition)
	{
	}

	// Token: 0x060000EC RID: 236 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60000EC")]
	[Address(RVA = "0x1BFE80", Offset = "0x1BEE80", VA = "0x101BFE80")]
	public StaffParser()
	{
	}

	// Token: 0x04000124 RID: 292
	[Token(Token = "0x4000124")]
	public const int BASE_TICK = 13440;

	// Token: 0x04000125 RID: 293
	[Token(Token = "0x4000125")]
	public const int GRACE_NOTE_TICK = 210;

	// Token: 0x04000126 RID: 294
	[Token(Token = "0x4000126")]
	public const int THIRTY_SECOND_TICK = 420;

	// Token: 0x04000127 RID: 295
	[Token(Token = "0x4000127")]
	public const int SIXTEENTH_TICK = 840;

	// Token: 0x04000128 RID: 296
	[Token(Token = "0x4000128")]
	public const int EIGHTH_TICK = 1680;

	// Token: 0x04000129 RID: 297
	[Token(Token = "0x4000129")]
	public const int QUARTER_TICK = 3360;

	// Token: 0x0400012A RID: 298
	[Token(Token = "0x400012A")]
	public const int HALF_TICK = 6720;

	// Token: 0x0400012B RID: 299
	[Token(Token = "0x400012B")]
	public const int WHOLE_TICK = 13440;

	// Token: 0x0400012C RID: 300
	[Token(Token = "0x400012C")]
	[FieldOffset(Offset = "0x0")]
	private static int linkTickS;

	// Token: 0x0400012D RID: 301
	[Token(Token = "0x400012D")]
	[FieldOffset(Offset = "0x4")]
	private static int linkTickB;
}
