using System;
using System.Collections.Generic;
using System.Text;
using Il2CppDummyDll;

namespace DTXLite
{
	// Token: 0x020002B9 RID: 697
	[Token(Token = "0x20002B9")]
	public class DTXLoader
	{
		// Token: 0x06001126 RID: 4390 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001126")]
		[Address(RVA = "0x226000", Offset = "0x225000", VA = "0x10226000")]
		public DTXLoader()
		{
		}

		// Token: 0x06001127 RID: 4391 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001127")]
		[Address(RVA = "0x2228D0", Offset = "0x2218D0", VA = "0x102228D0")]
		public void LoadAll(string strAllStrings, double dbPlaySpeed, int nBgmAdjust)
		{
		}

		// Token: 0x06001128 RID: 4392 RVA: 0x00006A98 File Offset: 0x00004C98
		[Token(Token = "0x6001128")]
		[Address(RVA = "0x2258D0", Offset = "0x2248D0", VA = "0x102258D0")]
		private bool Load_RemoveOrderText(ref System.CharEnumerator ce, ref System.Text.StringBuilder sbText)
		{
			return default(bool);
		}

		// Token: 0x06001129 RID: 4393 RVA: 0x00006AB0 File Offset: 0x00004CB0
		[Token(Token = "0x6001129")]
		[Address(RVA = "0x2256D0", Offset = "0x2246D0", VA = "0x102256D0")]
		private bool Load_IgnoreComment(ref System.CharEnumerator ce)
		{
			return default(bool);
		}

		// Token: 0x0600112A RID: 4394 RVA: 0x00006AC8 File Offset: 0x00004CC8
		[Token(Token = "0x600112A")]
		[Address(RVA = "0x225820", Offset = "0x224820", VA = "0x10225820")]
		private bool Load_RemoveCommentText(ref System.CharEnumerator ce, ref System.Text.StringBuilder sbText)
		{
			return default(bool);
		}

		// Token: 0x0600112B RID: 4395 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600112B")]
		[Address(RVA = "0x2257A0", Offset = "0x2247A0", VA = "0x102257A0")]
		private void Load_ParaCheck(string strOrderName, ref string strOrder, ref string strPara)
		{
		}

		// Token: 0x0600112C RID: 4396 RVA: 0x00006AE0 File Offset: 0x00004CE0
		[Token(Token = "0x600112C")]
		[Address(RVA = "0x225A00", Offset = "0x224A00", VA = "0x10225A00")]
		private bool Load_RemoveParaText(ref System.CharEnumerator ce, ref System.Text.StringBuilder sbText)
		{
			return default(bool);
		}

		// Token: 0x0600112D RID: 4397 RVA: 0x00006AF8 File Offset: 0x00004CF8
		[Token(Token = "0x600112D")]
		[Address(RVA = "0x225720", Offset = "0x224720", VA = "0x10225720")]
		private bool Load_IgnoreSpace(ref System.CharEnumerator ce)
		{
			return default(bool);
		}

		// Token: 0x0600112E RID: 4398 RVA: 0x00006B10 File Offset: 0x00004D10
		[Token(Token = "0x600112E")]
		[Address(RVA = "0x225AA0", Offset = "0x224AA0", VA = "0x10225AA0")]
		private bool Load_SkipEmpty(ref System.CharEnumerator ce)
		{
			return default(bool);
		}

		// Token: 0x0600112F RID: 4399 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600112F")]
		[Address(RVA = "0x224E40", Offset = "0x223E40", VA = "0x10224E40")]
		private void LoadLineAnalyze(ref System.Text.StringBuilder sbOrder, ref System.Text.StringBuilder sbPara, ref System.Text.StringBuilder sbComment)
		{
		}

		// Token: 0x06001130 RID: 4400 RVA: 0x00006B28 File Offset: 0x00004D28
		[Token(Token = "0x6001130")]
		[Address(RVA = "0x2237E0", Offset = "0x2227E0", VA = "0x102237E0")]
		private bool LoadLineAnalyze_AVI_VIDEO(string strOrder, string strPara, string strComment)
		{
			return default(bool);
		}

