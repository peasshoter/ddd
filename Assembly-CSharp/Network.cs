using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using LitJson;
using UnityEngine;

// Token: 0x020000CA RID: 202
[Token(Token = "0x20000CA")]
public class Network : MonoBehaviour
{
	// Token: 0x060004DB RID: 1243 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004DB")]
	[Address(RVA = "0x261620", Offset = "0x260620", VA = "0x10261620")]
	private void Awake()
	{
	}

	// Token: 0x060004DC RID: 1244 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004DC")]
	[Address(RVA = "0x26D880", Offset = "0x26C880", VA = "0x1026D880")]
	public static void _FixedUpdate()
	{
	}

	// Token: 0x060004DD RID: 1245 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004DD")]
	[Address(RVA = "0x26CCE0", Offset = "0x26BCE0", VA = "0x1026CCE0")]
	public static void Send(JsonData sendData)
	{
	}

	// Token: 0x060004DE RID: 1246 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004DE")]
	[Address(RVA = "0x26D4C0", Offset = "0x26C4C0", VA = "0x1026D4C0")]
	public static void SocketClose()
	{
	}

	// Token: 0x060004DF RID: 1247 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004DF")]
	[Address(RVA = "0x263770", Offset = "0x262770", VA = "0x10263770")]
	public static void Connect()
	{
	}

	// Token: 0x060004E0 RID: 1248 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004E0")]
	[Address(RVA = "0x264DB0", Offset = "0x263DB0", VA = "0x10264DB0")]
	private void Reconnect()
	{
	}

	// Token: 0x060004E1 RID: 1249 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004E1")]
	[Address(RVA = "0x264AB0", Offset = "0x263AB0", VA = "0x10264AB0")]
	public static void Logout()
	{
	}

	// Token: 0x060004E2 RID: 1250 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004E2")]
	[Address(RVA = "0x264700", Offset = "0x263700", VA = "0x10264700")]
	public static void Login(string SocialLocalUserID = "")
	{
	}

	// Token: 0x060004E3 RID: 1251 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004E3")]
	[Address(RVA = "0x263AD0", Offset = "0x262AD0", VA = "0x10263AD0")]
	public static void GetGameConfig()
	{
	}

	// Token: 0x060004E4 RID: 1252 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004E4")]
	[Address(RVA = "0x2632B0", Offset = "0x2622B0", VA = "0x102632B0")]
	private static void CheckUpdate()
	{
	}

	// Token: 0x060004E5 RID: 1253 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004E5")]
	[Address(RVA = "0x263C10", Offset = "0x262C10", VA = "0x10263C10")]
	public static void GetGoodsInfo()
	{
	}

	// Token: 0x060004E6 RID: 1254 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004E6")]
	[Address(RVA = "0x26D560", Offset = "0x26C560", VA = "0x1026D560")]
	public static void StartGame(GameRunConfig config)
	{
	}

	// Token: 0x060004E7 RID: 1255 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004E7")]
	[Address(RVA = "0x26CEE0", Offset = "0x26BEE0", VA = "0x1026CEE0")]
	public static void Settlement(Folder songInfo, PlayerData data, float gameTime, bool isCheat)
	{
	}

	// Token: 0x060004E8 RID: 1256 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004E8")]
	[Address(RVA = "0x262A00", Offset = "0x261A00", VA = "0x10262A00")]
	public static void BindMobile(string mobile, string removeFrist = "false")
	{
	}

	// Token: 0x060004E9 RID: 1257 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004E9")]
	[Address(RVA = "0x262720", Offset = "0x261720", VA = "0x10262720")]
	public static void BindCoupon(string coupon)
	{
	}

	// Token: 0x060004EA RID: 1258 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004EA")]
	[Address(RVA = "0x262890", Offset = "0x261890", VA = "0x10262890")]
	public static void BindLicense(string license)
	{
	}

	// Token: 0x060004EB RID: 1259 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004EB")]
	[Address(RVA = "0x26CD70", Offset = "0x26BD70", VA = "0x1026CD70")]
	public static void SetNickname(string nickname, string email = "")
	{
	}

	// Token: 0x060004EC RID: 1260 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004EC")]
	[Address(RVA = "0x264250", Offset = "0x263250", VA = "0x10264250")]
	public static void GetUserData()
	{
	}

