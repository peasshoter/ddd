using System;
using System.IO;
using System.Text;
using Il2CppDummyDll;

namespace LitJson
{
	// Token: 0x020002A5 RID: 677
	[Token(Token = "0x20002A5")]
	internal class Lexer
	{
		// Token: 0x1700023A RID: 570
		// (get) Token: 0x060010A9 RID: 4265 RVA: 0x00006348 File Offset: 0x00004548
		// (set) Token: 0x060010AA RID: 4266 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700023A")]
		public bool AllowComments
		{
			[Token(Token = "0x60010A9")]
			[Address(RVA = "0x1C1390", Offset = "0x1C0390", VA = "0x101C1390")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60010AA")]
			[Address(RVA = "0x1C13A0", Offset = "0x1C03A0", VA = "0x101C13A0")]
			set
			{
			}
		}

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x060010AB RID: 4267 RVA: 0x00006360 File Offset: 0x00004560
		// (set) Token: 0x060010AC RID: 4268 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700023B")]
		public bool AllowSingleQuotedStrings
		{
			[Token(Token = "0x60010AB")]
			[Address(RVA = "0x22BB50", Offset = "0x22AB50", VA = "0x1022BB50")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60010AC")]
			[Address(RVA = "0x22BB70", Offset = "0x22AB70", VA = "0x1022BB70")]
			set
			{
			}
		}

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x060010AD RID: 4269 RVA: 0x00006378 File Offset: 0x00004578
		[Token(Token = "0x1700023C")]
		public bool EndOfInput
		{
			[Token(Token = "0x60010AD")]
			[Address(RVA = "0x22BB60", Offset = "0x22AB60", VA = "0x1022BB60")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x060010AE RID: 4270 RVA: 0x00006390 File Offset: 0x00004590
		[Token(Token = "0x1700023D")]
		public int Token
		{
			[Token(Token = "0x60010AE")]
			[Address(RVA = "0x1FBBD0", Offset = "0x1FABD0", VA = "0x101FBBD0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x060010AF RID: 4271 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700023E")]
		public string StringValue
		{
			[Token(Token = "0x60010AF")]
			[Address(RVA = "0x1F13A0", Offset = "0x1F03A0", VA = "0x101F13A0")]
			get
			{
				return null;
			}
		}

		// Token: 0x060010B1 RID: 4273 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60010B1")]
		[Address(RVA = "0x22BAA0", Offset = "0x22AAA0", VA = "0x1022BAA0")]
		public Lexer(System.IO.TextReader reader)
		{
		}

		// Token: 0x060010B2 RID: 4274 RVA: 0x000063A8 File Offset: 0x000045A8
		[Token(Token = "0x60010B2")]
		[Address(RVA = "0x229630", Offset = "0x228630", VA = "0x10229630")]
		private static int HexValue(int digit)
		{
			return 0;
		}

		// Token: 0x060010B3 RID: 4275 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60010B3")]
		[Address(RVA = "0x229890", Offset = "0x228890", VA = "0x10229890")]
		private static void PopulateFsmTables(out Lexer.StateHandler[] fsm_handler_table, out int[] fsm_return_table)
		{
		}

		// Token: 0x060010B4 RID: 4276 RVA: 0x000063C0 File Offset: 0x000045C0
		[Token(Token = "0x60010B4")]
		[Address(RVA = "0x22A3E0", Offset = "0x2293E0", VA = "0x1022A3E0")]
		private static char ProcessEscChar(int esc_char)
		{
			return '\0';
		}

		// Token: 0x060010B5 RID: 4277 RVA: 0x000063D8 File Offset: 0x000045D8
		[Token(Token = "0x60010B5")]
		[Address(RVA = "0x22A960", Offset = "0x229960", VA = "0x1022A960")]
		private static bool State1(FsmContext ctx)
		{
			return default(bool);
		}

		// Token: 0x060010B6 RID: 4278 RVA: 0x000063F0 File Offset: 0x000045F0
		[Token(Token = "0x60010B6")]
		[Address(RVA = "0x22B320", Offset = "0x22A320", VA = "0x1022B320")]
		private static bool State2(FsmContext ctx)
		{
			return default(bool);
		}

		// Token: 0x060010B7 RID: 4279 RVA: 0x00006408 File Offset: 0x00004608
		[Token(Token = "0x60010B7")]
		[Address(RVA = "0x22B3F0", Offset = "0x22A3F0", VA = "0x1022B3F0")]
		private static bool State3(FsmContext ctx)
		{
			return default(bool);
		}

		// Token: 0x060010B8 RID: 4280 RVA: 0x00006420 File Offset: 0x00004620
		[Token(Token = "0x60010B8")]
		[Address(RVA = "0x22B550", Offset = "0x22A550", VA = "0x1022B550")]
		private static bool State4(FsmContext ctx)
		{
			return default(bool);
		}

		// Token: 0x060010B9 RID: 4281 RVA: 0x00006438 File Offset: 0x00004638
		[Token(Token = "0x60010B9")]
		[Address(RVA = "0x22B670", Offset = "0x22A670", VA = "0x1022B670")]
		private static bool State5(FsmContext ctx)
		{
			return default(bool);
		}

		// Token: 0x060010BA RID: 4282 RVA: 0x00006450 File Offset: 0x00004650
		[Token(Token = "0x60010BA")]
		[Address(RVA = "0x22B700", Offset = "0x22A700", VA = "0x1022B700")]
		private static bool State6(FsmContext ctx)
		{
			return default(bool);
		}

		// Token: 0x060010BB RID: 4283 RVA: 0x00006468 File Offset: 0x00004668
		[Token(Token = "0x60010BB")]
		[Address(RVA = "0x22B830", Offset = "0x22A830", VA = "0x1022B830")]
		private static bool State7(FsmContext ctx)
		{
			return default(bool);
		}

		// Token: 0x060010BC RID: 4284 RVA: 0x00006480 File Offset: 0x00004680
		[Token(Token = "0x60010BC")]
		[Address(RVA = "0x22B8F0", Offset = "0x22A8F0", VA = "0x1022B8F0")]
		private static bool State8(FsmContext ctx)
		{
			return default(bool);
		}

		// Token: 0x060010BD RID: 4285 RVA: 0x00006498 File Offset: 0x00004698
		[Token(Token = "0x60010BD")]
		[Address(RVA = "0x22B9D0", Offset = "0x22A9D0", VA = "0x1022B9D0")]
		private static bool State9(FsmContext ctx)
		{
			return default(bool);
		}

		// Token: 0x060010BE RID: 4286 RVA: 0x000064B0 File Offset: 0x000046B0
		[Token(Token = "0x60010BE")]
		[Address(RVA = "0x22A490", Offset = "0x229490", VA = "0x1022A490")]
		private static bool State10(FsmContext ctx)
		{
			return default(bool);
		}

		// Token: 0x060010BF RID: 4287 RVA: 0x000064C8 File Offset: 0x000046C8
		[Token(Token = "0x60010BF")]
		[Address(RVA = "0x22A510", Offset = "0x229510", VA = "0x1022A510")]
		private static bool State11(FsmContext ctx)
		{
			return default(bool);
		}

		// Token: 0x060010C0 RID: 4288 RVA: 0x000064E0 File Offset: 0x000046E0
		[Token(Token = "0x60010C0")]
		[Address(RVA = "0x22A590", Offset = "0x229590", VA = "0x1022A590")]
		private static bool State12(FsmContext ctx)
		{
			return default(bool);
		}

		// Token: 0x060010C1 RID: 4289 RVA: 0x000064F8 File Offset: 0x000046F8
		[Token(Token = "0x60010C1")]
		[Address(RVA = "0x22A610", Offset = "0x229610", VA = "0x1022A610")]
		private static bool State13(FsmContext ctx)
		{
			return default(bool);
		}

		// Token: 0x060010C2 RID: 4290 RVA: 0x00006510 File Offset: 0x00004710
		[Token(Token = "0x60010C2")]
		[Address(RVA = "0x22A690", Offset = "0x229690", VA = "0x1022A690")]
		private static bool State14(FsmContext ctx)
		{
			return default(bool);
		}

		// Token: 0x060010C3 RID: 4291 RVA: 0x00006528 File Offset: 0x00004728
		[Token(Token = "0x60010C3")]
		[Address(RVA = "0x22A510", Offset = "0x229510", VA = "0x1022A510")]
		private static bool State15(FsmContext ctx)
		{
			return default(bool);
		}

		// Token: 0x060010C4 RID: 4292 RVA: 0x00006540 File Offset: 0x00004740
		[Token(Token = "0x60010C4")]
		[Address(RVA = "0x22A710", Offset = "0x229710", VA = "0x1022A710")]
		private static bool State16(FsmContext ctx)
		{
			return default(bool);
		}

		// Token: 0x060010C5 RID: 4293 RVA: 0x00006558 File Offset: 0x00004758
		[Token(Token = "0x60010C5")]
		[Address(RVA = "0x22A790", Offset = "0x229790", VA = "0x1022A790")]
		private static bool State17(FsmContext ctx)
		{
			return default(bool);
		}

		// Token: 0x060010C6 RID: 4294 RVA: 0x00006570 File Offset: 0x00004770
		[Token(Token = "0x60010C6")]
		[Address(RVA = "0x22A810", Offset = "0x229810", VA = "0x1022A810")]
		private static bool State18(FsmContext ctx)
		{
			return default(bool);
		}

		// Token: 0x060010C7 RID: 4295 RVA: 0x00006588 File Offset: 0x00004788
		[Token(Token = "0x60010C7")]
		[Address(RVA = "0x22A890", Offset = "0x229890", VA = "0x1022A890")]
		private static bool State19(FsmContext ctx)
		{
			return default(bool);
		}

		// Token: 0x060010C8 RID: 4296 RVA: 0x000065A0 File Offset: 0x000047A0
		[Token(Token = "0x60010C8")]
		[Address(RVA = "0x22ABC0", Offset = "0x229BC0", VA = "0x1022ABC0")]
		private static bool State20(FsmContext ctx)
		{
			return default(bool);
		}

		// Token: 0x060010C9 RID: 4297 RVA: 0x000065B8 File Offset: 0x000047B8
		[Token(Token = "0x60010C9")]
		[Address(RVA = "0x22AC40", Offset = "0x229C40", VA = "0x1022AC40")]
		private static bool State21(FsmContext ctx)
		{
			return default(bool);
		}

		// Token: 0x060010CA RID: 4298 RVA: 0x000065D0 File Offset: 0x000047D0
		[Token(Token = "0x60010CA")]
		[Address(RVA = "0x22AE10", Offset = "0x229E10", VA = "0x1022AE10")]
		private static bool State22(FsmContext ctx)
		{
			return default(bool);
		}

		// Token: 0x060010CB RID: 4299 RVA: 0x000065E8 File Offset: 0x000047E8
		[Token(Token = "0x60010CB")]
		[Address(RVA = "0x22AFB0", Offset = "0x229FB0", VA = "0x1022AFB0")]
		private static bool State23(FsmContext ctx)
		{
			return default(bool);
		}

		// Token: 0x060010CC RID: 4300 RVA: 0x00006600 File Offset: 0x00004800
		[Token(Token = "0x60010CC")]
		[Address(RVA = "0x22B080", Offset = "0x22A080", VA = "0x1022B080")]
		private static bool State24(FsmContext ctx)
		{
			return default(bool);
		}

		// Token: 0x060010CD RID: 4301 RVA: 0x00006618 File Offset: 0x00004818
		[Token(Token = "0x60010CD")]
		[Address(RVA = "0x22B100", Offset = "0x22A100", VA = "0x1022B100")]
		private static bool State25(FsmContext ctx)
		{
			return default(bool);
		}

		// Token: 0x060010CE RID: 4302 RVA: 0x00006630 File Offset: 0x00004830
		[Token(Token = "0x60010CE")]
		[Address(RVA = "0x22B190", Offset = "0x22A190", VA = "0x1022B190")]
		private static bool State26(FsmContext ctx)
		{
			return default(bool);
		}

		// Token: 0x060010CF RID: 4303 RVA: 0x00006648 File Offset: 0x00004848
		[Token(Token = "0x60010CF")]
		[Address(RVA = "0x22B210", Offset = "0x22A210", VA = "0x1022B210")]
		private static bool State27(FsmContext ctx)
		{
			return default(bool);
		}

		// Token: 0x060010D0 RID: 4304 RVA: 0x00006660 File Offset: 0x00004860
		[Token(Token = "0x60010D0")]
		[Address(RVA = "0x22B290", Offset = "0x22A290", VA = "0x1022B290")]
		private static bool State28(FsmContext ctx)
		{
			return default(bool);
		}

		// Token: 0x060010D1 RID: 4305 RVA: 0x00006678 File Offset: 0x00004878
		[Token(Token = "0x60010D1")]
		[Address(RVA = "0x2295E0", Offset = "0x2285E0", VA = "0x102295E0")]
		private bool GetChar()
		{
			return default(bool);
		}

		// Token: 0x060010D2 RID: 4306 RVA: 0x00006690 File Offset: 0x00004890
		[Token(Token = "0x60010D2")]
		[Address(RVA = "0x2296C0", Offset = "0x2286C0", VA = "0x102296C0")]
		private int NextChar()
		{
			return 0;
		}

		// Token: 0x060010D3 RID: 4307 RVA: 0x000066A8 File Offset: 0x000048A8
		[Token(Token = "0x60010D3")]
		[Address(RVA = "0x229700", Offset = "0x228700", VA = "0x10229700")]
		public bool NextToken()
		{
			return default(bool);
		}

		// Token: 0x060010D4 RID: 4308 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60010D4")]
		[Address(RVA = "0x22BA50", Offset = "0x22AA50", VA = "0x1022BA50")]
		private void UngetChar()
		{
		}

		// Token: 0x04000FA5 RID: 4005
		[Token(Token = "0x4000FA5")]
		[FieldOffset(Offset = "0x0")]
		private static readonly int[] fsm_return_table;

		// Token: 0x04000FA6 RID: 4006
		[Token(Token = "0x4000FA6")]
		[FieldOffset(Offset = "0x4")]
		private static readonly Lexer.StateHandler[] fsm_handler_table;

		// Token: 0x04000FA7 RID: 4007
		[Token(Token = "0x4000FA7")]
		[FieldOffset(Offset = "0x8")]
		private bool allow_comments;

		// Token: 0x04000FA8 RID: 4008
		[Token(Token = "0x4000FA8")]
		[FieldOffset(Offset = "0x9")]
		private bool allow_single_quoted_strings;

		// Token: 0x04000FA9 RID: 4009
		[Token(Token = "0x4000FA9")]
		[FieldOffset(Offset = "0xA")]
		private bool end_of_input;

		// Token: 0x04000FAA RID: 4010
		[Token(Token = "0x4000FAA")]
		[FieldOffset(Offset = "0xC")]
		private FsmContext fsm_context;

		// Token: 0x04000FAB RID: 4011
		[Token(Token = "0x4000FAB")]
		[FieldOffset(Offset = "0x10")]
		private int input_buffer;

		// Token: 0x04000FAC RID: 4012
		[Token(Token = "0x4000FAC")]
		[FieldOffset(Offset = "0x14")]
		private int input_char;

		// Token: 0x04000FAD RID: 4013
		[Token(Token = "0x4000FAD")]
		[FieldOffset(Offset = "0x18")]
		private System.IO.TextReader reader;

		// Token: 0x04000FAE RID: 4014
		[Token(Token = "0x4000FAE")]
		[FieldOffset(Offset = "0x1C")]
		private int state;

		// Token: 0x04000FAF RID: 4015
		[Token(Token = "0x4000FAF")]
		[FieldOffset(Offset = "0x20")]
		private System.Text.StringBuilder string_buffer;

		// Token: 0x04000FB0 RID: 4016
		[Token(Token = "0x4000FB0")]
		[FieldOffset(Offset = "0x24")]
		private string string_value;

		// Token: 0x04000FB1 RID: 4017
		[Token(Token = "0x4000FB1")]
		[FieldOffset(Offset = "0x28")]
		private int token;

		// Token: 0x04000FB2 RID: 4018
		[Token(Token = "0x4000FB2")]
		[FieldOffset(Offset = "0x2C")]
		private int unichar;

		// Token: 0x020002A6 RID: 678
		// (Invoke) Token: 0x060010D6 RID: 4310
		[Token(Token = "0x20002A6")]
		private delegate bool StateHandler(FsmContext ctx);
	}
}
