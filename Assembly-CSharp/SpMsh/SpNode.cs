using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace SpMsh
{
	// Token: 0x02000169 RID: 361
	[Token(Token = "0x2000169")]
	[System.Serializable]
	public class SpNode
	{
		// Token: 0x170000BD RID: 189
		// (get) Token: 0x06000935 RID: 2357 RVA: 0x00003360 File Offset: 0x00001560
		// (set) Token: 0x06000936 RID: 2358 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000BD")]
		public Vector3 Position
		{
			[Token(Token = "0x6000935")]
			[Address(RVA = "0x2C8660", Offset = "0x2C7660", VA = "0x102C8660")]
			get
			{
				return default(Vector3);
			}
			[Token(Token = "0x6000936")]
			[Address(RVA = "0x2C8800", Offset = "0x2C7800", VA = "0x102C8800")]
			set
			{
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x06000937 RID: 2359 RVA: 0x00003378 File Offset: 0x00001578
		// (set) Token: 0x06000938 RID: 2360 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000BE")]
		public Vector3 Direction
		{
			[Token(Token = "0x6000937")]
			[Address(RVA = "0x2C8640", Offset = "0x2C7640", VA = "0x102C8640")]
			get
			{
				return default(Vector3);
			}
			[Token(Token = "0x6000938")]
			[Address(RVA = "0x2C8750", Offset = "0x2C7750", VA = "0x102C8750")]
			set
			{
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x06000939 RID: 2361 RVA: 0x00003390 File Offset: 0x00001590
		// (set) Token: 0x0600093A RID: 2362 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000BF")]
		public Vector3 Up
		{
			[Token(Token = "0x6000939")]
			[Address(RVA = "0x2C86B0", Offset = "0x2C76B0", VA = "0x102C86B0")]
			get
			{
				return default(Vector3);
			}
			[Token(Token = "0x600093A")]
			[Address(RVA = "0x2C89C0", Offset = "0x2C79C0", VA = "0x102C89C0")]
			set
			{
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x0600093B RID: 2363 RVA: 0x000033A8 File Offset: 0x000015A8
		// (set) Token: 0x0600093C RID: 2364 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000C0")]
		public Vector2 Scale
		{
			[Token(Token = "0x600093B")]
			[Address(RVA = "0x2C8680", Offset = "0x2C7680", VA = "0x102C8680")]
			get
			{
				return default(Vector2);
			}
			[Token(Token = "0x600093C")]
			[Address(RVA = "0x2C8930", Offset = "0x2C7930", VA = "0x102C8930")]
			set
			{
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x0600093D RID: 2365 RVA: 0x000033C0 File Offset: 0x000015C0
		// (set) Token: 0x0600093E RID: 2366 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000C1")]
		public float Roll
		{
			[Token(Token = "0x600093D")]
			[Address(RVA = "0x2BE470", Offset = "0x2BD470", VA = "0x102BE470")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x600093E")]
			[Address(RVA = "0x2C88B0", Offset = "0x2C78B0", VA = "0x102C88B0")]
			set
			{
			}
		}

		// Token: 0x0600093F RID: 2367 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600093F")]
		[Address(RVA = "0x2C84F0", Offset = "0x2C74F0", VA = "0x102C84F0")]
		public SpNode(Vector3 position, Vector3 direction)
		{
		}

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06000940 RID: 2368 RVA: 0x00002050 File Offset: 0x00000250
		// (remove) Token: 0x06000941 RID: 2369 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x14000002")]
		[HideInInspector]
		public event System.EventHandler Changed
		{
			[Token(Token = "0x6000940")]
			[Address(RVA = "0x2C85C0", Offset = "0x2C75C0", VA = "0x102C85C0")]
			[System.Runtime.CompilerServices.CompilerGenerated]
			add
			{
			}
			[Token(Token = "0x6000941")]
			[Address(RVA = "0x2C86D0", Offset = "0x2C76D0", VA = "0x102C86D0")]
			[System.Runtime.CompilerServices.CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x0400092E RID: 2350
		[Token(Token = "0x400092E")]
		[FieldOffset(Offset = "0x8")]
		[SerializeField]
		private Vector3 position;

		// Token: 0x0400092F RID: 2351
		[Token(Token = "0x400092F")]
		[FieldOffset(Offset = "0x14")]
		[SerializeField]
		private Vector3 direction;

		// Token: 0x04000930 RID: 2352
		[Token(Token = "0x4000930")]
		[FieldOffset(Offset = "0x20")]
		[SerializeField]
		private Vector3 up;

		// Token: 0x04000931 RID: 2353
		[Token(Token = "0x4000931")]
		[FieldOffset(Offset = "0x2C")]
		[SerializeField]
		private Vector2 scale;

		// Token: 0x04000932 RID: 2354
		[Token(Token = "0x4000932")]
		[FieldOffset(Offset = "0x34")]
		[SerializeField]
		private float roll;
	}
}
