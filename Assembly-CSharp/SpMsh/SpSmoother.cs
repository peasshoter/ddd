using System;
using Il2CppDummyDll;
using UnityEngine;

namespace SpMsh
{
	// Token: 0x0200016A RID: 362
	[Token(Token = "0x200016A")]
	[DisallowMultipleComponent]
	[ExecuteInEditMode]
	[RequireComponent(typeof(Spl))]
	public class SpSmoother : MonoBehaviour
	{
		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x06000942 RID: 2370 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170000C2")]
		private Spl Spline
		{
			[Token(Token = "0x6000942")]
			[Address(RVA = "0x2C9A90", Offset = "0x2C8A90", VA = "0x102C9A90")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000943 RID: 2371 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000943")]
		[Address(RVA = "0x2C9320", Offset = "0x2C8320", VA = "0x102C9320")]
		private void OnValidate()
		{
		}

		// Token: 0x06000944 RID: 2372 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000944")]
		[Address(RVA = "0x2C8C60", Offset = "0x2C7C60", VA = "0x102C8C60")]
		private void OnEnable()
		{
		}

		// Token: 0x06000945 RID: 2373 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000945")]
		[Address(RVA = "0x2C8A70", Offset = "0x2C7A70", VA = "0x102C8A70")]
		private void OnDisable()
		{
		}

		// Token: 0x06000946 RID: 2374 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000946")]
		[Address(RVA = "0x2C97F0", Offset = "0x2C87F0", VA = "0x102C97F0")]
		private void Spline_NodeListChanged(object sender, ListChangedEventArgs<SpNode> args)
		{
		}

		// Token: 0x06000947 RID: 2375 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000947")]
		[Address(RVA = "0x2C8E70", Offset = "0x2C7E70", VA = "0x102C8E70")]
		private void OnNodeChanged(object sender, System.EventArgs e)
		{
		}

		// Token: 0x06000948 RID: 2376 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000948")]
		[Address(RVA = "0x2C9470", Offset = "0x2C8470", VA = "0x102C9470")]
		private void SmoothNode(SpNode node)
		{
		}

		// Token: 0x06000949 RID: 2377 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000949")]
		[Address(RVA = "0x2C9330", Offset = "0x2C8330", VA = "0x102C9330")]
		private void SmoothAll()
		{
		}

		// Token: 0x0600094A RID: 2378 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600094A")]
		[Address(RVA = "0x2C9A70", Offset = "0x2C8A70", VA = "0x102C9A70")]
		public SpSmoother()
		{
		}

		// Token: 0x04000934 RID: 2356
		[Token(Token = "0x4000934")]
		[FieldOffset(Offset = "0xC")]
		private Spl spline;

		// Token: 0x04000935 RID: 2357
		[Token(Token = "0x4000935")]
		[FieldOffset(Offset = "0x10")]
		[Range(0f, 1f)]
		public float curvature;
	}
}