	// Token: 0x060004ED RID: 1261 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004ED")]
	[Address(RVA = "0x2637D0", Offset = "0x2627D0", VA = "0x102637D0")]
	public static void ExchangeGold(int diamonds)
	{
	}

	// Token: 0x060004EE RID: 1262 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004EE")]
	[Address(RVA = "0x262EB0", Offset = "0x261EB0", VA = "0x10262EB0")]
	public static void BuySongPackage(int songPkgID)
	{
	}

	// Token: 0x060004EF RID: 1263 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004EF")]
	[Address(RVA = "0x263D50", Offset = "0x262D50", VA = "0x10263D50")]
	public static void GetRankList(string type)
	{
	}

	// Token: 0x060004F0 RID: 1264 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004F0")]
	[Address(RVA = "0x264390", Offset = "0x263390", VA = "0x10264390")]
	public static void IosCheckReceipt(string receiptData)
	{
	}

	// Token: 0x060004F1 RID: 1265 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004F1")]
	[Address(RVA = "0x264520", Offset = "0x263520", VA = "0x10264520")]
	public static void IosDeliverOrder(string productIdentifier, string transactionIdentifier, string transactionDate, string applicationUsername)
	{
	}

	// Token: 0x060004F2 RID: 1266 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004F2")]
	[Address(RVA = "0x263600", Offset = "0x262600", VA = "0x10263600")]
	public static void ClearVIP()
	{
	}

	// Token: 0x060004F3 RID: 1267 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004F3")]
	[Address(RVA = "0x263940", Offset = "0x262940", VA = "0x10263940")]
	public static void FeedbackError(string err, string trace)
	{
	}

	// Token: 0x060004F4 RID: 1268 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004F4")]
	[Address(RVA = "0x26CB50", Offset = "0x26BB50", VA = "0x1026CB50")]
	public static void SendChatMsg(string nickname, string msg)
	{
	}

	// Token: 0x060004F5 RID: 1269 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004F5")]
	[Address(RVA = "0x262B70", Offset = "0x261B70", VA = "0x10262B70")]
	public static void BlockchainActivateAccount(string email, string friendUID)
	{
	}

	// Token: 0x060004F6 RID: 1270 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004F6")]
	[Address(RVA = "0x262D00", Offset = "0x261D00", VA = "0x10262D00")]
	public static void BlockchainWithdraw(string address, string number, string email)
	{
	}

	// Token: 0x060004F7 RID: 1271 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004F7")]
	[Address(RVA = "0x264C20", Offset = "0x263C20", VA = "0x10264C20")]
	public static void QuitCurrentAccount(bool deleteAccount = false)
	{
	}

	// Token: 0x060004F8 RID: 1272 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004F8")]
	[Address(RVA = "0x263EC0", Offset = "0x262EC0", VA = "0x10263EC0")]
	public static void GetSongRankList(int songID)
	{
	}

	// Token: 0x060004F9 RID: 1273 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004F9")]
	[Address(RVA = "0x264E10", Offset = "0x263E10", VA = "0x10264E10")]
	public static void RequestVerifyCode()
	{
	}

	// Token: 0x060004FA RID: 1274 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004FA")]
	[Address(RVA = "0x264F90", Offset = "0x263F90", VA = "0x10264F90")]
	public static void RequestVerify(int code)
	{
	}

	// Token: 0x060004FB RID: 1275 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004FB")]
	[Address(RVA = "0x26B210", Offset = "0x26A210", VA = "0x1026B210")]
	private static void RespConnected(string data)
	{
	}

	// Token: 0x060004FC RID: 1276 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004FC")]
	[Address(RVA = "0x26B110", Offset = "0x26A110", VA = "0x1026B110")]
	private static void RespConnectFailed(string data)
	{
	}

	// Token: 0x060004FD RID: 1277 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004FD")]
	[Address(RVA = "0x26B270", Offset = "0x26A270", VA = "0x1026B270")]
	private static void RespDisconnect(string data)
	{
	}

	// Token: 0x060004FE RID: 1278 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004FE")]
	[Address(RVA = "0x26B310", Offset = "0x26A310", VA = "0x1026B310")]
	private static void RespError(string data)
	{
	}

