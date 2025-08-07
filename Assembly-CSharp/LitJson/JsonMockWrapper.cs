using System;
using System.Collections;
using System.Collections.Specialized;
using Il2CppDummyDll;

namespace LitJson
{
	// Token: 0x0200029E RID: 670
	[Token(Token = "0x200029E")]
	public class JsonMockWrapper : IJsonWrapper, System.Collections.IList, System.Collections.ICollection, System.Collections.IEnumerable, IOrderedDictionary, System.Collections.IDictionary
	{
		// Token: 0x1700021B RID: 539
		// (get) Token: 0x06001036 RID: 4150 RVA: 0x00006018 File Offset: 0x00004218
		[Token(Token = "0x1700021B")]
		public bool IsArray
		{
			[Token(Token = "0x6001036")]
			[Address(RVA = "0x2262B0", Offset = "0x2252B0", VA = "0x102262B0", Slot = "4")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x06001037 RID: 4151 RVA: 0x00006030 File Offset: 0x00004230
		[Token(Token = "0x1700021C")]
		public bool IsBoolean
		{
			[Token(Token = "0x6001037")]
			[Address(RVA = "0x2262B0", Offset = "0x2252B0", VA = "0x102262B0", Slot = "5")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x06001038 RID: 4152 RVA: 0x00006048 File Offset: 0x00004248
		[Token(Token = "0x1700021D")]
		public bool IsDouble
		{
			[Token(Token = "0x6001038")]
			[Address(RVA = "0x2262B0", Offset = "0x2252B0", VA = "0x102262B0", Slot = "6")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x06001039 RID: 4153 RVA: 0x00006060 File Offset: 0x00004260
		[Token(Token = "0x1700021E")]
		public bool IsInt
		{
			[Token(Token = "0x6001039")]
			[Address(RVA = "0x2262B0", Offset = "0x2252B0", VA = "0x102262B0", Slot = "7")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x0600103A RID: 4154 RVA: 0x00006078 File Offset: 0x00004278
		[Token(Token = "0x1700021F")]
		public bool IsLong
		{
			[Token(Token = "0x600103A")]
			[Address(RVA = "0x2262B0", Offset = "0x2252B0", VA = "0x102262B0", Slot = "8")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x0600103B RID: 4155 RVA: 0x00006090 File Offset: 0x00004290
		[Token(Token = "0x17000220")]
		public bool IsObject
		{
			[Token(Token = "0x600103B")]
			[Address(RVA = "0x2262B0", Offset = "0x2252B0", VA = "0x102262B0", Slot = "9")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x0600103C RID: 4156 RVA: 0x000060A8 File Offset: 0x000042A8
		[Token(Token = "0x17000221")]
		public bool IsString
		{
			[Token(Token = "0x600103C")]
			[Address(RVA = "0x2262B0", Offset = "0x2252B0", VA = "0x102262B0", Slot = "10")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x0600103D RID: 4157 RVA: 0x000060C0 File Offset: 0x000042C0
		[Token(Token = "0x600103D")]
		[Address(RVA = "0x2262B0", Offset = "0x2252B0", VA = "0x102262B0", Slot = "11")]
		public bool GetBoolean()
		{
			return default(bool);
		}

		// Token: 0x0600103E RID: 4158 RVA: 0x000060D8 File Offset: 0x000042D8
		[Token(Token = "0x600103E")]
		[Address(RVA = "0x2262C0", Offset = "0x2252C0", VA = "0x102262C0", Slot = "12")]
		public double GetDouble()
		{
			return 0.0;
		}

		// Token: 0x0600103F RID: 4159 RVA: 0x000060F0 File Offset: 0x000042F0
		[Token(Token = "0x600103F")]
		[Address(RVA = "0x1C1170", Offset = "0x1C0170", VA = "0x101C1170", Slot = "13")]
		public int GetInt()
		{
			return 0;
		}

		// Token: 0x06001040 RID: 4160 RVA: 0x00006108 File Offset: 0x00004308
		[Token(Token = "0x6001040")]
		[Address(RVA = "0x1C1170", Offset = "0x1C0170", VA = "0x101C1170", Slot = "14")]
		public JsonType GetJsonType()
		{
			return JsonType.None;
		}

		// Token: 0x06001041 RID: 4161 RVA: 0x00006120 File Offset: 0x00004320
		[Token(Token = "0x6001041")]
		[Address(RVA = "0x2262D0", Offset = "0x2252D0", VA = "0x102262D0", Slot = "15")]
		public long GetLong()
		{
			return 0L;
		}

		// Token: 0x06001042 RID: 4162 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6001042")]
		[Address(RVA = "0x2262E0", Offset = "0x2252E0", VA = "0x102262E0", Slot = "16")]
		public string GetString()
		{
			return null;
		}

		// Token: 0x06001043 RID: 4163 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001043")]
		[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "17")]
		public void SetBoolean(bool val)
		{
		}

		// Token: 0x06001044 RID: 4164 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001044")]
		[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "18")]
		public void SetDouble(double val)
		{
		}

		// Token: 0x06001045 RID: 4165 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001045")]
		[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "19")]
		public void SetInt(int val)
		{
		}

		// Token: 0x06001046 RID: 4166 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001046")]
		[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "20")]
		public void SetJsonType(JsonType type)
		{
		}

		// Token: 0x06001047 RID: 4167 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001047")]
		[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "21")]
		public void SetLong(long val)
		{
		}

		// Token: 0x06001048 RID: 4168 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001048")]
		[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "22")]
		public void SetString(string val)
		{
		}

		// Token: 0x06001049 RID: 4169 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6001049")]
		[Address(RVA = "0x226320", Offset = "0x225320", VA = "0x10226320", Slot = "23")]
		public string ToJson()
		{
			return null;
		}

		// Token: 0x0600104A RID: 4170 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600104A")]
		[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "24")]
		public void ToJson(JsonWriter writer)
		{
		}

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x0600104B RID: 4171 RVA: 0x00006138 File Offset: 0x00004338
		[Token(Token = "0x17000222")]
		private bool IsFixedSize
		{
			[Token(Token = "0x600104B")]
			[Address(RVA = "0x226310", Offset = "0x225310", VA = "0x10226310", Slot = "31")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x0600104C RID: 4172 RVA: 0x00006150 File Offset: 0x00004350
		[Token(Token = "0x17000223")]
		private bool IsReadOnly
		{
			[Token(Token = "0x600104C")]
			[Address(RVA = "0x226310", Offset = "0x225310", VA = "0x10226310", Slot = "30")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x0600104D RID: 4173 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x0600104E RID: 4174 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000224")]
		private object Item
		{
			[Token(Token = "0x600104D")]
			[Address(RVA = "0x1C1170", Offset = "0x1C0170", VA = "0x101C1170", Slot = "25")]
			get
			{
				return null;
			}
			[Token(Token = "0x600104E")]
			[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "26")]
			set
			{
			}
		}

		// Token: 0x0600104F RID: 4175 RVA: 0x00006168 File Offset: 0x00004368
		[Token(Token = "0x600104F")]
		[Address(RVA = "0x1C1170", Offset = "0x1C0170", VA = "0x101C1170", Slot = "27")]
		private int Add(object value)
		{
			return 0;
		}

		// Token: 0x06001050 RID: 4176 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001050")]
		[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "29")]
		private void Clear()
		{
		}

		// Token: 0x06001051 RID: 4177 RVA: 0x00006180 File Offset: 0x00004380
		[Token(Token = "0x6001051")]
		[Address(RVA = "0x2262B0", Offset = "0x2252B0", VA = "0x102262B0", Slot = "28")]
		private bool Contains(object value)
		{
			return default(bool);
		}

		// Token: 0x06001052 RID: 4178 RVA: 0x00006198 File Offset: 0x00004398
		[Token(Token = "0x6001052")]
		[Address(RVA = "0x1F08C0", Offset = "0x1EF8C0", VA = "0x101F08C0", Slot = "32")]
		private int IndexOf(object value)
		{
			return 0;
		}

		// Token: 0x06001053 RID: 4179 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001053")]
		[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "33")]
		private void Insert(int i, object v)
		{
		}

		// Token: 0x06001054 RID: 4180 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001054")]
		[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "34")]
		private void Remove(object value)
		{
		}

		// Token: 0x06001055 RID: 4181 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001055")]
		[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "35")]
		private void RemoveAt(int index)
		{
		}

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x06001056 RID: 4182 RVA: 0x000061B0 File Offset: 0x000043B0
		[Token(Token = "0x17000225")]
		private int Count
		{
			[Token(Token = "0x6001056")]
			[Address(RVA = "0x1C1170", Offset = "0x1C0170", VA = "0x101C1170", Slot = "37")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x06001057 RID: 4183 RVA: 0x000061C8 File Offset: 0x000043C8
		[Token(Token = "0x17000226")]
		private bool IsSynchronized
		{
			[Token(Token = "0x6001057")]
			[Address(RVA = "0x2262B0", Offset = "0x2252B0", VA = "0x102262B0", Slot = "39")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x06001058 RID: 4184 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000227")]
		private object SyncRoot
		{
			[Token(Token = "0x6001058")]
			[Address(RVA = "0x1C1170", Offset = "0x1C0170", VA = "0x101C1170", Slot = "38")]
			get
			{
				return null;
			}
		}

		// Token: 0x06001059 RID: 4185 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001059")]
		[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "36")]
		private void CopyTo(System.Array array, int index)
		{
		}

		// Token: 0x0600105A RID: 4186 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600105A")]
		[Address(RVA = "0x1C1170", Offset = "0x1C0170", VA = "0x101C1170", Slot = "40")]
		private System.Collections.IEnumerator GetEnumerator()
		{
			return null;
		}

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x0600105B RID: 4187 RVA: 0x000061E0 File Offset: 0x000043E0
		[Token(Token = "0x17000228")]
		private bool IsFixedSize
		{
			[Token(Token = "0x600105B")]
			[Address(RVA = "0x226310", Offset = "0x225310", VA = "0x10226310", Slot = "54")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x0600105C RID: 4188 RVA: 0x000061F8 File Offset: 0x000043F8
		[Token(Token = "0x17000229")]
		private bool IsReadOnly
		{
			[Token(Token = "0x600105C")]
			[Address(RVA = "0x226310", Offset = "0x225310", VA = "0x10226310", Slot = "53")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x0600105D RID: 4189 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700022A")]
		private System.Collections.ICollection Keys
		{
			[Token(Token = "0x600105D")]
			[Address(RVA = "0x1C1170", Offset = "0x1C0170", VA = "0x101C1170", Slot = "48")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x0600105E RID: 4190 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700022B")]
		private System.Collections.ICollection Values
		{
			[Token(Token = "0x600105E")]
			[Address(RVA = "0x1C1170", Offset = "0x1C0170", VA = "0x101C1170", Slot = "49")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x0600105F RID: 4191 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06001060 RID: 4192 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700022C")]
		private object Item
		{
			[Token(Token = "0x600105F")]
			[Address(RVA = "0x1C1170", Offset = "0x1C0170", VA = "0x101C1170", Slot = "46")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001060")]
			[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "47")]
			set
			{
			}
		}

		// Token: 0x06001061 RID: 4193 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001061")]
		[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "51")]
		private void Add(object k, object v)
		{
		}

		// Token: 0x06001062 RID: 4194 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001062")]
		[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "52")]
		private void Clear()
		{
		}

		// Token: 0x06001063 RID: 4195 RVA: 0x00006210 File Offset: 0x00004410
		[Token(Token = "0x6001063")]
		[Address(RVA = "0x2262B0", Offset = "0x2252B0", VA = "0x102262B0", Slot = "50")]
		private bool Contains(object key)
		{
			return default(bool);
		}

		// Token: 0x06001064 RID: 4196 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001064")]
		[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "56")]
		private void Remove(object key)
		{
		}

		// Token: 0x06001065 RID: 4197 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6001065")]
		[Address(RVA = "0x1C1170", Offset = "0x1C0170", VA = "0x101C1170", Slot = "55")]
		private System.Collections.IDictionaryEnumerator GetEnumerator()
		{
			return null;
		}

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x06001066 RID: 4198 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06001067 RID: 4199 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700022D")]
		private object Item
		{
			[Token(Token = "0x6001066")]
			[Address(RVA = "0x1C1170", Offset = "0x1C0170", VA = "0x101C1170", Slot = "41")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001067")]
			[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "42")]
			set
			{
			}
		}

		// Token: 0x06001068 RID: 4200 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6001068")]
		[Address(RVA = "0x1C1170", Offset = "0x1C0170", VA = "0x101C1170", Slot = "43")]
		private System.Collections.IDictionaryEnumerator GetEnumerator()
		{
			return null;
		}

		// Token: 0x06001069 RID: 4201 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001069")]
		[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "44")]
		private void Insert(int i, object k, object v)
		{
		}

		// Token: 0x0600106A RID: 4202 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600106A")]
		[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "45")]
		private void RemoveAt(int i)
		{
		}

		// Token: 0x0600106B RID: 4203 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600106B")]
		[Address(RVA = "0x1BFE80", Offset = "0x1BEE80", VA = "0x101BFE80")]
		public JsonMockWrapper()
		{
		}
	}
}
