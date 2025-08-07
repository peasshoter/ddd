using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace Staff
{
	// Token: 0x02000289 RID: 649
	[Token(Token = "0x2000289")]
	public class StaffMain
	{
		// Token: 0x06000F39 RID: 3897 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F39")]
		[Address(RVA = "0x221670", Offset = "0x220670", VA = "0x10221670")]
		public StaffMain(StaffLogic logic)
		{
		}

		// Token: 0x06000F3A RID: 3898 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F3A")]
		[Address(RVA = "0x2201F0", Offset = "0x21F1F0", VA = "0x102201F0")]
		public void ReleaseData()
		{
		}

		// Token: 0x06000F3B RID: 3899 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F3B")]
		[Address(RVA = "0x21F960", Offset = "0x21E960", VA = "0x1021F960")]
		public void Init(SongFile dtx, StaffUI panel)
		{
		}

		// Token: 0x06000F3C RID: 3900 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F3C")]
		[Address(RVA = "0x21ED40", Offset = "0x21DD40", VA = "0x1021ED40")]
		private void CreateAllBar()
		{
		}

		// Token: 0x06000F3D RID: 3901 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F3D")]
		[Address(RVA = "0x21F290", Offset = "0x21E290", VA = "0x1021F290")]
		private void CreateOneBarNotes(int barNumber)
		{
		}

		// Token: 0x06000F3E RID: 3902 RVA: 0x00005BC8 File Offset: 0x00003DC8
		[Token(Token = "0x6000F3E")]
		[Address(RVA = "0x21F7A0", Offset = "0x21E7A0", VA = "0x1021F7A0")]
		private System.ValueTuple<float, bool> GetBarScale(int barNumber)
		{
			return default(System.ValueTuple<float, bool>);
		}

		// Token: 0x06000F3F RID: 3903 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F3F")]
		[Address(RVA = "0x21FC00", Offset = "0x21EC00", VA = "0x1021FC00")]
		private void OnClickBar(BarInfo barinfo)
		{
		}

		// Token: 0x06000F40 RID: 3904 RVA: 0x00005BE0 File Offset: 0x00003DE0
		[Token(Token = "0x6000F40")]
		[Address(RVA = "0x21F920", Offset = "0x21E920", VA = "0x1021F920")]
		public int GetFirstNoteOfBar()
		{
			return 0;
		}

		// Token: 0x06000F41 RID: 3905 RVA: 0x00005BF8 File Offset: 0x00003DF8
		[Token(Token = "0x6000F41")]
		[Address(RVA = "0x21F940", Offset = "0x21E940", VA = "0x1021F940")]
		public int GetLastNodeOfBar()
		{
			return 0;
		}

		// Token: 0x06000F42 RID: 3906 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000F42")]
		[Address(RVA = "0x21F900", Offset = "0x21E900", VA = "0x1021F900")]
		public System.Collections.Generic.List<Click> GetClickList()
		{
			return null;
		}

		// Token: 0x06000F43 RID: 3907 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F43")]
		[Address(RVA = "0x21F650", Offset = "0x21E650", VA = "0x1021F650")]
		public void DestroyBars()
		{
		}

		// Token: 0x06000F44 RID: 3908 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F44")]
		[Address(RVA = "0x21FE00", Offset = "0x21EE00", VA = "0x1021FE00")]
		public void OnPageUp()
		{
		}

		// Token: 0x06000F45 RID: 3909 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F45")]
		[Address(RVA = "0x21FC60", Offset = "0x21EC60", VA = "0x1021FC60")]
		public void OnPageDown()
		{
		}

		// Token: 0x06000F46 RID: 3910 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F46")]
		[Address(RVA = "0x221240", Offset = "0x220240", VA = "0x10221240")]
		public void SetSymbolPos(StaffData sdata, int barNumber)
		{
		}

		// Token: 0x06000F47 RID: 3911 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F47")]
		[Address(RVA = "0x220730", Offset = "0x21F730", VA = "0x10220730")]
		public void SetNodeWidth(System.Collections.Generic.List<System.Collections.Generic.List<CNote>> perBarClips, float curBarWidth)
		{
		}

		// Token: 0x06000F48 RID: 3912 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F48")]
		[Address(RVA = "0x220FF0", Offset = "0x21FFF0", VA = "0x10220FF0")]
		public void SetScrollView()
		{
		}

		// Token: 0x06000F49 RID: 3913 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F49")]
		[Address(RVA = "0x21FF40", Offset = "0x21EF40", VA = "0x1021FF40")]
		public void OnScrollRectChanged()
		{
		}

		// Token: 0x06000F4A RID: 3914 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F4A")]
		[Address(RVA = "0x220470", Offset = "0x21F470", VA = "0x10220470")]
		private void SetBarObjectActive(int minline, int maxline)
		{
		}

		// Token: 0x06000F4B RID: 3915 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F4B")]
		[Address(RVA = "0x2205D0", Offset = "0x21F5D0", VA = "0x102205D0")]
		public void SetBarObjectActive(int line)
		{
		}

		// Token: 0x04000EFD RID: 3837
		[Token(Token = "0x4000EFD")]
		[FieldOffset(Offset = "0x8")]
		private StaffUI m_Panel;

		// Token: 0x04000EFE RID: 3838
		[Token(Token = "0x4000EFE")]
		[FieldOffset(Offset = "0xC")]
		private StaffLogic m_Logic;

		// Token: 0x04000EFF RID: 3839
		[Token(Token = "0x4000EFF")]
		[FieldOffset(Offset = "0x10")]
		private StaffData s_Data;

		// Token: 0x04000F00 RID: 3840
		[Token(Token = "0x4000F00")]
		[FieldOffset(Offset = "0x14")]
		private int beatNumber;

		// Token: 0x04000F01 RID: 3841
		[Token(Token = "0x4000F01")]
		[FieldOffset(Offset = "0x18")]
		private System.Collections.Generic.List<System.Collections.Generic.List<BarInfo>> m_BarInfoPerLine;

		// Token: 0x04000F02 RID: 3842
		[Token(Token = "0x4000F02")]
		[FieldOffset(Offset = "0x1C")]
		public System.Collections.Generic.List<BarInfo> m_BarInfoList;

		// Token: 0x04000F03 RID: 3843
		[Token(Token = "0x4000F03")]
		[FieldOffset(Offset = "0x20")]
		public System.Collections.Generic.Dictionary<BarInfo, System.Collections.Generic.List<CNote>> m_NoteInfoDic;

		// Token: 0x04000F04 RID: 3844
		[Token(Token = "0x4000F04")]
		[FieldOffset(Offset = "0x24")]
		public System.Collections.Generic.Dictionary<BarInfo, System.Collections.Generic.Dictionary<int, System.Collections.Generic.List<RedNote>>> m_RedNoteInfoDic;

		// Token: 0x04000F05 RID: 3845
		[Token(Token = "0x4000F05")]
		[FieldOffset(Offset = "0x28")]
		private int curTopLine;

		// Token: 0x04000F06 RID: 3846
		[Token(Token = "0x4000F06")]
		[FieldOffset(Offset = "0x2C")]
		private int curDownLine;

		// Token: 0x04000F07 RID: 3847
		[Token(Token = "0x4000F07")]
		[FieldOffset(Offset = "0x30")]
		private int lineIndex_1;

		// Token: 0x04000F08 RID: 3848
		[Token(Token = "0x4000F08")]
		[FieldOffset(Offset = "0x34")]
		private int lineIndex_2;

		// Token: 0x04000F09 RID: 3849
		[Token(Token = "0x4000F09")]
		[FieldOffset(Offset = "0x38")]
		public int maxLine;

		// Token: 0x04000F0A RID: 3850
		[Token(Token = "0x4000F0A")]
		[FieldOffset(Offset = "0x3C")]
		public int curLine;

		// Token: 0x04000F0B RID: 3851
		[Token(Token = "0x4000F0B")]
		[FieldOffset(Offset = "0x40")]
		private readonly int[][] changePageByLine;
	}
}
