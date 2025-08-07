using System;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Core.PathCore;
using DG.Tweening.Plugins.Options;
using Il2CppDummyDll;
using UnityEngine;

namespace DG.Tweening
{
	// Token: 0x020001EB RID: 491
	[Token(Token = "0x20001EB")]
	public static class DOTweenModuleUtils
	{
		// Token: 0x06000BA1 RID: 2977 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BA1")]
		[Address(RVA = "0x2CDAD0", Offset = "0x2CCAD0", VA = "0x102CDAD0")]
		public static void Init()
		{
		}

		// Token: 0x04000B32 RID: 2866
		[Token(Token = "0x4000B32")]
		[FieldOffset(Offset = "0x0")]
		private static bool _initialized;

		// Token: 0x020001EC RID: 492
		[Token(Token = "0x20001EC")]
		public static class Physics
		{
			// Token: 0x06000BA2 RID: 2978 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000BA2")]
			[Address(RVA = "0x2CF7C0", Offset = "0x2CE7C0", VA = "0x102CF7C0")]
			public static void SetOrientationOnPath(PathOptions options, Tween t, Quaternion newRot, Transform trans)
			{
			}

			// Token: 0x06000BA3 RID: 2979 RVA: 0x00004158 File Offset: 0x00002358
			[Token(Token = "0x6000BA3")]
			[Address(RVA = "0x2CF6E0", Offset = "0x2CE6E0", VA = "0x102CF6E0")]
			public static bool HasRigidbody2D(Component target)
			{
				return default(bool);
			}

			// Token: 0x06000BA4 RID: 2980 RVA: 0x00004170 File Offset: 0x00002370
			[Token(Token = "0x6000BA4")]
			[Address(RVA = "0x2CF750", Offset = "0x2CE750", VA = "0x102CF750")]
			public static bool HasRigidbody(Component target)
			{
				return default(bool);
			}

			// Token: 0x06000BA5 RID: 2981 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x6000BA5")]
			[Address(RVA = "0x2CF5F0", Offset = "0x2CE5F0", VA = "0x102CF5F0")]
			public static TweenerCore<Vector3, Path, PathOptions> CreateDOTweenPathTween(MonoBehaviour target, bool tweenRigidbody, bool isLocal, Path path, float duration, PathMode pathMode)
			{
				return null;
			}
		}
	}
}
