using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using LitJson;

// Token: 0x02000052 RID: 82
[Token(Token = "0x2000052")]
public class GameRules
{
	// Token: 0x060001D3 RID: 467 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001D3")]
	[Address(RVA = "0x1D83E0", Offset = "0x1D73E0", VA = "0x101D83E0")]
	public static void SetGameRules(JsonData data)
	{
	}

	// Token: 0x060001D4 RID: 468 RVA: 0x000025E0 File Offset: 0x000007E0
	[Token(Token = "0x60001D4")]
	[Address(RVA = "0x1D8270", Offset = "0x1D7270", VA = "0x101D8270")]
	public static int GetScore(Judge dec, int combo)
	{
		return 0;
	}

	// Token: 0x060001D5 RID: 469 RVA: 0x000025F8 File Offset: 0x000007F8
	[Token(Token = "0x60001D5")]
	[Address(RVA = "0x1D8110", Offset = "0x1D7110", VA = "0x101D8110")]
	public static int GetFeverScore(Judge dec, bool isFever)
	{
		return 0;
	}

	// Token: 0x060001D6 RID: 470 RVA: 0x00002610 File Offset: 0x00000810
	[Token(Token = "0x60001D6")]
	[Address(RVA = "0x1D81F0", Offset = "0x1D71F0", VA = "0x101D81F0")]
	private static float GetRate(int combo)
	{
		return 0f;
	}

	// Token: 0x060001D7 RID: 471 RVA: 0x00002628 File Offset: 0x00000828
	[Token(Token = "0x60001D7")]
	[Address(RVA = "0x1D7EA0", Offset = "0x1D6EA0", VA = "0x101D7EA0")]
	public static int CalcFullCredit(int drumTotalNum)
	{
		return 0;
	}

	// Token: 0x060001D8 RID: 472 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001D8")]
	[Address(RVA = "0x1BFE80", Offset = "0x1BEE80", VA = "0x101BFE80")]
	public GameRules()
	{
	}

	// Token: 0x040001A7 RID: 423
	[Token(Token = "0x40001A7")]
	[FieldOffset(Offset = "0x0")]
	public static GameRules.CGameConfig gameConfig;

	// Token: 0x040001A8 RID: 424
	[Token(Token = "0x40001A8")]
	[FieldOffset(Offset = "0x4")]
	public static System.Collections.Generic.Dictionary<string, int> m_Settlement;

	// Token: 0x02000053 RID: 83
	[Token(Token = "0x2000053")]
	public class CGameConfig
	{
		// Token: 0x060001DA RID: 474 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001DA")]
		[Address(RVA = "0x1BFE80", Offset = "0x1BEE80", VA = "0x101BFE80")]
		public CGameConfig()
		{
		}

		// Token: 0x040001A9 RID: 425
		[Token(Token = "0x40001A9")]
		[FieldOffset(Offset = "0x8")]
		public GameRules.CGameConfig.CGlobalPara globalPara;

		// Token: 0x040001AA RID: 426
		[Token(Token = "0x40001AA")]
		[FieldOffset(Offset = "0xC")]
		public GameRules.CGameConfig.CJudge Judge;

		// Token: 0x040001AB RID: 427
		[Token(Token = "0x40001AB")]
		[FieldOffset(Offset = "0x10")]
		public GameRules.CGameConfig.CScore Score;

		// Token: 0x040001AC RID: 428
		[Token(Token = "0x40001AC")]
		[FieldOffset(Offset = "0x14")]
		public GameRules.CGameConfig.CSettlement Settlement;

		// Token: 0x02000054 RID: 84
		[Token(Token = "0x2000054")]
		public class CGlobalPara
		{
			// Token: 0x060001DB RID: 475 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60001DB")]
			[Address(RVA = "0x1D4550", Offset = "0x1D3550", VA = "0x101D4550")]
			public CGlobalPara()
			{
			}

			// Token: 0x040001AD RID: 429
			[Token(Token = "0x40001AD")]
			[FieldOffset(Offset = "0x8")]
			public int ReduceSpeed;

			// Token: 0x040001AE RID: 430
			[Token(Token = "0x40001AE")]
			[FieldOffset(Offset = "0xC")]
			public int ReduceSpeedMiss;

			// Token: 0x040001AF RID: 431
			[Token(Token = "0x40001AF")]
			[FieldOffset(Offset = "0x10")]
			public float Twist;

