using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Il2CppDummyDll;

namespace LitJson
{
	// Token: 0x020002A3 RID: 675
	[Token(Token = "0x20002A3")]
	public class JsonWriter
	{
		// Token: 0x17000235 RID: 565
		// (get) Token: 0x06001083 RID: 4227 RVA: 0x000062E8 File Offset: 0x000044E8
		// (set) Token: 0x06001084 RID: 4228 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000235")]
		public int IndentValue
		{
			[Token(Token = "0x6001083")]
			[Address(RVA = "0x1F3D70", Offset = "0x1F2D70", VA = "0x101F3D70")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6001084")]
			[Address(RVA = "0x2295A0", Offset = "0x2285A0", VA = "0x102295A0")]
			set
			{
			}
		}

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x06001085 RID: 4229 RVA: 0x00006300 File Offset: 0x00004500
		// (set) Token: 0x06001086 RID: 4230 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000236")]
		public bool PrettyPrint
		{
			[Token(Token = "0x6001085")]
			[Address(RVA = "0x229590", Offset = "0x228590", VA = "0x10229590")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6001086")]
			[Address(RVA = "0x2295D0", Offset = "0x2285D0", VA = "0x102295D0")]
			set
			{
			}
		}

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x06001087 RID: 4231 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000237")]
		public System.IO.TextWriter TextWriter
		{
			[Token(Token = "0x6001087")]
			[Address(RVA = "0x1FBBD0", Offset = "0x1FABD0", VA = "0x101FBBD0")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x06001088 RID: 4232 RVA: 0x00006318 File Offset: 0x00004518
		// (set) Token: 0x06001089 RID: 4233 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000238")]
		public bool Validate
		{
			[Token(Token = "0x6001088")]
			[Address(RVA = "0x227960", Offset = "0x226960", VA = "0x10227960")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6001089")]
			[Address(RVA = "0x2279B0", Offset = "0x2269B0", VA = "0x102279B0")]
			set
			{
			}
		}

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x0600108A RID: 4234 RVA: 0x00006330 File Offset: 0x00004530
		// (set) Token: 0x0600108B RID: 4235 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000239")]
		public bool LowerCaseProperties
		{
			[Token(Token = "0x600108A")]
			[Address(RVA = "0x229580", Offset = "0x228580", VA = "0x10229580")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600108B")]
			[Address(RVA = "0x2295C0", Offset = "0x2285C0", VA = "0x102295C0")]
			set
			{
			}
		}

		// Token: 0x0600108D RID: 4237 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600108D")]
		[Address(RVA = "0x229480", Offset = "0x228480", VA = "0x10229480")]
		public JsonWriter()
		{
		}

		// Token: 0x0600108E RID: 4238 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600108E")]
		[Address(RVA = "0x229510", Offset = "0x228510", VA = "0x10229510")]
		public JsonWriter(System.Text.StringBuilder sb)
		{
		}

		// Token: 0x0600108F RID: 4239 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600108F")]
		[Address(RVA = "0x229410", Offset = "0x228410", VA = "0x10229410")]
		public JsonWriter(System.IO.TextWriter writer)
		{
		}

		// Token: 0x06001090 RID: 4240 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001090")]
		[Address(RVA = "0x2279C0", Offset = "0x2269C0", VA = "0x102279C0")]
		private void DoValidation(Condition cond)
		{
		}

		// Token: 0x06001091 RID: 4241 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001091")]
		[Address(RVA = "0x227C80", Offset = "0x226C80", VA = "0x10227C80")]
		private void Init()
		{
		}

		// Token: 0x06001092 RID: 4242 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001092")]
		[Address(RVA = "0x227D60", Offset = "0x226D60", VA = "0x10227D60")]
		private static void IntToHex(int n, char[] hex)
		{
		}

		// Token: 0x06001093 RID: 4243 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001093")]
		[Address(RVA = "0x227C60", Offset = "0x226C60", VA = "0x10227C60")]
		private void Indent()
		{
		}

		// Token: 0x06001094 RID: 4244 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001094")]
		[Address(RVA = "0x2281A0", Offset = "0x2271A0", VA = "0x102281A0")]
		private void Put(string str)
		{
		}

		// Token: 0x06001095 RID: 4245 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001095")]
		[Address(RVA = "0x227DD0", Offset = "0x226DD0", VA = "0x10227DD0")]
		private void PutNewline()
		{
		}

		// Token: 0x06001096 RID: 4246 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001096")]
		[Address(RVA = "0x227E50", Offset = "0x226E50", VA = "0x10227E50")]
		private void PutNewline(bool add_comma)
		{
		}

		// Token: 0x06001097 RID: 4247 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001097")]
		[Address(RVA = "0x227EE0", Offset = "0x226EE0", VA = "0x10227EE0")]
		private void PutString(string str)
		{
		}

		// Token: 0x06001098 RID: 4248 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001098")]
		[Address(RVA = "0x228320", Offset = "0x227320", VA = "0x10228320")]
		private void Unindent()
		{
		}

		// Token: 0x06001099 RID: 4249 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6001099")]
		[Address(RVA = "0x2282D0", Offset = "0x2272D0", VA = "0x102282D0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x0600109A RID: 4250 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600109A")]
		[Address(RVA = "0x228210", Offset = "0x227210", VA = "0x10228210")]
		public void Reset()
		{
		}

		// Token: 0x0600109B RID: 4251 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600109B")]
		[Address(RVA = "0x229130", Offset = "0x228130", VA = "0x10229130")]
		public void Write(bool boolean)
		{
		}

		// Token: 0x0600109C RID: 4252 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600109C")]
		[Address(RVA = "0x229260", Offset = "0x228260", VA = "0x10229260")]
		public void Write(decimal number)
		{
		}

		// Token: 0x0600109D RID: 4253 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600109D")]
		[Address(RVA = "0x228F60", Offset = "0x227F60", VA = "0x10228F60")]
		public void Write(double number)
		{
		}

		// Token: 0x0600109E RID: 4254 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600109E")]
		[Address(RVA = "0x228B50", Offset = "0x227B50", VA = "0x10228B50")]
		public void Write(float number)
		{
		}

		// Token: 0x0600109F RID: 4255 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600109F")]
		[Address(RVA = "0x228DF0", Offset = "0x227DF0", VA = "0x10228DF0")]
		public void Write(int number)
		{
		}

		// Token: 0x060010A0 RID: 4256 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60010A0")]
		[Address(RVA = "0x228870", Offset = "0x227870", VA = "0x10228870")]
		public void Write(long number)
		{
		}

		// Token: 0x060010A1 RID: 4257 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60010A1")]
		[Address(RVA = "0x228CC0", Offset = "0x227CC0", VA = "0x10228CC0")]
		public void Write(string str)
		{
		}

		// Token: 0x060010A2 RID: 4258 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60010A2")]
		[Address(RVA = "0x2289E0", Offset = "0x2279E0", VA = "0x102289E0")]
		public void Write(ulong number)
		{
		}

		// Token: 0x060010A3 RID: 4259 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60010A3")]
		[Address(RVA = "0x228340", Offset = "0x227340", VA = "0x10228340")]
		public void WriteArrayEnd()
		{
		}

		// Token: 0x060010A4 RID: 4260 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60010A4")]
		[Address(RVA = "0x228440", Offset = "0x227440", VA = "0x10228440")]
		public void WriteArrayStart()
		{
		}

		// Token: 0x060010A5 RID: 4261 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60010A5")]
		[Address(RVA = "0x2284F0", Offset = "0x2274F0", VA = "0x102284F0")]
		public void WriteObjectEnd()
		{
		}

		// Token: 0x060010A6 RID: 4262 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60010A6")]
		[Address(RVA = "0x2285F0", Offset = "0x2275F0", VA = "0x102285F0")]
		public void WriteObjectStart()
		{
		}

		// Token: 0x060010A7 RID: 4263 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60010A7")]
		[Address(RVA = "0x2286A0", Offset = "0x2276A0", VA = "0x102286A0")]
		public void WritePropertyName(string property_name)
		{
		}

		// Token: 0x04000F95 RID: 3989
		[Token(Token = "0x4000F95")]
		[FieldOffset(Offset = "0x0")]
		private static readonly System.Globalization.NumberFormatInfo number_format;

		// Token: 0x04000F96 RID: 3990
		[Token(Token = "0x4000F96")]
		[FieldOffset(Offset = "0x8")]
		private WriterContext context;

		// Token: 0x04000F97 RID: 3991
		[Token(Token = "0x4000F97")]
		[FieldOffset(Offset = "0xC")]
		private Stack<WriterContext> ctx_stack;

		// Token: 0x04000F98 RID: 3992
		[Token(Token = "0x4000F98")]
		[FieldOffset(Offset = "0x10")]
		private bool has_reached_end;

		// Token: 0x04000F99 RID: 3993
		[Token(Token = "0x4000F99")]
		[FieldOffset(Offset = "0x14")]
		private char[] hex_seq;

		// Token: 0x04000F9A RID: 3994
		[Token(Token = "0x4000F9A")]
		[FieldOffset(Offset = "0x18")]
		private int indentation;

		// Token: 0x04000F9B RID: 3995
		[Token(Token = "0x4000F9B")]
		[FieldOffset(Offset = "0x1C")]
		private int indent_value;

		// Token: 0x04000F9C RID: 3996
		[Token(Token = "0x4000F9C")]
		[FieldOffset(Offset = "0x20")]
		private System.Text.StringBuilder inst_string_builder;

		// Token: 0x04000F9D RID: 3997
		[Token(Token = "0x4000F9D")]
		[FieldOffset(Offset = "0x24")]
		private bool pretty_print;

		// Token: 0x04000F9E RID: 3998
		[Token(Token = "0x4000F9E")]
		[FieldOffset(Offset = "0x25")]
		private bool validate;

		// Token: 0x04000F9F RID: 3999
		[Token(Token = "0x4000F9F")]
		[FieldOffset(Offset = "0x26")]
		private bool lower_case_properties;

		// Token: 0x04000FA0 RID: 4000
		[Token(Token = "0x4000FA0")]
		[FieldOffset(Offset = "0x28")]
		private System.IO.TextWriter writer;
	}
}
