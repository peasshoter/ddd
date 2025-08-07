using System;
using System.Collections;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace LitJson
{
	// Token: 0x02000290 RID: 656
	[Token(Token = "0x2000290")]
	internal class OrderedDictionaryEnumerator : System.Collections.IDictionaryEnumerator, System.Collections.IEnumerator
	{
		// Token: 0x17000211 RID: 529
		// (get) Token: 0x06000FC9 RID: 4041 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000211")]
		public object Current
		{
			[Token(Token = "0x6000FC9")]
			[Address(RVA = "0x215A20", Offset = "0x214A20", VA = "0x10215A20", Slot = "8")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x06000FCA RID: 4042 RVA: 0x00005FA0 File Offset: 0x000041A0
		[Token(Token = "0x17000212")]
		public System.Collections.DictionaryEntry Entry
		{
			[Token(Token = "0x6000FCA")]
			[Address(RVA = "0x215AD0", Offset = "0x214AD0", VA = "0x10215AD0", Slot = "6")]
			get
			{
				return default(System.Collections.DictionaryEntry);
			}
		}

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x06000FCB RID: 4043 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000213")]
		public object Key
		{
			[Token(Token = "0x6000FCB")]
			[Address(RVA = "0x215B50", Offset = "0x214B50", VA = "0x10215B50", Slot = "4")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x06000FCC RID: 4044 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000214")]
		public object Value
		{
			[Token(Token = "0x6000FCC")]
			[Address(RVA = "0x215BA0", Offset = "0x214BA0", VA = "0x10215BA0", Slot = "5")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000FCD RID: 4045 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000FCD")]
		[Address(RVA = "0x1D0B00", Offset = "0x1CFB00", VA = "0x101D0B00")]
		public OrderedDictionaryEnumerator(System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<string, JsonData>> enumerator)
		{
		}

		// Token: 0x06000FCE RID: 4046 RVA: 0x00005FB8 File Offset: 0x000041B8
		[Token(Token = "0x6000FCE")]
		[Address(RVA = "0x215980", Offset = "0x214980", VA = "0x10215980", Slot = "7")]
		public bool MoveNext()
		{
			return default(bool);
		}

		// Token: 0x06000FCF RID: 4047 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000FCF")]
		[Address(RVA = "0x2159D0", Offset = "0x2149D0", VA = "0x102159D0", Slot = "9")]
		public void Reset()
		{
		}

		// Token: 0x04000F34 RID: 3892
		[Token(Token = "0x4000F34")]
		[FieldOffset(Offset = "0x8")]
		private System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<string, JsonData>> list_enumerator;
	}
}