		// Token: 0x06001131 RID: 4401 RVA: 0x00006B40 File Offset: 0x00004D40
		[Token(Token = "0x6001131")]
		[Address(RVA = "0x2239A0", Offset = "0x2229A0", VA = "0x102239A0")]
		private bool LoadLineAnalyze_BMP(string strOrder, string strPara, string strComment)
		{
			return default(bool);
		}

		// Token: 0x06001132 RID: 4402 RVA: 0x00006B58 File Offset: 0x00004D58
		[Token(Token = "0x6001132")]
		[Address(RVA = "0x223B20", Offset = "0x222B20", VA = "0x10223B20")]
		private bool LoadLineAnalyze_BPM_BPMzz(string strOrder, string strPara, string strComment)
		{
			return default(bool);
		}

		// Token: 0x06001133 RID: 4403 RVA: 0x00006B70 File Offset: 0x00004D70
		[Token(Token = "0x6001133")]
		[Address(RVA = "0x224AF0", Offset = "0x223AF0", VA = "0x10224AF0")]
		private bool LoadLineAnalyze_WAV(string strOrder, string strPara, string strComment)
		{
			return default(bool);
		}

		// Token: 0x06001134 RID: 4404 RVA: 0x00006B88 File Offset: 0x00004D88
		[Token(Token = "0x6001134")]
		[Address(RVA = "0x224590", Offset = "0x223590", VA = "0x10224590")]
		private bool LoadLineAnalyze_WAVPAN_PAN(string strOrder, string strPara, string strComment)
		{
			return default(bool);
		}

		// Token: 0x06001135 RID: 4405 RVA: 0x00006BA0 File Offset: 0x00004DA0
		[Token(Token = "0x6001135")]
		[Address(RVA = "0x224840", Offset = "0x223840", VA = "0x10224840")]
		private bool LoadLineAnalyze_WAVVOL_VOLUME(string strOrder, string strPara, string strComment)
		{
			return default(bool);
		}

		// Token: 0x06001136 RID: 4406 RVA: 0x00006BB8 File Offset: 0x00004DB8
		[Token(Token = "0x6001136")]
		[Address(RVA = "0x2243F0", Offset = "0x2233F0", VA = "0x102243F0")]
		private bool LoadLineAnalyze_NoteType(string strOrder, string strPara, string strComment)
		{
			return default(bool);
		}

		// Token: 0x06001137 RID: 4407 RVA: 0x00006BD0 File Offset: 0x00004DD0
		[Token(Token = "0x6001137")]
		[Address(RVA = "0x2244C0", Offset = "0x2234C0", VA = "0x102244C0")]
		private bool LoadLineAnalyze_Technique(string strOrder, string strPara, string strComment)
		{
			return default(bool);
		}

		// Token: 0x06001138 RID: 4408 RVA: 0x00006BE8 File Offset: 0x00004DE8
		[Token(Token = "0x6001138")]
		[Address(RVA = "0x224320", Offset = "0x223320", VA = "0x10224320")]
		private bool LoadLineAnalyze_Handedness(string strOrder, string strPara, string strComment)
		{
			return default(bool);
		}

		// Token: 0x06001139 RID: 4409 RVA: 0x00006C00 File Offset: 0x00004E00
		[Token(Token = "0x6001139")]
		[Address(RVA = "0x223E00", Offset = "0x222E00", VA = "0x10223E00")]
		private bool LoadLineAnalyze_Chip(string strOrder, string strPara, string strComment)
		{
			return default(bool);
		}

		// Token: 0x0600113A RID: 4410 RVA: 0x00006C18 File Offset: 0x00004E18
		[Token(Token = "0x600113A")]
		[Address(RVA = "0x225C80", Offset = "0x224C80", VA = "0x10225C80")]
		private bool TryParse(string s, out double result)
		{
			return default(bool);
		}

		// Token: 0x0600113B RID: 4411 RVA: 0x00006C30 File Offset: 0x00004E30
		[Token(Token = "0x600113B")]
		[Address(RVA = "0x2227D0", Offset = "0x2217D0", VA = "0x102227D0")]
		public static int BarNumber3CharToInt(string strNum)
		{
			return 0;
		}

