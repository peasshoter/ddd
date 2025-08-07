using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using LitJson;

// Token: 0x02000162 RID: 354
[Token(Token = "0x2000162")]
public class UserData
{
	// Token: 0x060008FD RID: 2301 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60008FD")]
	[Address(RVA = "0x2B11C0", Offset = "0x2B01C0", VA = "0x102B11C0")]
	public static void SetUserData(JsonData data)
	{
	}

	// Token: 0x060008FE RID: 2302 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60008FE")]
	[Address(RVA = "0x2B1050", Offset = "0x2B0050", VA = "0x102B1050")]
	public static void SetBuyFolderList(JsonData data)
	{
	}

	// Token: 0x060008FF RID: 2303 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60008FF")]
	[Address(RVA = "0x1BFE80", Offset = "0x1BEE80", VA = "0x101BFE80")]
	public UserData()
	{
	}

	// Token: 0x040008E2 RID: 2274
	[Token(Token = "0x40008E2")]
	[FieldOffset(Offset = "0x0")]
	public static string coupon;

	// Token: 0x040008E3 RID: 2275
	[Token(Token = "0x40008E3")]
	[FieldOffset(Offset = "0x4")]
	public static string token;

	// Token: 0x040008E4 RID: 2276
	[Token(Token = "0x40008E4")]
	[FieldOffset(Offset = "0x8")]
	public static string mobile;

	// Token: 0x040008E5 RID: 2277
	[Token(Token = "0x40008E5")]
	[FieldOffset(Offset = "0xC")]
	public static string encrypted_email;

	// Token: 0x040008E6 RID: 2278
	[Token(Token = "0x40008E6")]
	[FieldOffset(Offset = "0x10")]
	public static string SocialLocalUserID;

	// Token: 0x040008E7 RID: 2279
	[Token(Token = "0x40008E7")]
	[FieldOffset(Offset = "0x14")]
	public static string SocialLocalUserName;

	// Token: 0x040008E8 RID: 2280
	[Token(Token = "0x40008E8")]
	[FieldOffset(Offset = "0x18")]
	public static string nickname;

	// Token: 0x040008E9 RID: 2281
	[Token(Token = "0x40008E9")]
	[FieldOffset(Offset = "0x1C")]
	public static string crackMsg;

	// Token: 0x040008EA RID: 2282
	[Token(Token = "0x40008EA")]
	[FieldOffset(Offset = "0x20")]
	public static string maxVer;

	// Token: 0x040008EB RID: 2283
	[Token(Token = "0x40008EB")]
	[FieldOffset(Offset = "0x24")]
	public static string channel;

	// Token: 0x040008EC RID: 2284
	[Token(Token = "0x40008EC")]
	[FieldOffset(Offset = "0x28")]
	public static string identifier;

	// Token: 0x040008ED RID: 2285
	[Token(Token = "0x40008ED")]
	[FieldOffset(Offset = "0x2C")]
	public static string getGoodsInfoUrl;

	// Token: 0x040008EE RID: 2286
	[Token(Token = "0x40008EE")]
	[FieldOffset(Offset = "0x30")]
	public static string PrepayOrderUrl;

	// Token: 0x040008EF RID: 2287
	[Token(Token = "0x40008EF")]
	[FieldOffset(Offset = "0x34")]
	public static string RealOrderUrl;

	// Token: 0x040008F0 RID: 2288
	[Token(Token = "0x40008F0")]
	[FieldOffset(Offset = "0x38")]
	public static System.Collections.Generic.List<JsonData> promptList;

	// Token: 0x040008F1 RID: 2289
	[Token(Token = "0x40008F1")]
	[FieldOffset(Offset = "0x3C")]
	public static JsonData clientConfig;

	// Token: 0x040008F2 RID: 2290
	[Token(Token = "0x40008F2")]
	[FieldOffset(Offset = "0x40")]
	public static System.Collections.Generic.Dictionary<string, Goods> m_Goods;

	// Token: 0x040008F3 RID: 2291
	[Token(Token = "0x40008F3")]
	[FieldOffset(Offset = "0x44")]
	public static IntCrypto userID;

	// Token: 0x040008F4 RID: 2292
	[Token(Token = "0x40008F4")]
	[FieldOffset(Offset = "0x48")]
	public static IntCrypto gold;