			// Token: 0x040001B0 RID: 432
			[Token(Token = "0x40001B0")]
			[FieldOffset(Offset = "0x14")]
			public float TwistRelax;

			// Token: 0x040001B1 RID: 433
			[Token(Token = "0x40001B1")]
			[FieldOffset(Offset = "0x18")]
			public System.Collections.Generic.List<GameRules.CGameConfig.CGlobalPara.TwistItem> TwistList;

			// Token: 0x02000055 RID: 85
			[Token(Token = "0x2000055")]
			public class TwistItem
			{
				// Token: 0x060001DC RID: 476 RVA: 0x00002050 File Offset: 0x00000250
				[Token(Token = "0x60001DC")]
				[Address(RVA = "0x1E8EF0", Offset = "0x1E7EF0", VA = "0x101E8EF0")]
				public TwistItem()
				{
				}

				// Token: 0x040001B2 RID: 434
				[Token(Token = "0x40001B2")]
				[FieldOffset(Offset = "0x8")]
				public float Twist;

				// Token: 0x040001B3 RID: 435
				[Token(Token = "0x40001B3")]
				[FieldOffset(Offset = "0xC")]
				public float TwistRelax;
			}
		}

		// Token: 0x02000056 RID: 86
		[Token(Token = "0x2000056")]
		public class CJudge
		{
			// Token: 0x060001DD RID: 477 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60001DD")]
			[Address(RVA = "0x1BFE80", Offset = "0x1BEE80", VA = "0x101BFE80")]
			public CJudge()
			{
			}

			// Token: 0x040001B4 RID: 436
			[Token(Token = "0x40001B4")]
			[FieldOffset(Offset = "0x8")]
			public int Miss;

			// Token: 0x040001B5 RID: 437
			[Token(Token = "0x40001B5")]
			[FieldOffset(Offset = "0xC")]
			public int Good;

			// Token: 0x040001B6 RID: 438
			[Token(Token = "0x40001B6")]
			[FieldOffset(Offset = "0x10")]
			public int Perfect;
		}

		// Token: 0x02000057 RID: 87
		[Token(Token = "0x2000057")]
		public class CScore
		{
			// Token: 0x060001DE RID: 478 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60001DE")]
			[Address(RVA = "0x1BFE80", Offset = "0x1BEE80", VA = "0x101BFE80")]
			public CScore()
			{
			}

			// Token: 0x040001B7 RID: 439
			[Token(Token = "0x40001B7")]
			[FieldOffset(Offset = "0x8")]
			public int Miss;

			// Token: 0x040001B8 RID: 440
			[Token(Token = "0x40001B8")]
			[FieldOffset(Offset = "0xC")]
			public int Good;

			// Token: 0x040001B9 RID: 441
			[Token(Token = "0x40001B9")]
			[FieldOffset(Offset = "0x10")]
			public int Perfect;

			// Token: 0x040001BA RID: 442
			[Token(Token = "0x40001BA")]
			[FieldOffset(Offset = "0x14")]
			public int FeverGood;

			// Token: 0x040001BB RID: 443
			[Token(Token = "0x40001BB")]
			[FieldOffset(Offset = "0x18")]
			public int FeverPerfect;
		}

		// Token: 0x02000058 RID: 88
		[Token(Token = "0x2000058")]
		public class CSettlement
		{
			// Token: 0x060001DF RID: 479 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60001DF")]
			[Address(RVA = "0x1BFE80", Offset = "0x1BEE80", VA = "0x101BFE80")]
			public CSettlement()
			{
			}

			// Token: 0x040001BC RID: 444
			[Token(Token = "0x40001BC")]
			[FieldOffset(Offset = "0x8")]
			public int SS;

			// Token: 0x040001BD RID: 445
			[Token(Token = "0x40001BD")]
			[FieldOffset(Offset = "0xC")]
			public int S;

			// Token: 0x040001BE RID: 446
			[Token(Token = "0x40001BE")]
			[FieldOffset(Offset = "0x10")]
			public int A;

			// Token: 0x040001BF RID: 447
			[Token(Token = "0x40001BF")]
			[FieldOffset(Offset = "0x14")]
			public int B;

			// Token: 0x040001C0 RID: 448
			[Token(Token = "0x40001C0")]
			[FieldOffset(Offset = "0x18")]
			public int C;
		}
	}
}