		// Token: 0x0600113C RID: 4412 RVA: 0x00006C48 File Offset: 0x00004E48
		[Token(Token = "0x600113C")]
		[Address(RVA = "0x225EA0", Offset = "0x224EA0", VA = "0x10225EA0")]
		public static int TwoChar16ToInt(string strNum)
		{
			return 0;
		}

		// Token: 0x0600113D RID: 4413 RVA: 0x00006C60 File Offset: 0x00004E60
		[Token(Token = "0x600113D")]
		[Address(RVA = "0x225F50", Offset = "0x224F50", VA = "0x10225F50")]
		public static int TwoChar36ToInt(string strNum)
		{
			return 0;
		}

		// Token: 0x0600113E RID: 4414 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600113E")]
		[Address(RVA = "0x225B90", Offset = "0x224B90", VA = "0x10225B90")]
		public static string ToZZ(int n)
		{
			return null;
		}

		// Token: 0x0600113F RID: 4415 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600113F")]
		[Address(RVA = "0x225AF0", Offset = "0x224AF0", VA = "0x10225AF0")]
		public void Load(string fullPath, int nBgmAdjust)
		{
		}

		// Token: 0x040010B6 RID: 4278
		[Token(Token = "0x40010B6")]
		[FieldOffset(Offset = "0x8")]
		private bool isDtx2020Format;

		// Token: 0x040010B7 RID: 4279
		[Token(Token = "0x40010B7")]
		[FieldOffset(Offset = "0xC")]
		public System.Collections.Generic.List<CChip> listChip;

		// Token: 0x040010B8 RID: 4280
		[Token(Token = "0x40010B8")]
		[FieldOffset(Offset = "0x10")]
		public System.Collections.Generic.Dictionary<int, System.Collections.Generic.List<CChip>> listChipOfPosition;

		// Token: 0x040010B9 RID: 4281
		[Token(Token = "0x40010B9")]
		[FieldOffset(Offset = "0x14")]
		public System.Collections.Generic.Dictionary<int, DTXLoader.CAVIBase> listAVI;

		// Token: 0x040010BA RID: 4282
		[Token(Token = "0x40010BA")]
		[FieldOffset(Offset = "0x18")]
		public System.Collections.Generic.Dictionary<int, DTXLoader.CBMPbase> listBMP;

		// Token: 0x040010BB RID: 4283
		[Token(Token = "0x40010BB")]
		[FieldOffset(Offset = "0x1C")]
		public System.Collections.Generic.Dictionary<int, DTXLoader.CBPM> listBPM;

		// Token: 0x040010BC RID: 4284
		[Token(Token = "0x40010BC")]
		[FieldOffset(Offset = "0x20")]
		public System.Collections.Generic.Dictionary<int, DTXLoader.CWAVBase> listWAV;

		// Token: 0x040010BD RID: 4285
		[Token(Token = "0x40010BD")]
		[FieldOffset(Offset = "0x24")]
		public string Title;

		// Token: 0x040010BE RID: 4286
		[Token(Token = "0x40010BE")]
		[FieldOffset(Offset = "0x28")]
		public string Artist;

		// Token: 0x040010BF RID: 4287
		[Token(Token = "0x40010BF")]
		[FieldOffset(Offset = "0x2C")]
		public string Comment;

		// Token: 0x040010C0 RID: 4288
		[Token(Token = "0x40010C0")]
		[FieldOffset(Offset = "0x30")]
		public string Genre;

		// Token: 0x040010C1 RID: 4289
		[Token(Token = "0x40010C1")]
		[FieldOffset(Offset = "0x34")]
		public string strFileName;

		// Token: 0x040010C2 RID: 4290
		[Token(Token = "0x40010C2")]
		[FieldOffset(Offset = "0x38")]
		public string strFullPath;

		// Token: 0x040010C3 RID: 4291
		[Token(Token = "0x40010C3")]
		[FieldOffset(Offset = "0x3C")]
		public string PreImage;

		// Token: 0x040010C4 RID: 4292
		[Token(Token = "0x40010C4")]
		[FieldOffset(Offset = "0x40")]
		public string PreMovie;

		// Token: 0x040010C5 RID: 4293
		[Token(Token = "0x40010C5")]
		[FieldOffset(Offset = "0x44")]
		public string Preview;

