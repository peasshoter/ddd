using System;
using System.Collections.Generic;
using System.IO;
using AudioSynthesis.Bank.Patches;
using AudioSynthesis.Sf2;
using Il2CppDummyDll;

namespace AudioSynthesis.Bank
{
	// Token: 0x02000252 RID: 594
	[Token(Token = "0x2000252")]
	public class PatchBank
	{
		// Token: 0x06000DB1 RID: 3505 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DB1")]
		[Address(RVA = "0x1F5310", Offset = "0x1F4310", VA = "0x101F5310")]
		public static void AddCustomPatchType(string id, System.Type type)
		{
		}

		// Token: 0x06000DB2 RID: 3506 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DB2")]
		[Address(RVA = "0x1F5830", Offset = "0x1F4830", VA = "0x101F5830")]
		public static void ClearCustomPatchTypes()
		{
		}

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x06000DB3 RID: 3507 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170001A8")]
		public string Name
		{
			[Token(Token = "0x6000DB3")]
			[Address(RVA = "0x1C7EB0", Offset = "0x1C6EB0", VA = "0x101C7EB0")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x06000DB4 RID: 3508 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170001A9")]
		public string Comments
		{
			[Token(Token = "0x6000DB4")]
			[Address(RVA = "0x1F0110", Offset = "0x1EF110", VA = "0x101F0110")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000DB5 RID: 3509 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DB5")]
		[Address(RVA = "0x1F7EC0", Offset = "0x1F6EC0", VA = "0x101F7EC0")]
		public PatchBank()
		{
		}

		// Token: 0x06000DB6 RID: 3510 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DB6")]
		[Address(RVA = "0x1F7E00", Offset = "0x1F6E00", VA = "0x101F7E00")]
		public PatchBank(IResource bankFile)
		{
		}

		// Token: 0x06000DB7 RID: 3511 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DB7")]
		[Address(RVA = "0x1F5CD0", Offset = "0x1F4CD0", VA = "0x101F5CD0")]
		public void LoadBank(IResource bankFile)
		{
		}

		// Token: 0x06000DB8 RID: 3512 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000DB8")]
		[Address(RVA = "0x1F5A60", Offset = "0x1F4A60", VA = "0x101F5A60")]
		public int[] GetLoadedBanks()
		{
			return null;
		}

		// Token: 0x06000DB9 RID: 3513 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000DB9")]
		[Address(RVA = "0x1F59E0", Offset = "0x1F49E0", VA = "0x101F59E0")]
		public Patch[] GetBank(int bankNumber)
		{
			return null;
		}

		// Token: 0x06000DBA RID: 3514 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000DBA")]
		[Address(RVA = "0x1F5BF0", Offset = "0x1F4BF0", VA = "0x101F5BF0")]
		public Patch GetPatch(int bankNumber, int patchNumber)
		{
			return null;
		}

		// Token: 0x06000DBB RID: 3515 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000DBB")]
		[Address(RVA = "0x1F5B20", Offset = "0x1F4B20", VA = "0x101F5B20")]
		public Patch GetPatch(int bankNumber, string name)
		{
			return null;
		}

		// Token: 0x06000DBC RID: 3516 RVA: 0x00005148 File Offset: 0x00003348
		[Token(Token = "0x6000DBC")]
		[Address(RVA = "0x1F5C80", Offset = "0x1F4C80", VA = "0x101F5C80")]
		public bool IsBankLoaded(int bankNumber)
		{
			return default(bool);
		}

		// Token: 0x06000DBD RID: 3517 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DBD")]
		[Address(RVA = "0x1F5FA0", Offset = "0x1F4FA0", VA = "0x101F5FA0")]
		private void LoadMyBank(System.IO.Stream stream)
		{
		}

		// Token: 0x06000DBE RID: 3518 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DBE")]
		[Address(RVA = "0x1F6B30", Offset = "0x1F5B30", VA = "0x101F6B30")]
		private void LoadSf2(System.IO.Stream stream)
		{
		}

		// Token: 0x06000DBF RID: 3519 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000DBF")]
		[Address(RVA = "0x1F7630", Offset = "0x1F6630", VA = "0x101F7630")]
		private Sf2Region[][] ReadSf2Instruments(Instrument[] instruments)
		{
			return null;
		}

		// Token: 0x06000DC0 RID: 3520 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DC0")]
		[Address(RVA = "0x1F78D0", Offset = "0x1F68D0", VA = "0x101F78D0")]
		private void ReadSf2Region(Sf2Region region, Generator[] globals, Generator[] gens, bool isRelative)
		{
		}

		// Token: 0x06000DC1 RID: 3521 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DC1")]
		[Address(RVA = "0x1F5650", Offset = "0x1F4650", VA = "0x101F5650")]
		private void AssignPatchToBank(Patch patch, int bankNumber, int startRange, int endRange)
		{
		}

		// Token: 0x06000DC2 RID: 3522 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000DC2")]
		[Address(RVA = "0x1F7540", Offset = "0x1F6540", VA = "0x101F7540")]
		private static string ReadNextLine(System.IO.StreamReader reader)
		{
			return null;
		}

		// Token: 0x06000DC3 RID: 3523 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000DC3")]
		[Address(RVA = "0x1F5530", Offset = "0x1F4530", VA = "0x101F5530")]
		private static string AssertCorrectVersion(string header)
		{
			return null;
		}

		// Token: 0x04000D92 RID: 3474
		[Token(Token = "0x4000D92")]
		public const float BankVersion = 1f;

		// Token: 0x04000D93 RID: 3475
		[Token(Token = "0x4000D93")]
		public const int DrumBank = 128;

		// Token: 0x04000D94 RID: 3476
		[Token(Token = "0x4000D94")]
		public const int BankSize = 128;

		// Token: 0x04000D95 RID: 3477
		[Token(Token = "0x4000D95")]
		[FieldOffset(Offset = "0x0")]
		private static System.Collections.Generic.Dictionary<string, System.Type> patchTypes;

		// Token: 0x04000D96 RID: 3478
		[Token(Token = "0x4000D96")]
		[FieldOffset(Offset = "0x8")]
		private System.Collections.Generic.Dictionary<int, Patch[]> bank;

		// Token: 0x04000D97 RID: 3479
		[Token(Token = "0x4000D97")]
		[FieldOffset(Offset = "0xC")]
		private AssetManager assets;

		// Token: 0x04000D98 RID: 3480
		[Token(Token = "0x4000D98")]
		[FieldOffset(Offset = "0x10")]
		private string bankName;

		// Token: 0x04000D99 RID: 3481
		[Token(Token = "0x4000D99")]
		[FieldOffset(Offset = "0x14")]
		private string comment;
	}
}
