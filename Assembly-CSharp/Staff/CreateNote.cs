using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace Staff
{
	// Token: 0x0200027C RID: 636
	[Token(Token = "0x200027C")]
	public class CreateNote
	{
		// Token: 0x170001DA RID: 474
		// (get) Token: 0x06000EAE RID: 3758 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170001DA")]
		public static CreateNote Instance
		{
			[Token(Token = "0x6000EAE")]
			[Address(RVA = "0x200F60", Offset = "0x1FFF60", VA = "0x10200F60")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000EAF RID: 3759 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EAF")]
		[Address(RVA = "0x200310", Offset = "0x1FF310", VA = "0x10200310")]
		public void InitData(StaffUI panel)
		{
		}

		// Token: 0x06000EB0 RID: 3760 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EB0")]
		[Address(RVA = "0x200C30", Offset = "0x1FFC30", VA = "0x10200C30")]
		public void ReleaseData()
		{
		}

		// Token: 0x06000EB1 RID: 3761 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EB1")]
		[Address(RVA = "0x200C60", Offset = "0x1FFC60", VA = "0x10200C60")]
		public void ReleaseTemplate()
		{
		}

		// Token: 0x06000EB2 RID: 3762 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EB2")]
		[Address(RVA = "0x200870", Offset = "0x1FF870", VA = "0x10200870")]
		private void LoadStaffPrefab()
		{
		}

		// Token: 0x06000EB3 RID: 3763 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EB3")]
		[Address(RVA = "0x200470", Offset = "0x1FF470", VA = "0x10200470")]
		private void InitNoteDic()
		{
		}

		// Token: 0x06000EB4 RID: 3764 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000EB4")]
		[Address(RVA = "0x200720", Offset = "0x1FF720", VA = "0x10200720")]
		private GameObject LoadPrefab(string name, Transform trans, string path)
		{
			return null;
		}

		// Token: 0x06000EB5 RID: 3765 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EB5")]
		[Address(RVA = "0x200CB0", Offset = "0x1FFCB0", VA = "0x10200CB0")]
		public void SetDataInfo(CNote noteinfo, int curline, System.Collections.Generic.List<BarInfo> row)
		{
		}

		// Token: 0x06000EB6 RID: 3766 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000EB6")]
		[Address(RVA = "0x1FE950", Offset = "0x1FD950", VA = "0x101FE950")]
		public BarInfo CreateOneBar(int barNumber, Vector2 barPos, float barWidth, float barScale, int beatNum, bool barScaleIsChange)
		{
			return null;
		}

		// Token: 0x06000EB7 RID: 3767 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EB7")]
		[Address(RVA = "0x1FE540", Offset = "0x1FD540", VA = "0x101FE540")]
		public void CreateNormalNote()
		{
		}

		// Token: 0x06000EB8 RID: 3768 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EB8")]
		[Address(RVA = "0x1FF7D0", Offset = "0x1FE7D0", VA = "0x101FF7D0")]
		private void CreateStaffLine(GameObject note)
		{
		}

		// Token: 0x06000EB9 RID: 3769 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EB9")]
		[Address(RVA = "0x1FDD70", Offset = "0x1FCD70", VA = "0x101FDD70")]
		private void CreateDotted(GameObject note)
		{
		}

		// Token: 0x06000EBA RID: 3770 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EBA")]
		[Address(RVA = "0x200CD0", Offset = "0x1FFCD0", VA = "0x10200CD0")]
		public void SetRealityPosX()
		{
		}

		// Token: 0x06000EBB RID: 3771 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EBB")]
		[Address(RVA = "0x200D50", Offset = "0x1FFD50", VA = "0x10200D50")]
		public void SetRedNote(GameObject obj)
		{
		}

		// Token: 0x06000EBC RID: 3772 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000EBC")]
		[Address(RVA = "0x1FED20", Offset = "0x1FDD20", VA = "0x101FED20")]
		public System.Collections.Generic.Dictionary<BarInfo, System.Collections.Generic.Dictionary<int, System.Collections.Generic.List<RedNote>>> CreateRedNote()
		{
			return null;
		}

		// Token: 0x06000EBD RID: 3773 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EBD")]
		[Address(RVA = "0x200B10", Offset = "0x1FFB10", VA = "0x10200B10")]
		private void RectTransformClone(RectTransform trans1, RectTransform trans2)
		{
		}

		// Token: 0x06000EBE RID: 3774 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EBE")]
		[Address(RVA = "0x1FE020", Offset = "0x1FD020", VA = "0x101FE020")]
		public void CreateGraceNote()
		{
		}

		// Token: 0x06000EBF RID: 3775 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EBF")]
		[Address(RVA = "0x1FE290", Offset = "0x1FD290", VA = "0x101FE290")]
		public void CreateLeftRightHand()
		{
		}

		// Token: 0x06000EC0 RID: 3776 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EC0")]
		[Address(RVA = "0x1FFBF0", Offset = "0x1FEBF0", VA = "0x101FFBF0")]
		public void CreateTriplet()
		{
		}

		// Token: 0x06000EC1 RID: 3777 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EC1")]
		[Address(RVA = "0x1FF530", Offset = "0x1FE530", VA = "0x101FF530")]
		public void CreateSoftHeavySound()
		{
		}

		// Token: 0x06000EC2 RID: 3778 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EC2")]
		[Address(RVA = "0x1FD7C0", Offset = "0x1FC7C0", VA = "0x101FD7C0")]
		public void CreateCrescAndDim()
		{
		}

		// Token: 0x06000EC3 RID: 3779 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EC3")]
		[Address(RVA = "0x1FD4E0", Offset = "0x1FC4E0", VA = "0x101FD4E0")]
		public void CheckCrescDimIsOver(int curline, RectTransform parent)
		{
		}

		// Token: 0x06000EC4 RID: 3780 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EC4")]
		[Address(RVA = "0x200E60", Offset = "0x1FFE60", VA = "0x10200E60")]
		public CreateNote()
		{
		}

		// Token: 0x04000E94 RID: 3732
		[Token(Token = "0x4000E94")]
		[FieldOffset(Offset = "0x0")]
		private static CreateNote m_Instance;

		// Token: 0x04000E95 RID: 3733
		[Token(Token = "0x4000E95")]
		[FieldOffset(Offset = "0x8")]
		private StaffUI m_Panel;

		// Token: 0x04000E96 RID: 3734
		[Token(Token = "0x4000E96")]
		[FieldOffset(Offset = "0xC")]
		private GameObject m_BarItemTemp;

		// Token: 0x04000E97 RID: 3735
		[Token(Token = "0x4000E97")]
		[FieldOffset(Offset = "0x10")]
		private GameObject m_NotePool;

		// Token: 0x04000E98 RID: 3736
		[Token(Token = "0x4000E98")]
		[FieldOffset(Offset = "0x14")]
		private readonly int constAugment;

		// Token: 0x04000E99 RID: 3737
		[Token(Token = "0x4000E99")]
		[FieldOffset(Offset = "0x18")]
		private readonly float lineSpacing;

		// Token: 0x04000E9A RID: 3738
		[Token(Token = "0x4000E9A")]
		[FieldOffset(Offset = "0x1C")]
		private readonly float noteHeightOffset;

		// Token: 0x04000E9B RID: 3739
		[Token(Token = "0x4000E9B")]
		[FieldOffset(Offset = "0x20")]
		private readonly float tailHeightOffset;

		// Token: 0x04000E9C RID: 3740
		[Token(Token = "0x4000E9C")]
		[FieldOffset(Offset = "0x24")]
		private float baseWidth;

		// Token: 0x04000E9D RID: 3741
		[Token(Token = "0x4000E9D")]
		[FieldOffset(Offset = "0x28")]
		private int curLine;

		// Token: 0x04000E9E RID: 3742
		[Token(Token = "0x4000E9E")]
		[FieldOffset(Offset = "0x2C")]
		private System.Collections.Generic.List<BarInfo> curRow;

		// Token: 0x04000E9F RID: 3743
		[Token(Token = "0x4000E9F")]
		[FieldOffset(Offset = "0x30")]
		private BarInfo curBarInfo;

		// Token: 0x04000EA0 RID: 3744
		[Token(Token = "0x4000EA0")]
		[FieldOffset(Offset = "0x34")]
		private CNote curNote;

		// Token: 0x04000EA1 RID: 3745
		[Token(Token = "0x4000EA1")]
		[FieldOffset(Offset = "0x38")]
		private CNote validNoteInfo;

		// Token: 0x04000EA2 RID: 3746
		[Token(Token = "0x4000EA2")]
		[FieldOffset(Offset = "0x3C")]
		private System.Collections.Generic.List<CrescDimInfo> crescDimList;

		// Token: 0x04000EA3 RID: 3747
		[Token(Token = "0x4000EA3")]
		[FieldOffset(Offset = "0x40")]
		public System.Collections.Generic.Dictionary<BarInfo, System.Collections.Generic.List<System.Collections.Generic.List<CNote>>> noteTransOfBar;

		// Token: 0x04000EA4 RID: 3748
		[Token(Token = "0x4000EA4")]
		[FieldOffset(Offset = "0x44")]
		private System.Collections.Generic.Dictionary<string, GameObject> notesDic;
	}
}
