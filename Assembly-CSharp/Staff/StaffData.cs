using System;
using System.Collections.Generic;
using DTXLite;
using Il2CppDummyDll;

namespace Staff
{
	// Token: 0x02000282 RID: 642
	[Token(Token = "0x2000282")]
	public class StaffData
	{
		// Token: 0x06000EF9 RID: 3833 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EF9")]
		[Address(RVA = "0x216DE0", Offset = "0x215DE0", VA = "0x10216DE0")]
		public void ReleaseData()
		{
		}

		// Token: 0x06000EFA RID: 3834 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EFA")]
		[Address(RVA = "0x216190", Offset = "0x215190", VA = "0x10216190")]
		public void InitClip(System.Collections.Generic.List<CChip> clipList)
		{
		}

		// Token: 0x06000EFB RID: 3835 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EFB")]
		[Address(RVA = "0x218CF0", Offset = "0x217CF0", VA = "0x10218CF0")]
		private void SpanOfBeat(int beatNum, ref int lastnode, CNote noteinfo, ref System.Collections.Generic.Dictionary<int, System.Collections.Generic.List<CNote>> tailInfos, ref System.Collections.Generic.List<int> beatNumList)
		{
		}

		// Token: 0x06000EFC RID: 3836 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EFC")]
		[Address(RVA = "0x2174C0", Offset = "0x2164C0", VA = "0x102174C0")]
		private void SetLinkGroupOfBeat()
		{
		}

		// Token: 0x06000EFD RID: 3837 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EFD")]
		[Address(RVA = "0x215C00", Offset = "0x214C00", VA = "0x10215C00")]
		private void ChangePrefabNameOfStemDir(CNote note)
		{
		}

		// Token: 0x06000EFE RID: 3838 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EFE")]
		[Address(RVA = "0x218420", Offset = "0x217420", VA = "0x10218420")]
		private void SetTailInfo(System.Collections.Generic.Dictionary<int, System.Collections.Generic.List<CNote>> tailInfos)
		{
		}

		// Token: 0x06000EFF RID: 3839 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EFF")]
		[Address(RVA = "0x216EE0", Offset = "0x215EE0", VA = "0x10216EE0")]
		private void SetEmoticon(System.Collections.Generic.Dictionary<int, System.Collections.Generic.List<CNote>> notesOfBeat, System.Collections.Generic.Dictionary<int, System.Collections.Generic.List<CNote>> tailInfos)
		{
		}

		// Token: 0x06000F00 RID: 3840 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F00")]
		[Address(RVA = "0x217FF0", Offset = "0x216FF0", VA = "0x10217FF0")]
		private void SetNoteMarkHeight(System.Collections.Generic.Dictionary<int, System.Collections.Generic.List<CNote>> notesOfPlayTime)
		{
		}

		// Token: 0x06000F01 RID: 3841 RVA: 0x000058C8 File Offset: 0x00003AC8
		[Token(Token = "0x6000F01")]
		[Address(RVA = "0x215E20", Offset = "0x214E20", VA = "0x10215E20")]
		private int GetBeatNumber(CNote note)
		{
			return 0;
		}

		// Token: 0x06000F02 RID: 3842 RVA: 0x000058E0 File Offset: 0x00003AE0
		[Token(Token = "0x6000F02")]
		[Address(RVA = "0x215E00", Offset = "0x214E00", VA = "0x10215E00")]
		private int GetBeatNumber(CChip chip)
		{
			return 0;
		}

		// Token: 0x06000F03 RID: 3843 RVA: 0x000058F8 File Offset: 0x00003AF8
		[Token(Token = "0x6000F03")]
		[Address(RVA = "0x216030", Offset = "0x215030", VA = "0x10216030")]
		private int GetPosYByEchannel(EChannel echannel)
		{
			return 0;
		}

		// Token: 0x06000F04 RID: 3844 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000F04")]
		[Address(RVA = "0x215E40", Offset = "0x214E40", VA = "0x10215E40")]
		private string GetNameByEchannel(EChannel echannel)
		{
			return null;
		}

		// Token: 0x06000F05 RID: 3845 RVA: 0x00005910 File Offset: 0x00003B10
		[Token(Token = "0x6000F05")]
		[Address(RVA = "0x2160E0", Offset = "0x2150E0", VA = "0x102160E0")]
		private int GetWeightByEchannel(EChannel echannel, int type = 0)
		{
			return 0;
		}

		// Token: 0x06000F06 RID: 3846 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000F06")]
		[Address(RVA = "0x215F40", Offset = "0x214F40", VA = "0x10215F40")]
		private string GetNotePrefabName(EChannel channel, EDuration duration, int softOrHeavy)
		{
			return null;
		}

		// Token: 0x06000F07 RID: 3847 RVA: 0x00005928 File Offset: 0x00003B28
		[Token(Token = "0x6000F07")]
		[Address(RVA = "0x215DA0", Offset = "0x214DA0", VA = "0x10215DA0")]
		public int GetBeatByNumber(int beatnum)
		{
			return 0;
		}

		// Token: 0x06000F08 RID: 3848 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F08")]
		[Address(RVA = "0x219290", Offset = "0x218290", VA = "0x10219290")]
		public StaffData()
		{
		}

		// Token: 0x04000EBF RID: 3775
		[Token(Token = "0x4000EBF")]
		[FieldOffset(Offset = "0x8")]
		public System.Collections.Generic.List<System.Collections.Generic.List<CNote>> barNotes;

		// Token: 0x04000EC0 RID: 3776
		[Token(Token = "0x4000EC0")]
		[FieldOffset(Offset = "0xC")]
		public System.Collections.Generic.List<Click> clickList;

		// Token: 0x04000EC1 RID: 3777
		[Token(Token = "0x4000EC1")]
		[FieldOffset(Offset = "0x10")]
		public System.Collections.Generic.Dictionary<int, System.Collections.Generic.List<EChannel>> m_EChannelOfPlayTime;

		// Token: 0x04000EC2 RID: 3778
		[Token(Token = "0x4000EC2")]
		[FieldOffset(Offset = "0x14")]
		public System.Collections.Generic.Dictionary<int, System.Collections.Generic.List<CChip>> m_ChipFromBarNumber;

		// Token: 0x04000EC3 RID: 3779
		[Token(Token = "0x4000EC3")]
		[FieldOffset(Offset = "0x18")]
		public System.Collections.Generic.Dictionary<int, System.Collections.Generic.List<CNote>> m_NotesOfPlayTime;

		// Token: 0x04000EC4 RID: 3780
		[Token(Token = "0x4000EC4")]
		[FieldOffset(Offset = "0x1C")]
		public System.Collections.Generic.Dictionary<int, System.Collections.Generic.List<CNote>> m_NotesOfBeat;

		// Token: 0x04000EC5 RID: 3781
		[Token(Token = "0x4000EC5")]
		[FieldOffset(Offset = "0x0")]
		public static int m_FristBarLen_ms;

		// Token: 0x04000EC6 RID: 3782
		[Token(Token = "0x4000EC6")]
		[FieldOffset(Offset = "0x4")]
		public static System.Collections.Generic.Dictionary<int, int> m_BarStartTime_ms;

		// Token: 0x04000EC7 RID: 3783
		[Token(Token = "0x4000EC7")]
		[FieldOffset(Offset = "0x20")]
		public int lastBarNumber;

		// Token: 0x04000EC8 RID: 3784
		[Token(Token = "0x4000EC8")]
		[FieldOffset(Offset = "0x24")]
		public int firstNoteOfBar;
	}
}
