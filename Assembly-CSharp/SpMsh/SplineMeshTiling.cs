using System;
using Il2CppDummyDll;
using UnityEngine;

namespace SpMsh
{
	// Token: 0x0200017E RID: 382
	[Token(Token = "0x200017E")]
	[DisallowMultipleComponent]
	[SelectionBase]
	[ExecuteInEditMode]
	public class SplineMeshTiling : MonoBehaviour
	{
		// Token: 0x060009CA RID: 2506 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009CA")]
		[Address(RVA = "0x2CAE90", Offset = "0x2C9E90", VA = "0x102CAE90")]
		private void OnEnable()
		{
		}

		// Token: 0x060009CB RID: 2507 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009CB")]
		[Address(RVA = "0x2CB040", Offset = "0x2CA040", VA = "0x102CB040")]
		private void OnValidate()
		{
		}

		// Token: 0x060009CC RID: 2508 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009CC")]
		[Address(RVA = "0x2CB0A0", Offset = "0x2CA0A0", VA = "0x102CB0A0")]
		private void Update()
		{
		}

		// Token: 0x060009CD RID: 2509 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009CD")]
		[Address(RVA = "0x2CA540", Offset = "0x2C9540", VA = "0x102CA540")]
		public void CreateMeshes()
		{
		}

		// Token: 0x060009CE RID: 2510 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60009CE")]
		[Address(RVA = "0x2CAA40", Offset = "0x2C9A40", VA = "0x102CAA40")]
		private GameObject FindOrCreate(string name)
		{
			return null;
		}

		// Token: 0x060009CF RID: 2511 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009CF")]
		[Address(RVA = "0x2CB0E0", Offset = "0x2CA0E0", VA = "0x102CB0E0")]
		public SplineMeshTiling()
		{
		}

		// Token: 0x040009AE RID: 2478
		[Token(Token = "0x40009AE")]
		[FieldOffset(Offset = "0xC")]
		private GameObject generated;

		// Token: 0x040009AF RID: 2479
		[Token(Token = "0x40009AF")]
		[FieldOffset(Offset = "0x10")]
		private Spl spline;

		// Token: 0x040009B0 RID: 2480
		[Token(Token = "0x40009B0")]
		[FieldOffset(Offset = "0x14")]
		private bool toUpdate;

		// Token: 0x040009B1 RID: 2481
		[Token(Token = "0x40009B1")]
		[FieldOffset(Offset = "0x18")]
		[Tooltip("Mesh to bend along the spline.")]
		public Mesh mesh;

		// Token: 0x040009B2 RID: 2482
		[Token(Token = "0x40009B2")]
		[FieldOffset(Offset = "0x1C")]
		[Tooltip("Material to apply on the bent mesh.")]
		public Material material;

		// Token: 0x040009B3 RID: 2483
		[Token(Token = "0x40009B3")]
		[FieldOffset(Offset = "0x20")]
		[Tooltip("Physic material to apply on the bent mesh.")]
		public PhysicMaterial physicMaterial;

		// Token: 0x040009B4 RID: 2484
		[Token(Token = "0x40009B4")]
		[FieldOffset(Offset = "0x24")]
		[Tooltip("Translation to apply on the mesh before bending it.")]
		public Vector3 translation;

		// Token: 0x040009B5 RID: 2485
		[Token(Token = "0x40009B5")]
		[FieldOffset(Offset = "0x30")]
		[Tooltip("Rotation to apply on the mesh before bending it.")]
		public Vector3 rotation;

		// Token: 0x040009B6 RID: 2486
		[Token(Token = "0x40009B6")]
		[FieldOffset(Offset = "0x3C")]
		[Tooltip("Scale to apply on the mesh before bending it.")]
		public Vector3 scale;

		// Token: 0x040009B7 RID: 2487
		[Token(Token = "0x40009B7")]
		[FieldOffset(Offset = "0x48")]
		[Tooltip("If true, a mesh collider will be generated.")]
		public bool generateCollider;

		// Token: 0x040009B8 RID: 2488
		[Token(Token = "0x40009B8")]
		[FieldOffset(Offset = "0x49")]
		[Tooltip("If true, the mesh will be bent on play mode. If false, the bent mesh will be kept from the editor mode, allowing lighting baking.")]
		public bool updateInPlayMode;

		// Token: 0x040009B9 RID: 2489
		[Token(Token = "0x40009B9")]
		[FieldOffset(Offset = "0x4A")]
		[Tooltip("If true, a mesh will be placed on each curve of the spline. If false, a single mesh will be placed for the whole spline.")]
		public bool curveSpace;

		// Token: 0x040009BA RID: 2490
		[Token(Token = "0x40009BA")]
		[FieldOffset(Offset = "0x4C")]
		[Tooltip("The mode to use to fill the choosen interval with the bent mesh.")]
		public MeshBender.FillingMode mode;
	}
}
