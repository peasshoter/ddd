using System;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Core.PathCore;
using DG.Tweening.Plugins.Options;
using Il2CppDummyDll;
using UnityEngine;

namespace DG.Tweening
{
	// Token: 0x020001A4 RID: 420
	[Token(Token = "0x20001A4")]
	public static class DOTweenModulePhysics
	{
		// Token: 0x06000AA3 RID: 2723 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000AA3")]
		[Address(RVA = "0x2B5500", Offset = "0x2B4500", VA = "0x102B5500")]
		public static Tweener DOMove(this Rigidbody target, Vector3 endValue, float duration, bool snapping = false)
		{
			return null;
		}

		// Token: 0x06000AA4 RID: 2724 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000AA4")]
		[Address(RVA = "0x2B50B0", Offset = "0x2B40B0", VA = "0x102B50B0")]
		public static Tweener DOMoveX(this Rigidbody target, float endValue, float duration, bool snapping = false)
		{
			return null;
		}

		// Token: 0x06000AA5 RID: 2725 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000AA5")]
		[Address(RVA = "0x2B5220", Offset = "0x2B4220", VA = "0x102B5220")]
		public static Tweener DOMoveY(this Rigidbody target, float endValue, float duration, bool snapping = false)
		{
			return null;
		}

		// Token: 0x06000AA6 RID: 2726 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000AA6")]
		[Address(RVA = "0x2B5390", Offset = "0x2B4390", VA = "0x102B5390")]
		public static Tweener DOMoveZ(this Rigidbody target, float endValue, float duration, bool snapping = false)
		{
			return null;
		}

		// Token: 0x06000AA7 RID: 2727 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000AA7")]
		[Address(RVA = "0x2B5980", Offset = "0x2B4980", VA = "0x102B5980")]
		public static Tweener DORotate(this Rigidbody target, Vector3 endValue, float duration, RotateMode mode = RotateMode.Fast)
		{
			return null;
		}

		// Token: 0x06000AA8 RID: 2728 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000AA8")]
		[Address(RVA = "0x2B4ED0", Offset = "0x2B3ED0", VA = "0x102B4ED0")]
		public static Tweener DOLookAt(this Rigidbody target, Vector3 towards, float duration, AxisConstraint axisConstraint = AxisConstraint.None, Vector3? up = null)
		{
			return null;
		}

		// Token: 0x06000AA9 RID: 2729 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000AA9")]
		[Address(RVA = "0x2B46F0", Offset = "0x2B36F0", VA = "0x102B46F0")]
		public static Sequence DOJump(this Rigidbody target, Vector3 endValue, float jumpPower, int numJumps, float duration, bool snapping = false)
		{
			return null;
		}

		// Token: 0x06000AAA RID: 2730 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000AAA")]
		[Address(RVA = "0x2B5650", Offset = "0x2B4650", VA = "0x102B5650")]
		public static TweenerCore<Vector3, Path, PathOptions> DOPath(this Rigidbody target, Vector3[] path, float duration, PathType pathType = PathType.Linear, PathMode pathMode = PathMode.Full3D, int resolution = 10, Color? gizmoColor = null)
		{
			return null;
		}

		// Token: 0x06000AAB RID: 2731 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000AAB")]
		[Address(RVA = "0x2B4CF0", Offset = "0x2B3CF0", VA = "0x102B4CF0")]
		public static TweenerCore<Vector3, Path, PathOptions> DOLocalPath(this Rigidbody target, Vector3[] path, float duration, PathType pathType = PathType.Linear, PathMode pathMode = PathMode.Full3D, int resolution = 10, Color? gizmoColor = null)
		{
			return null;
		}

		// Token: 0x06000AAC RID: 2732 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000AAC")]
		[Address(RVA = "0x2B5820", Offset = "0x2B4820", VA = "0x102B5820")]
		internal static TweenerCore<Vector3, Path, PathOptions> DOPath(this Rigidbody target, Path path, float duration, PathMode pathMode = PathMode.Full3D)
		{
			return null;
		}

		// Token: 0x06000AAD RID: 2733 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000AAD")]
		[Address(RVA = "0x2B4B80", Offset = "0x2B3B80", VA = "0x102B4B80")]
		internal static TweenerCore<Vector3, Path, PathOptions> DOLocalPath(this Rigidbody target, Path path, float duration, PathMode pathMode = PathMode.Full3D)
		{
			return null;
		}
	}
}
