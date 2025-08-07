using System;
using Il2CppDummyDll;

// Token: 0x02000007 RID: 7
[Token(Token = "0x2000007")]
public class AppTime
{
	// Token: 0x1700000A RID: 10
	// (get) Token: 0x06000023 RID: 35 RVA: 0x000020B8 File Offset: 0x000002B8
	[Token(Token = "0x1700000A")]
	public static float ScaleTime_ms
	{
		[Token(Token = "0x6000023")]
		[Address(RVA = "0x1C0CB0", Offset = "0x1BFCB0", VA = "0x101C0CB0")]
		get
		{
			return 0f;
		}
	}

	// Token: 0x1700000B RID: 11
	// (set) Token: 0x06000024 RID: 36 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x1700000B")]
	public static float TimeScale
	{
		[Token(Token = "0x6000024")]
		[Address(RVA = "0x1C0D00", Offset = "0x1BFD00", VA = "0x101C0D00")]
		set
		{
		}
	}

	// Token: 0x06000025 RID: 37 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000025")]
	[Address(RVA = "0x1C0BE0", Offset = "0x1BFBE0", VA = "0x101C0BE0")]
	public static void _Update()
	{
	}

	// Token: 0x06000026 RID: 38 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000026")]
	[Address(RVA = "0x1BFE80", Offset = "0x1BEE80", VA = "0x101BFE80")]
	public AppTime()
	{
	}

	// Token: 0x04000023 RID: 35
	[Token(Token = "0x4000023")]
	[FieldOffset(Offset = "0x0")]
	private static float _TimeScale;

	// Token: 0x04000024 RID: 36
	[Token(Token = "0x4000024")]
	[FieldOffset(Offset = "0x4")]
	private static float _LastedTime_ms;

	// Token: 0x04000025 RID: 37
	[Token(Token = "0x4000025")]
	[FieldOffset(Offset = "0x8")]
	private static float _LastTimeScale_ms;

	// Token: 0x04000026 RID: 38
	[Token(Token = "0x4000026")]
	[FieldOffset(Offset = "0xC")]
	public static float UnscaleTime_ms;
}
