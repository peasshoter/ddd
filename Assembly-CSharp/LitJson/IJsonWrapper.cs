using System;
using System.Collections;
using System.Collections.Specialized;
using Il2CppDummyDll;

namespace LitJson
{
	// Token: 0x0200028E RID: 654
	[Token(Token = "0x200028E")]
	public interface IJsonWrapper : System.Collections.IList, System.Collections.ICollection, System.Collections.IEnumerable, IOrderedDictionary, System.Collections.IDictionary
	{
		// Token: 0x170001EC RID: 492
		// (get) Token: 0x06000F54 RID: 3924
		[Token(Token = "0x170001EC")]
		bool IsArray { [Token(Token = "0x6000F54")] get; }

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x06000F55 RID: 3925
		[Token(Token = "0x170001ED")]
		bool IsBoolean { [Token(Token = "0x6000F55")] get; }

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x06000F56 RID: 3926
		[Token(Token = "0x170001EE")]
		bool IsDouble { [Token(Token = "0x6000F56")] get; }

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x06000F57 RID: 3927
		[Token(Token = "0x170001EF")]
		bool IsInt { [Token(Token = "0x6000F57")] get; }

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x06000F58 RID: 3928
		[Token(Token = "0x170001F0")]
		bool IsLong { [Token(Token = "0x6000F58")] get; }

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x06000F59 RID: 3929
		[Token(Token = "0x170001F1")]
		bool IsObject { [Token(Token = "0x6000F59")] get; }

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x06000F5A RID: 3930
		[Token(Token = "0x170001F2")]
		bool IsString { [Token(Token = "0x6000F5A")] get; }

		// Token: 0x06000F5B RID: 3931
		[Token(Token = "0x6000F5B")]
		bool GetBoolean();

		// Token: 0x06000F5C RID: 3932
		[Token(Token = "0x6000F5C")]
		double GetDouble();

		// Token: 0x06000F5D RID: 3933
		[Token(Token = "0x6000F5D")]
		int GetInt();

		// Token: 0x06000F5E RID: 3934
		[Token(Token = "0x6000F5E")]
		JsonType GetJsonType();

		// Token: 0x06000F5F RID: 3935
		[Token(Token = "0x6000F5F")]
		long GetLong();

		// Token: 0x06000F60 RID: 3936
		[Token(Token = "0x6000F60")]
		string GetString();

		// Token: 0x06000F61 RID: 3937
		[Token(Token = "0x6000F61")]
		void SetBoolean(bool val);

		// Token: 0x06000F62 RID: 3938
		[Token(Token = "0x6000F62")]
		void SetDouble(double val);

		// Token: 0x06000F63 RID: 3939
		[Token(Token = "0x6000F63")]
		void SetInt(int val);

		// Token: 0x06000F64 RID: 3940
		[Token(Token = "0x6000F64")]
		void SetJsonType(JsonType type);

		// Token: 0x06000F65 RID: 3941
		[Token(Token = "0x6000F65")]
		void SetLong(long val);

		// Token: 0x06000F66 RID: 3942
		[Token(Token = "0x6000F66")]
		void SetString(string val);

		// Token: 0x06000F67 RID: 3943
		[Token(Token = "0x6000F67")]
		string ToJson();

		// Token: 0x06000F68 RID: 3944
		[Token(Token = "0x6000F68")]
		void ToJson(JsonWriter writer);
	}
}