	// Token: 0x060004FF RID: 1279 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004FF")]
	[Address(RVA = "0x26B5C0", Offset = "0x26A5C0", VA = "0x1026B5C0")]
	private static void RespLogin(string data)
	{
	}

	// Token: 0x06000500 RID: 1280 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000500")]
	[Address(RVA = "0x268150", Offset = "0x267150", VA = "0x10268150")]
	private static void ResGetGameConfig(string data)
	{
	}

	// Token: 0x06000501 RID: 1281 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000501")]
	[Address(RVA = "0x26B020", Offset = "0x26A020", VA = "0x1026B020")]
	private static void RespCheckUpdate(string data)
	{
	}

	// Token: 0x06000502 RID: 1282 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000502")]
	[Address(RVA = "0x263040", Offset = "0x262040", VA = "0x10263040")]
	private static void CheckClientConfig()
	{
	}

	// Token: 0x06000503 RID: 1283 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000503")]
	[Address(RVA = "0x268730", Offset = "0x267730", VA = "0x10268730")]
	private static void ResGetGoodsInfo(string data)
	{
	}

	// Token: 0x06000504 RID: 1284 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000504")]
	[Address(RVA = "0x26B430", Offset = "0x26A430", VA = "0x1026B430")]
	private static void RespGetUserData(string data)
	{
	}

	// Token: 0x06000505 RID: 1285 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000505")]
	[Address(RVA = "0x26C1E0", Offset = "0x26B1E0", VA = "0x1026C1E0")]
	private static void RespStartGame(string data)
	{
	}

	// Token: 0x06000506 RID: 1286 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000506")]
	[Address(RVA = "0x26A780", Offset = "0x269780", VA = "0x1026A780")]
	private static void ResSettlement(string data)
	{
	}

	// Token: 0x06000507 RID: 1287 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000507")]
	[Address(RVA = "0x265F90", Offset = "0x264F90", VA = "0x10265F90")]
	private static void ResBindMobile(string data)
	{
	}

	// Token: 0x06000508 RID: 1288 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000508")]
	[Address(RVA = "0x265130", Offset = "0x264130", VA = "0x10265130")]
	private static void ResBindCoupon(string data)
	{
	}

	// Token: 0x06000509 RID: 1289 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000509")]
	[Address(RVA = "0x265880", Offset = "0x264880", VA = "0x10265880")]
	private static void ResBindLicense(string data)
	{
	}

	// Token: 0x0600050A RID: 1290 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600050A")]
	[Address(RVA = "0x26A3C0", Offset = "0x2693C0", VA = "0x1026A3C0")]
	private static void ResSetNickname(string data)
	{
	}

	// Token: 0x0600050B RID: 1291 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600050B")]
	[Address(RVA = "0x267BE0", Offset = "0x266BE0", VA = "0x10267BE0")]
	private static void ResExchangeGold(string data)
	{
	}

	// Token: 0x0600050C RID: 1292 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600050C")]
	[Address(RVA = "0x267420", Offset = "0x266420", VA = "0x10267420")]
	private static void ResBuySongPackage(string data)
	{
	}

	// Token: 0x0600050D RID: 1293 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600050D")]
	[Address(RVA = "0x268D80", Offset = "0x267D80", VA = "0x10268D80")]
	private static void ResGetRankList(string data)
	{
	}

	// Token: 0x0600050E RID: 1294 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600050E")]
	[Address(RVA = "0x2693F0", Offset = "0x2683F0", VA = "0x102693F0")]
	private static void ResIosCheckReceipt(string data)
	{
	}

	// Token: 0x0600050F RID: 1295 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600050F")]
	[Address(RVA = "0x2697B0", Offset = "0x2687B0", VA = "0x102697B0")]
	private static void ResIosIosDeliverOrder(string data)
	{
	}

	// Token: 0x06000510 RID: 1296 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000510")]
	[Address(RVA = "0x267FD0", Offset = "0x266FD0", VA = "0x10267FD0")]
	private static void ResFeedbackError(string data)
	{
	}

	// Token: 0x06000511 RID: 1297 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000511")]
	[Address(RVA = "0x266550", Offset = "0x265550", VA = "0x10266550")]
	private static void ResBlockchainActivateAccount(string data)
	{
	}

