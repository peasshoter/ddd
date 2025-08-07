using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace SpMsh
{
	// Token: 0x0200017C RID: 380
	[Token(Token = "0x200017C")]
	public struct SourceMesh
	{
		// Token: 0x170000CB RID: 203
		// (get) Token: 0x060009B0 RID: 2480 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170000CB")]
		internal Mesh Mesh
		{
			[Token(Token = "0x60009B0")]
			[Address(RVA = "0x1FBBD0", Offset = "0x1FABD0", VA = "0x101FBBD0")]
			[System.Runtime.CompilerServices.CompilerGenerated]
			[System.Runtime.CompilerServices.IsReadOnly]
			get
			{
				return null;
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x060009B1 RID: 2481 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170000CC")]
		internal System.Collections.Generic.List<MeshVertex> Vertices
		{
			[Token(Token = "0x60009B1")]
			[Address(RVA = "0x2C83F0", Offset = "0x2C73F0", VA = "0x102C83F0")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x060009B2 RID: 2482 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170000CD")]
		internal int[] Triangles
		{
			[Token(Token = "0x60009B2")]
			[Address(RVA = "0x2C83D0", Offset = "0x2C73D0", VA = "0x102C83D0")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x060009B3 RID: 2483 RVA: 0x00003528 File Offset: 0x00001728
		[Token(Token = "0x170000CE")]
		internal float MinX
		{
			[Token(Token = "0x60009B3")]
			[Address(RVA = "0x2C83B0", Offset = "0x2C73B0", VA = "0x102C83B0")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x060009B4 RID: 2484 RVA: 0x00003540 File Offset: 0x00001740
		[Token(Token = "0x170000CF")]
		internal float Length
		{
			[Token(Token = "0x60009B4")]
			[Address(RVA = "0x2C8390", Offset = "0x2C7390", VA = "0x102C8390")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x060009B5 RID: 2485 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009B5")]
		[Address(RVA = "0x2C8340", Offset = "0x2C7340", VA = "0x102C8340")]
		private SourceMesh(Mesh mesh)
		{
		}

		// Token: 0x060009B6 RID: 2486 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009B6")]
		[Address(RVA = "0x2C82E0", Offset = "0x2C72E0", VA = "0x102C82E0")]
		private SourceMesh(SourceMesh other)
		{
		}

		// Token: 0x060009B7 RID: 2487 RVA: 0x00003558 File Offset: 0x00001758
		[Token(Token = "0x60009B7")]
		[Address(RVA = "0x2C7CC0", Offset = "0x2C6CC0", VA = "0x102C7CC0")]
		public static SourceMesh Build(Mesh mesh)
		{
			return default(SourceMesh);
		}

		// Token: 0x060009B8 RID: 2488 RVA: 0x00003570 File Offset: 0x00001770
		[Token(Token = "0x60009B8")]
		[Address(RVA = "0x2C8210", Offset = "0x2C7210", VA = "0x102C8210")]
		public SourceMesh Translate(Vector3 translation)
		{
			return default(SourceMesh);
		}

		// Token: 0x060009B9 RID: 2489 RVA: 0x00003588 File Offset: 0x00001788
		[Token(Token = "0x60009B9")]
		[Address(RVA = "0x2C81A0", Offset = "0x2C71A0", VA = "0x102C81A0")]
		public SourceMesh Translate(float x, float y, float z)
		{
			return default(SourceMesh);
		}

		// Token: 0x060009BA RID: 2490 RVA: 0x000035A0 File Offset: 0x000017A0
		[Token(Token = "0x60009BA")]
		[Address(RVA = "0x2C7FB0", Offset = "0x2C6FB0", VA = "0x102C7FB0")]
		public SourceMesh Rotate(Quaternion rotation)
		{
			return default(SourceMesh);
		}

		// Token: 0x060009BB RID: 2491 RVA: 0x000035B8 File Offset: 0x000017B8
		[Token(Token = "0x60009BB")]
		[Address(RVA = "0x2C8070", Offset = "0x2C7070", VA = "0x102C8070")]
		public SourceMesh Scale(Vector3 scale)
		{
			return default(SourceMesh);
		}

		// Token: 0x060009BC RID: 2492 RVA: 0x000035D0 File Offset: 0x000017D0
		[Token(Token = "0x60009BC")]
		[Address(RVA = "0x2C8130", Offset = "0x2C7130", VA = "0x102C8130")]
		public SourceMesh Scale(float x, float y, float z)
		{
			return default(SourceMesh);
		}

		// Token: 0x060009BD RID: 2493 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009BD")]
		[Address(RVA = "0x2C7490", Offset = "0x2C6490", VA = "0x102C7490")]
		private void BuildData()
		{
		}

		// Token: 0x060009BE RID: 2494 RVA: 0x000035E8 File Offset: 0x000017E8
		[Token(Token = "0x60009BE")]
		[Address(RVA = "0x2C7D10", Offset = "0x2C6D10", VA = "0x102C7D10", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x060009BF RID: 2495 RVA: 0x00003600 File Offset: 0x00001800
		[Token(Token = "0x60009BF")]
		[Address(RVA = "0x2C7F40", Offset = "0x2C6F40", VA = "0x102C7F40", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x060009C0 RID: 2496 RVA: 0x00003618 File Offset: 0x00001818
		[Token(Token = "0x60009C0")]
		[Address(RVA = "0x2C8410", Offset = "0x2C7410", VA = "0x102C8410")]
		public static bool operator ==(SourceMesh sm1, SourceMesh sm2)
		{
			return default(bool);
		}

		// Token: 0x060009C1 RID: 2497 RVA: 0x00003630 File Offset: 0x00001830
		[Token(Token = "0x60009C1")]
		[Address(RVA = "0x2C8480", Offset = "0x2C7480", VA = "0x102C8480")]
		public static bool operator !=(SourceMesh sm1, SourceMesh sm2)
		{
			return default(bool);
		}

		// Token: 0x0400099F RID: 2463
		[Token(Token = "0x400099F")]
		[FieldOffset(Offset = "0x0")]
		private Vector3 translation;

		// Token: 0x040009A0 RID: 2464
		[Token(Token = "0x40009A0")]
		[FieldOffset(Offset = "0xC")]
		private Quaternion rotation;

		// Token: 0x040009A1 RID: 2465
		[Token(Token = "0x40009A1")]
		[FieldOffset(Offset = "0x1C")]
		private Vector3 scale;

		// Token: 0x040009A3 RID: 2467
		[Token(Token = "0x40009A3")]
		[FieldOffset(Offset = "0x2C")]
		private System.Collections.Generic.List<MeshVertex> vertices;

		// Token: 0x040009A4 RID: 2468
		[Token(Token = "0x40009A4")]
		[FieldOffset(Offset = "0x30")]
		private int[] triangles;

		// Token: 0x040009A5 RID: 2469
		[Token(Token = "0x40009A5")]
		[FieldOffset(Offset = "0x34")]
		private float minX;

		// Token: 0x040009A6 RID: 2470
		[Token(Token = "0x40009A6")]
		[FieldOffset(Offset = "0x38")]
		private float length;
	}
}