		// Token: 0x040010C6 RID: 4294
		[Token(Token = "0x40010C6")]
		[FieldOffset(Offset = "0x48")]
		public string SOUND_FULLCOMBO;

		// Token: 0x040010C7 RID: 4295
		[Token(Token = "0x40010C7")]
		[FieldOffset(Offset = "0x4C")]
		public string SOUND_STAGEFAILED;

		// Token: 0x040010C8 RID: 4296
		[Token(Token = "0x40010C8")]
		[FieldOffset(Offset = "0x50")]
		public double BPM;

		// Token: 0x040010C9 RID: 4297
		[Token(Token = "0x40010C9")]
		[FieldOffset(Offset = "0x58")]
		public double BASEBPM;

		// Token: 0x040010CA RID: 4298
		[Token(Token = "0x40010CA")]
		[FieldOffset(Offset = "0x60")]
		public int VisibleChipNum;

		// Token: 0x040010CB RID: 4299
		[Token(Token = "0x40010CB")]
		[FieldOffset(Offset = "0x64")]
		public int Level;

		// Token: 0x040010CC RID: 4300
		[Token(Token = "0x40010CC")]
		[FieldOffset(Offset = "0x68")]
		public bool IsLoadHeadOnly;

		// Token: 0x040010CD RID: 4301
		[Token(Token = "0x40010CD")]
		[FieldOffset(Offset = "0x70")]
		public double dbPlaySpeed;

		// Token: 0x040010CE RID: 4302
		[Token(Token = "0x40010CE")]
		[FieldOffset(Offset = "0x78")]
		private int[] nTableBPM;

		// Token: 0x040010CF RID: 4303
		[Token(Token = "0x40010CF")]
		[FieldOffset(Offset = "0x7C")]
		private int[] nTablePAN;

		// Token: 0x040010D0 RID: 4304
		[Token(Token = "0x40010D0")]
		[FieldOffset(Offset = "0x80")]
		private int[] nTableVOL;

		// Token: 0x040010D1 RID: 4305
		[Token(Token = "0x40010D1")]
		[FieldOffset(Offset = "0x84")]
		private int[] nTableWAV;

		// Token: 0x040010D2 RID: 4306
		[Token(Token = "0x40010D2")]
		[FieldOffset(Offset = "0x88")]
		private int[] nTableNoteType;

		// Token: 0x040010D3 RID: 4307
		[Token(Token = "0x40010D3")]
		[FieldOffset(Offset = "0x8C")]
		private int[] nTableTechnique;

		// Token: 0x040010D4 RID: 4308
		[Token(Token = "0x40010D4")]
		[FieldOffset(Offset = "0x90")]
		private int[] nTableHandedness;

		// Token: 0x040010D5 RID: 4309
		[Token(Token = "0x40010D5")]
		[FieldOffset(Offset = "0x94")]
		private int bpmCount;

		// Token: 0x040010D6 RID: 4310
		[Token(Token = "0x40010D6")]
		[FieldOffset(Offset = "0x98")]
		private int wavCount;

		// Token: 0x040010D7 RID: 4311
		[Token(Token = "0x40010D7")]
		[FieldOffset(Offset = "0x9C")]
		private int CurrentLineCount;

		// Token: 0x040010D8 RID: 4312
		[Token(Token = "0x40010D8")]
		public const string str16Text = "0123456789ABCDEFabcdef";

		// Token: 0x040010D9 RID: 4313
		[Token(Token = "0x40010D9")]
		public const string str36Text = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";

		// Token: 0x020002BA RID: 698
		[Token(Token = "0x20002BA")]
		public class CBMPbase
		{
			// Token: 0x06001140 RID: 4416 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001140")]
			[Address(RVA = "0x222050", Offset = "0x221050", VA = "0x10222050")]
			public CBMPbase(int number, string filename, string comment, bool penetrateBlack)
			{
			}

			// Token: 0x040010DA RID: 4314
			[Token(Token = "0x40010DA")]
			[FieldOffset(Offset = "0x8")]
			public bool bUse;

			// Token: 0x040010DB RID: 4315
			[Token(Token = "0x40010DB")]
			[FieldOffset(Offset = "0xC")]
			public int nNumber;