	// Token: 0x06000512 RID: 1298 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000512")]
	[Address(RVA = "0x266B00", Offset = "0x265B00", VA = "0x10266B00")]
	private static void ResBlockchainWithdraw(string data)
	{
	}

	// Token: 0x06000513 RID: 1299 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000513")]
	[Address(RVA = "0x269AD0", Offset = "0x268AD0", VA = "0x10269AD0")]
	private static void ResQuitCurrentAccount(string data)
	{
	}

	// Token: 0x06000514 RID: 1300 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000514")]
	[Address(RVA = "0x269050", Offset = "0x268050", VA = "0x10269050")]
	private static void ResGetSongRankList(string data)
	{
	}

	// Token: 0x06000515 RID: 1301 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000515")]
	[Address(RVA = "0x26AB60", Offset = "0x269B60", VA = "0x1026AB60")]
	private static void ResSongPackageInfo(string data)
	{
	}

	// Token: 0x06000516 RID: 1302 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000516")]
	[Address(RVA = "0x269DA0", Offset = "0x268DA0", VA = "0x10269DA0")]
	private static void ResRequestVerifyCode(string data)
	{
	}

	// Token: 0x06000517 RID: 1303 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000517")]
	[Address(RVA = "0x269F50", Offset = "0x268F50", VA = "0x10269F50")]
	private static void ResRequestVerify(string data)
	{
	}

	// Token: 0x06000518 RID: 1304 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000518")]
	[Address(RVA = "0x267890", Offset = "0x266890", VA = "0x10267890")]
	private static void ResClearVIP(string data)
	{
	}

	// Token: 0x06000519 RID: 1305 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000519")]
	[Address(RVA = "0x1C0B60", Offset = "0x1BFB60", VA = "0x101C0B60")]
	public Network()
	{
	}

	// Token: 0x04000526 RID: 1318
	[Token(Token = "0x4000526")]
	[FieldOffset(Offset = "0x0")]
	private static Network m_Instance;

	// Token: 0x04000527 RID: 1319
	[Token(Token = "0x4000527")]
	[FieldOffset(Offset = "0x4")]
	private static SocketClient4 tcpSocket;

	// Token: 0x04000528 RID: 1320
	[Token(Token = "0x4000528")]
	[FieldOffset(Offset = "0x8")]
	private static float m_HeartBeatTimer;

	// Token: 0x04000529 RID: 1321
	[Token(Token = "0x4000529")]
	[FieldOffset(Offset = "0xC")]
	private static bool autoReconnect;

	// Token: 0x0400052A RID: 1322
	[Token(Token = "0x400052A")]
	[FieldOffset(Offset = "0xD")]
	private static bool flagReconnect;

	// Token: 0x0400052B RID: 1323
	[Token(Token = "0x400052B")]
	[FieldOffset(Offset = "0xE")]
	private static bool isBuySongPackage;

	// Token: 0x0400052C RID: 1324
	[Token(Token = "0x400052C")]
	[FieldOffset(Offset = "0x10")]
	private static float m_CheckUpdateRound;

	// Token: 0x0400052D RID: 1325
	[Token(Token = "0x400052D")]
	[FieldOffset(Offset = "0x14")]
	private static float m_CheckUpdateTimer;

	// Token: 0x0400052E RID: 1326
	[Token(Token = "0x400052E")]
	[FieldOffset(Offset = "0x18")]
	private static BoolCrypto m_ForceExit;

	// Token: 0x0400052F RID: 1327
	[Token(Token = "0x400052F")]
	[FieldOffset(Offset = "0x1C")]
	public static bool m_LoginWorkflowIsDone;

	// Token: 0x04000530 RID: 1328
	[Token(Token = "0x4000530")]
	[FieldOffset(Offset = "0x20")]
	public static GameRunConfig m_CurrentSong;

	// Token: 0x04000531 RID: 1329
	[Token(Token = "0x4000531")]
	[FieldOffset(Offset = "0x24")]
	public static System.Collections.Generic.Dictionary<int, System.Collections.Generic.KeyValuePair<float, JsonData>> m_SongRankData;
}