	// Token: 0x040008F5 RID: 2293
	[Token(Token = "0x40008F5")]
	[FieldOffset(Offset = "0x4C")]
	public static IntCrypto diamonds;

	// Token: 0x040008F6 RID: 2294
	[Token(Token = "0x40008F6")]
	[FieldOffset(Offset = "0x50")]
	public static IntCrypto exp;

	// Token: 0x040008F7 RID: 2295
	[Token(Token = "0x40008F7")]
	[FieldOffset(Offset = "0x54")]
	public static IntCrypto level;

	// Token: 0x040008F8 RID: 2296
	[Token(Token = "0x40008F8")]
	[FieldOffset(Offset = "0x58")]
	public static IntCrypto upgradExp;

	// Token: 0x040008F9 RID: 2297
	[Token(Token = "0x40008F9")]
	[FieldOffset(Offset = "0x5C")]
	public static IntCrypto exchangeGoldRate;

	// Token: 0x040008FA RID: 2298
	[Token(Token = "0x40008FA")]
	[FieldOffset(Offset = "0x60")]
	public static IntCrypto withdrawGas;

	// Token: 0x040008FB RID: 2299
	[Token(Token = "0x40008FB")]
	[FieldOffset(Offset = "0x64")]
	public static IntCrypto isActivateAccount;

	// Token: 0x040008FC RID: 2300
	[Token(Token = "0x40008FC")]
	[FieldOffset(Offset = "0x68")]
	public static FloatCrypto coin;

	// Token: 0x040008FD RID: 2301
	[Token(Token = "0x40008FD")]
	[FieldOffset(Offset = "0x6C")]
	public static FloatCrypto todayEarn;

	// Token: 0x040008FE RID: 2302
	[Token(Token = "0x40008FE")]
	[FieldOffset(Offset = "0x70")]
	public static FloatCrypto friendEarn;

	// Token: 0x040008FF RID: 2303
	[Token(Token = "0x40008FF")]
	[FieldOffset(Offset = "0x74")]
	public static FloatCrypto deviceEarn;

	// Token: 0x04000900 RID: 2304
	[Token(Token = "0x4000900")]
	[FieldOffset(Offset = "0x78")]
	public static LongCrypto vipend;

	// Token: 0x04000901 RID: 2305
	[Token(Token = "0x4000901")]
	[FieldOffset(Offset = "0x7C")]
	public static BoolCrypto isVIP;

	// Token: 0x04000902 RID: 2306
	[Token(Token = "0x4000902")]
	[FieldOffset(Offset = "0x80")]
	public static BoolCrypto isShowCoupon;

	// Token: 0x04000903 RID: 2307
	[Token(Token = "0x4000903")]
	[FieldOffset(Offset = "0x84")]
	public static BoolCrypto isShowGoods;

	// Token: 0x04000904 RID: 2308
	[Token(Token = "0x4000904")]
	[FieldOffset(Offset = "0x88")]
	public static BoolCrypto isAppleAudit;

	// Token: 0x04000905 RID: 2309
	[Token(Token = "0x4000905")]
	[FieldOffset(Offset = "0x8C")]
	public static BoolCrypto isVipPkgNeedVipUser;

	// Token: 0x04000906 RID: 2310
	[Token(Token = "0x4000906")]
	[FieldOffset(Offset = "0x90")]
	public static BoolCrypto isShowVIPFlag;

	// Token: 0x04000907 RID: 2311
	[Token(Token = "0x4000907")]
	[FieldOffset(Offset = "0x94")]
	public static BoolCrypto isVerifyCode;

	// Token: 0x04000908 RID: 2312
	[Token(Token = "0x4000908")]
	[FieldOffset(Offset = "0x98")]
	public static BoolCrypto verUpdateFlag;

	// Token: 0x04000909 RID: 2313
	[Token(Token = "0x4000909")]
	[FieldOffset(Offset = "0x9C")]
	public static System.Collections.Generic.Dictionary<int, string> purchasedSongPkgList;

	// Token: 0x0400090A RID: 2314
	[Token(Token = "0x400090A")]
	[FieldOffset(Offset = "0xA0")]
	public static PlayerRecord playerRecord;

	// Token: 0x0400090B RID: 2315
	[Token(Token = "0x400090B")]
	[FieldOffset(Offset = "0xA4")]
	public static int appVersion;
}
