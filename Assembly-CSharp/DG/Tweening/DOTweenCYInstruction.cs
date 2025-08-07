using System;
using Il2CppDummyDll;
using UnityEngine;

namespace DG.Tweening
{
	// Token: 0x020001E4 RID: 484
	[Token(Token = "0x20001E4")]
	public static class DOTweenCYInstruction
	{
		// Token: 0x020001E5 RID: 485
		[Token(Token = "0x20001E5")]
		public class WaitForCompletion : CustomYieldInstruction
		{
			// Token: 0x170000EA RID: 234
			// (get) Token: 0x06000B95 RID: 2965 RVA: 0x000040C8 File Offset: 0x000022C8
			[Token(Token = "0x170000EA")]
			public override bool keepWaiting
			{
				[Token(Token = "0x6000B95")]
				[Address(RVA = "0x2D9490", Offset = "0x2D8490", VA = "0x102D9490", Slot = "7")]
				get
				{
					return default(bool);
				}
			}

			// Token: 0x06000B96 RID: 2966 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000B96")]
			[Address(RVA = "0x2D9470", Offset = "0x2D8470", VA = "0x102D9470")]
			public WaitForCompletion(Tween tween)
			{
			}

			// Token: 0x04000B2A RID: 2858
			[Token(Token = "0x4000B2A")]
			[FieldOffset(Offset = "0x8")]
			private readonly Tween t;
		}

		// Token: 0x020001E6 RID: 486
		[Token(Token = "0x20001E6")]
		public class WaitForRewind : CustomYieldInstruction
		{
			// Token: 0x170000EB RID: 235
			// (get) Token: 0x06000B97 RID: 2967 RVA: 0x000040E0 File Offset: 0x000022E0
			[Token(Token = "0x170000EB")]
			public override bool keepWaiting
			{
				[Token(Token = "0x6000B97")]
				[Address(RVA = "0x2D95E0", Offset = "0x2D85E0", VA = "0x102D95E0", Slot = "7")]
				get
				{
					return default(bool);
				}
			}

			// Token: 0x06000B98 RID: 2968 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000B98")]
			[Address(RVA = "0x2D9470", Offset = "0x2D8470", VA = "0x102D9470")]
			public WaitForRewind(Tween tween)
			{
			}

			// Token: 0x04000B2B RID: 2859
			[Token(Token = "0x4000B2B")]
			[FieldOffset(Offset = "0x8")]
			private readonly Tween t;
		}

		// Token: 0x020001E7 RID: 487
		[Token(Token = "0x20001E7")]
		public class WaitForKill : CustomYieldInstruction
		{
			// Token: 0x170000EC RID: 236
			// (get) Token: 0x06000B99 RID: 2969 RVA: 0x000040F8 File Offset: 0x000022F8
			[Token(Token = "0x170000EC")]
			public override bool keepWaiting
			{
				[Token(Token = "0x6000B99")]
				[Address(RVA = "0x2D9530", Offset = "0x2D8530", VA = "0x102D9530", Slot = "7")]
				get
				{
					return default(bool);
				}
			}

			// Token: 0x06000B9A RID: 2970 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000B9A")]
			[Address(RVA = "0x2D9470", Offset = "0x2D8470", VA = "0x102D9470")]
			public WaitForKill(Tween tween)
			{
			}

			// Token: 0x04000B2C RID: 2860
			[Token(Token = "0x4000B2C")]
			[FieldOffset(Offset = "0x8")]
			private readonly Tween t;
		}

		// Token: 0x020001E8 RID: 488
		[Token(Token = "0x20001E8")]
		public class WaitForElapsedLoops : CustomYieldInstruction
		{
			// Token: 0x170000ED RID: 237
			// (get) Token: 0x06000B9B RID: 2971 RVA: 0x00004110 File Offset: 0x00002310
			[Token(Token = "0x170000ED")]
			public override bool keepWaiting
			{
				[Token(Token = "0x6000B9B")]
				[Address(RVA = "0x2D94F0", Offset = "0x2D84F0", VA = "0x102D94F0", Slot = "7")]
				get
				{
					return default(bool);
				}
			}

			// Token: 0x06000B9C RID: 2972 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000B9C")]
			[Address(RVA = "0x2D94C0", Offset = "0x2D84C0", VA = "0x102D94C0")]
			public WaitForElapsedLoops(Tween tween, int elapsedLoops)
			{
			}

			// Token: 0x04000B2D RID: 2861
			[Token(Token = "0x4000B2D")]
			[FieldOffset(Offset = "0x8")]
			private readonly Tween t;

			// Token: 0x04000B2E RID: 2862
			[Token(Token = "0x4000B2E")]
			[FieldOffset(Offset = "0xC")]
			private readonly int elapsedLoops;
		}

		// Token: 0x020001E9 RID: 489
		[Token(Token = "0x20001E9")]
		public class WaitForPosition : CustomYieldInstruction
		{
			// Token: 0x170000EE RID: 238
			// (get) Token: 0x06000B9D RID: 2973 RVA: 0x00004128 File Offset: 0x00002328
			[Token(Token = "0x170000EE")]
			public override bool keepWaiting
			{
				[Token(Token = "0x6000B9D")]
				[Address(RVA = "0x2D9580", Offset = "0x2D8580", VA = "0x102D9580", Slot = "7")]
				get
				{
					return default(bool);
				}
			}

			// Token: 0x06000B9E RID: 2974 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000B9E")]
			[Address(RVA = "0x2D9550", Offset = "0x2D8550", VA = "0x102D9550")]
			public WaitForPosition(Tween tween, float position)
			{
			}

			// Token: 0x04000B2F RID: 2863
			[Token(Token = "0x4000B2F")]
			[FieldOffset(Offset = "0x8")]
			private readonly Tween t;

			// Token: 0x04000B30 RID: 2864
			[Token(Token = "0x4000B30")]
			[FieldOffset(Offset = "0xC")]
			private readonly float position;
		}

		// Token: 0x020001EA RID: 490
		[Token(Token = "0x20001EA")]
		public class WaitForStart : CustomYieldInstruction
		{
			// Token: 0x170000EF RID: 239
			// (get) Token: 0x06000B9F RID: 2975 RVA: 0x00004140 File Offset: 0x00002340
			[Token(Token = "0x170000EF")]
			public override bool keepWaiting
			{
				[Token(Token = "0x6000B9F")]
				[Address(RVA = "0x2D9640", Offset = "0x2D8640", VA = "0x102D9640", Slot = "7")]
				get
				{
					return default(bool);
				}
			}

			// Token: 0x06000BA0 RID: 2976 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000BA0")]
			[Address(RVA = "0x2D9470", Offset = "0x2D8470", VA = "0x102D9470")]
			public WaitForStart(Tween tween)
			{
			}

			// Token: 0x04000B31 RID: 2865
			[Token(Token = "0x4000B31")]
			[FieldOffset(Offset = "0x8")]
			private readonly Tween t;
		}
	}
}