			// Token: 0x040010DC RID: 4316
			[Token(Token = "0x40010DC")]
			[FieldOffset(Offset = "0x10")]
			public string strComment;

			// Token: 0x040010DD RID: 4317
			[Token(Token = "0x40010DD")]
			[FieldOffset(Offset = "0x14")]
			public string strFileName;

			// Token: 0x040010DE RID: 4318
			[Token(Token = "0x40010DE")]
			[FieldOffset(Offset = "0x18")]
			public bool bPenetrateBlack;
		}

		// Token: 0x020002BB RID: 699
		[Token(Token = "0x20002BB")]
		public class CAVIBase
		{
			// Token: 0x06001141 RID: 4417 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001141")]
			[Address(RVA = "0x221FE0", Offset = "0x220FE0", VA = "0x10221FE0")]
			public CAVIBase(int number, string filename, string comment, double playSpeed = 1.0)
			{
			}

			// Token: 0x040010DF RID: 4319
			[Token(Token = "0x40010DF")]
			[FieldOffset(Offset = "0x8")]
			public int nNumber;

			// Token: 0x040010E0 RID: 4320
			[Token(Token = "0x40010E0")]
			[FieldOffset(Offset = "0xC")]
			public string strComment;

			// Token: 0x040010E1 RID: 4321
			[Token(Token = "0x40010E1")]
			[FieldOffset(Offset = "0x10")]
			public string strFileName;

			// Token: 0x040010E2 RID: 4322
			[Token(Token = "0x40010E2")]
			[FieldOffset(Offset = "0x18")]
			public double dbPlaySpeed;
		}

		// Token: 0x020002BC RID: 700
		[Token(Token = "0x20002BC")]
		public class CBPM
		{
			// Token: 0x06001142 RID: 4418 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001142")]
			[Address(RVA = "0x1BFE80", Offset = "0x1BEE80", VA = "0x101BFE80")]
			public CBPM()
			{
			}

			// Token: 0x040010E3 RID: 4323
			[Token(Token = "0x40010E3")]
			[FieldOffset(Offset = "0x8")]
			public double dbBPM;

			// Token: 0x040010E4 RID: 4324
			[Token(Token = "0x40010E4")]
			[FieldOffset(Offset = "0x10")]
			public int nNumber_Internal;

			// Token: 0x040010E5 RID: 4325
			[Token(Token = "0x40010E5")]
			[FieldOffset(Offset = "0x14")]
			public int nNumber;
		}

		// Token: 0x020002BD RID: 701
		[Token(Token = "0x20002BD")]
		public class CWAVBase
		{
			// Token: 0x06001143 RID: 4419 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001143")]
			[Address(RVA = "0x222760", Offset = "0x221760", VA = "0x10222760")]
			public CWAVBase(int inner, int zz, int position, int volume, string fileName, string comment)
			{
			}

			// Token: 0x040010E6 RID: 4326
			[Token(Token = "0x40010E6")]
			[FieldOffset(Offset = "0x8")]
			public int nNumber_Internal;

			// Token: 0x040010E7 RID: 4327
			[Token(Token = "0x40010E7")]
			[FieldOffset(Offset = "0xC")]
			public int nNumber;

			// Token: 0x040010E8 RID: 4328
			[Token(Token = "0x40010E8")]
			[FieldOffset(Offset = "0x10")]
			public int nPosition;

			// Token: 0x040010E9 RID: 4329
			[Token(Token = "0x40010E9")]
			[FieldOffset(Offset = "0x14")]
			public int nVolume;

			// Token: 0x040010EA RID: 4330
			[Token(Token = "0x40010EA")]
			[FieldOffset(Offset = "0x18")]
			public string strFileName;

			// Token: 0x040010EB RID: 4331
			[Token(Token = "0x40010EB")]
			[FieldOffset(Offset = "0x1C")]
			public string strComment;

			// Token: 0x040010EC RID: 4332
			[Token(Token = "0x40010EC")]
			[FieldOffset(Offset = "0x20")]
			public bool bIsDrumsSound;

			// Token: 0x040010ED RID: 4333
			[Token(Token = "0x40010ED")]
			[FieldOffset(Offset = "0x21")]
			public bool bIsBGMSound;
		}
	}
}
