using System;
using DTXLite;
using Il2CppDummyDll;

// Token: 0x02000027 RID: 39
[Token(Token = "0x2000027")]
public static class EnumConverter
{
	// Token: 0x060000C1 RID: 193 RVA: 0x00002358 File Offset: 0x00000558
	[Token(Token = "0x60000C1")]
	[Address(RVA = "0x1C6390", Offset = "0x1C5390", VA = "0x101C6390")]
	public static EChannel EchannelFromPad(EPad t)
	{
		return (EChannel)0;
	}

	// Token: 0x060000C2 RID: 194 RVA: 0x00002370 File Offset: 0x00000570
	[Token(Token = "0x60000C2")]
	[Address(RVA = "0x1C62E0", Offset = "0x1C52E0", VA = "0x101C62E0")]
	public static EPad EPadFromChannel(EChannel e)
	{
		return EPad.Min;
	}

	// Token: 0x060000C3 RID: 195 RVA: 0x00002388 File Offset: 0x00000588
	[Token(Token = "0x60000C3")]
	[Address(RVA = "0x1C64F0", Offset = "0x1C54F0", VA = "0x101C64F0")]
	public static ELane LaneFromPad(EPad t)
	{
		return ELane.Min;
	}

	// Token: 0x060000C4 RID: 196 RVA: 0x000023A0 File Offset: 0x000005A0
	[Token(Token = "0x60000C4")]
	[Address(RVA = "0x1C65A0", Offset = "0x1C55A0", VA = "0x101C65A0")]
	public static EPad PadTo3Pad(EPad t)
	{
		return EPad.Min;
	}

	// Token: 0x060000C5 RID: 197 RVA: 0x000023B8 File Offset: 0x000005B8
	[Token(Token = "0x60000C5")]
	[Address(RVA = "0x1C6460", Offset = "0x1C5460", VA = "0x101C6460")]
	public static ELane LaneFromChannel(EChannel e)
	{
		return ELane.Min;
	}
}
