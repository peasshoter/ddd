using System;
using System.Collections.Generic;
using System.IO;
using Il2CppDummyDll;

namespace LitJson
{
	// Token: 0x020002A0 RID: 672
	[Token(Token = "0x20002A0")]
	public class JsonReader
	{
		// Token: 0x1700022E RID: 558
		// (get) Token: 0x0600106C RID: 4204 RVA: 0x00006228 File Offset: 0x00004428
		// (set) Token: 0x0600106D RID: 4205 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700022E")]
		public bool AllowComments
		{
			[Token(Token = "0x600106C")]
			[Address(RVA = "0x227910", Offset = "0x226910", VA = "0x10227910")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600106D")]
			[Address(RVA = "0x227970", Offset = "0x226970", VA = "0x10227970")]
			set
			{
			}
		}

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x0600106E RID: 4206 RVA: 0x00006240 File Offset: 0x00004440
		// (set) Token: 0x0600106F RID: 4207 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700022F")]
		public bool AllowSingleQuotedStrings
		{
			[Token(Token = "0x600106E")]
			[Address(RVA = "0x227930", Offset = "0x226930", VA = "0x10227930")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600106F")]
			[Address(RVA = "0x227990", Offset = "0x226990", VA = "0x10227990")]
			set
			{
			}
		}

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x06001070 RID: 4208 RVA: 0x00006258 File Offset: 0x00004458
		// (set) Token: 0x06001071 RID: 4209 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000230")]
		public bool SkipNonMembers
		{
			[Token(Token = "0x6001070")]
			[Address(RVA = "0x227960", Offset = "0x226960", VA = "0x10227960")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6001071")]
			[Address(RVA = "0x2279B0", Offset = "0x2269B0", VA = "0x102279B0")]
			set
			{
			}
		}

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x06001072 RID: 4210 RVA: 0x00006270 File Offset: 0x00004470
		[Token(Token = "0x17000231")]
		public bool EndOfInput
		{
			[Token(Token = "0x6001072")]
			[Address(RVA = "0x227950", Offset = "0x226950", VA = "0x10227950")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x06001073 RID: 4211 RVA: 0x00006288 File Offset: 0x00004488
		[Token(Token = "0x17000232")]
		public bool EndOfJson
		{
			[Token(Token = "0x6001073")]
			[Address(RVA = "0x1F13C0", Offset = "0x1F03C0", VA = "0x101F13C0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x06001074 RID: 4212 RVA: 0x000062A0 File Offset: 0x000044A0
		[Token(Token = "0x17000233")]
		public JsonToken Token
		{
			[Token(Token = "0x6001074")]
			[Address(RVA = "0x1FBBC0", Offset = "0x1FABC0", VA = "0x101FBBC0")]
			get
			{
				return JsonToken.None;
			}
		}

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x06001075 RID: 4213 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000234")]
		public object Value
		{
			[Token(Token = "0x6001075")]
			[Address(RVA = "0x1FBBD0", Offset = "0x1FABD0", VA = "0x101FBBD0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06001077 RID: 4215 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001077")]
		[Address(RVA = "0x227890", Offset = "0x226890", VA = "0x10227890")]
		public JsonReader(string json_text)
		{
		}

		// Token: 0x06001078 RID: 4216 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001078")]
		[Address(RVA = "0x2278F0", Offset = "0x2268F0", VA = "0x102278F0")]
		public JsonReader(System.IO.TextReader reader)
		{
		}

		// Token: 0x06001079 RID: 4217 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001079")]
		[Address(RVA = "0x2276B0", Offset = "0x2266B0", VA = "0x102276B0")]
		private JsonReader(System.IO.TextReader reader, bool owned)
		{
		}

		// Token: 0x0600107A RID: 4218 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600107A")]
		[Address(RVA = "0x226420", Offset = "0x225420", VA = "0x10226420")]
		private static System.Collections.Generic.IDictionary<int, System.Collections.Generic.IDictionary<int, int[]>> PopulateParseTable()
		{
			return null;
		}

		// Token: 0x0600107B RID: 4219 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600107B")]
		[Address(RVA = "0x2274D0", Offset = "0x2264D0", VA = "0x102274D0")]
		private static void TableAddCol(System.Collections.Generic.IDictionary<int, System.Collections.Generic.IDictionary<int, int[]>> parse_table, ParserToken row, int col, params int[] symbols)
		{
		}

		// Token: 0x0600107C RID: 4220 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600107C")]
		[Address(RVA = "0x227590", Offset = "0x226590", VA = "0x10227590")]
		private static void TableAddRow(System.Collections.Generic.IDictionary<int, System.Collections.Generic.IDictionary<int, int[]>> parse_table, ParserToken rule)
		{
		}

		// Token: 0x0600107D RID: 4221 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600107D")]
		[Address(RVA = "0x226B30", Offset = "0x225B30", VA = "0x10226B30")]
		private void ProcessNumber(string number)
		{
		}

		// Token: 0x0600107E RID: 4222 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600107E")]
		[Address(RVA = "0x226DA0", Offset = "0x225DA0", VA = "0x10226DA0")]
		private void ProcessSymbol()
		{
		}

		// Token: 0x0600107F RID: 4223 RVA: 0x000062B8 File Offset: 0x000044B8
		[Token(Token = "0x600107F")]
		[Address(RVA = "0x226F10", Offset = "0x225F10", VA = "0x10226F10")]
		private bool ReadToken()
		{
			return default(bool);
		}

		// Token: 0x06001080 RID: 4224 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001080")]
		[Address(RVA = "0x226350", Offset = "0x225350", VA = "0x10226350")]
		public void Close()
		{
		}

		// Token: 0x06001081 RID: 4225 RVA: 0x000062D0 File Offset: 0x000044D0
		[Token(Token = "0x6001081")]
		[Address(RVA = "0x226F60", Offset = "0x225F60", VA = "0x10226F60")]
		public bool Read()
		{
			return default(bool);
		}

		// Token: 0x04000F7B RID: 3963
		[Token(Token = "0x4000F7B")]
		[FieldOffset(Offset = "0x0")]
		private static readonly System.Collections.Generic.IDictionary<int, System.Collections.Generic.IDictionary<int, int[]>> parse_table;

		// Token: 0x04000F7C RID: 3964
		[Token(Token = "0x4000F7C")]
		[FieldOffset(Offset = "0x8")]
		private Stack<int> automaton_stack;

		// Token: 0x04000F7D RID: 3965
		[Token(Token = "0x4000F7D")]
		[FieldOffset(Offset = "0xC")]
		private int current_input;

		// Token: 0x04000F7E RID: 3966
		[Token(Token = "0x4000F7E")]
		[FieldOffset(Offset = "0x10")]
		private int current_symbol;

		// Token: 0x04000F7F RID: 3967
		[Token(Token = "0x4000F7F")]
		[FieldOffset(Offset = "0x14")]
		private bool end_of_json;

		// Token: 0x04000F80 RID: 3968
		[Token(Token = "0x4000F80")]
		[FieldOffset(Offset = "0x15")]
		private bool end_of_input;

		// Token: 0x04000F81 RID: 3969
		[Token(Token = "0x4000F81")]
		[FieldOffset(Offset = "0x18")]
		private Lexer lexer;

		// Token: 0x04000F82 RID: 3970
		[Token(Token = "0x4000F82")]
		[FieldOffset(Offset = "0x1C")]
		private bool parser_in_string;

		// Token: 0x04000F83 RID: 3971
		[Token(Token = "0x4000F83")]
		[FieldOffset(Offset = "0x1D")]
		private bool parser_return;

		// Token: 0x04000F84 RID: 3972
		[Token(Token = "0x4000F84")]
		[FieldOffset(Offset = "0x1E")]
		private bool read_started;

		// Token: 0x04000F85 RID: 3973
		[Token(Token = "0x4000F85")]
		[FieldOffset(Offset = "0x20")]
		private System.IO.TextReader reader;

		// Token: 0x04000F86 RID: 3974
		[Token(Token = "0x4000F86")]
		[FieldOffset(Offset = "0x24")]
		private bool reader_is_owned;

		// Token: 0x04000F87 RID: 3975
		[Token(Token = "0x4000F87")]
		[FieldOffset(Offset = "0x25")]
		private bool skip_non_members;

		// Token: 0x04000F88 RID: 3976
		[Token(Token = "0x4000F88")]
		[FieldOffset(Offset = "0x28")]
		private object token_value;

		// Token: 0x04000F89 RID: 3977
		[Token(Token = "0x4000F89")]
		[FieldOffset(Offset = "0x2C")]
		private JsonToken token;
	}
}
