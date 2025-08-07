using System;
using System.Collections;
using System.Collections.Generic;
using DTXLite;
using Il2CppDummyDll;
using UnityEngine;

// Token: 0x0200005A RID: 90
[Token(Token = "0x200005A")]
public class GameRun
{
	// Token: 0x17000027 RID: 39
	// (get) Token: 0x060001E0 RID: 480 RVA: 0x00002640 File Offset: 0x00000840
	[Token(Token = "0x17000027")]
	public int TotalOffset_ms
	{
		[Token(Token = "0x60001E0")]
		[Address(RVA = "0x1DD0B0", Offset = "0x1DC0B0", VA = "0x101DD0B0")]
		get
		{
			return 0;
		}
	}

	// Token: 0x17000028 RID: 40
	// (get) Token: 0x060001E2 RID: 482 RVA: 0x00002658 File Offset: 0x00000858
	// (set) Token: 0x060001E1 RID: 481 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x17000028")]
	public GameState GameState
	{
		[Token(Token = "0x60001E2")]
		[Address(RVA = "0x1DD0A0", Offset = "0x1DC0A0", VA = "0x101DD0A0")]
		get
		{
			return GameState.Playing;
		}
		[Token(Token = "0x60001E1")]
		[Address(RVA = "0x1DD0C0", Offset = "0x1DC0C0", VA = "0x101DD0C0")]
		set
		{
		}
	}

	// Token: 0x060001E3 RID: 483 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001E3")]
	[Address(RVA = "0x1DCA70", Offset = "0x1DBA70", VA = "0x101DCA70")]
	public GameRun(GameRunConfig config)
	{
	}

	// Token: 0x060001E4 RID: 484 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001E4")]
	[Address(RVA = "0x1D9730", Offset = "0x1D8730", VA = "0x101D9730")]
	public void Destroy()
	{
	}

	// Token: 0x060001E5 RID: 485 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001E5")]
	[Address(RVA = "0x1DA680", Offset = "0x1D9680", VA = "0x101DA680")]
	public void Init()
	{
	}

	// Token: 0x060001E6 RID: 486 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001E6")]
	[Address(RVA = "0x1D8B80", Offset = "0x1D7B80", VA = "0x101D8B80")]
	public void AddLogic(LogicType type, BaseGameLogic logic)
	{
	}

	// Token: 0x060001E7 RID: 487 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001E7")]
	[Address(RVA = "0x1DC650", Offset = "0x1DB650", VA = "0x101DC650")]
	public void _Update()
	{
	}

	// Token: 0x060001E8 RID: 488 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001E8")]
	[Address(RVA = "0x1DC3B0", Offset = "0x1DB3B0", VA = "0x101DC3B0")]
	public void _FixedUpdate()
	{
	}

	// Token: 0x060001E9 RID: 489 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001E9")]
	[Address(RVA = "0x1D9960", Offset = "0x1D8960", VA = "0x101D9960")]
	public void GameExit()
	{
	}

	// Token: 0x060001EA RID: 490 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001EA")]
	[Address(RVA = "0x1DA140", Offset = "0x1D9140", VA = "0x101DA140")]
	public void GameStart()
	{
	}

	// Token: 0x060001EB RID: 491 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001EB")]
	[Address(RVA = "0x1D9950", Offset = "0x1D8950", VA = "0x101D9950")]
	public void GameBlockPause(bool pause)
	{
	}

	// Token: 0x060001EC RID: 492 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001EC")]
	[Address(RVA = "0x1D9D40", Offset = "0x1D8D40", VA = "0x101D9D40")]
	public void GamePause(bool pause)
	{
	}

	// Token: 0x060001ED RID: 493 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001ED")]
	[Address(RVA = "0x1DA480", Offset = "0x1D9480", VA = "0x101DA480")]
	public void GameStop()
	{
	}

	// Token: 0x060001EE RID: 494 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001EE")]
	[Address(RVA = "0x1DC080", Offset = "0x1DB080", VA = "0x101DC080")]
	public void SetScrollSpeed(float speed)
	{
	}

	// Token: 0x060001EF RID: 495 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001EF")]
	[Address(RVA = "0x1DBDB0", Offset = "0x1DADB0", VA = "0x101DBDB0")]
	public void SetGameSpeed(float speed)
	{
	}

	// Token: 0x060001F0 RID: 496 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001F0")]
	[Address(RVA = "0x1D8980", Offset = "0x1D7980", VA = "0x101D8980")]
	public void AddBgmOffset(int offset_ms)
	{
	}

	// Token: 0x060001F1 RID: 497 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001F1")]
	[Address(RVA = "0x1DBD10", Offset = "0x1DAD10", VA = "0x101DBD10")]
	public void SetBlueBG(bool on)
	{
	}

	// Token: 0x060001F2 RID: 498 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001F2")]
	[Address(RVA = "0x1DC220", Offset = "0x1DB220", VA = "0x101DC220")]
	public void SetVolume(float t)
	{
	}

	// Token: 0x060001F3 RID: 499 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001F3")]
	[Address(RVA = "0x1DBD20", Offset = "0x1DAD20", VA = "0x101DBD20")]
	public void SetEffectVolume(float t)
	{
	}

	// Token: 0x060001F4 RID: 500 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001F4")]
	[Address(RVA = "0x1DBB40", Offset = "0x1DAB40", VA = "0x101DBB40")]
	public void SetBgmVolume(float t)
	{
	}

	// Token: 0x060001F5 RID: 501 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001F5")]
	[Address(RVA = "0x1DBAA0", Offset = "0x1DAAA0", VA = "0x101DBAA0")]
	public void SetBgmMute()
	{
	}

	// Token: 0x060001F6 RID: 502 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001F6")]
	[Address(RVA = "0x1DBBD0", Offset = "0x1DABD0", VA = "0x101DBBD0")]
	public void SetBlind(bool isOn, bool b_solo, bool b_mute, bool b_metronome)
	{
	}

	// Token: 0x060001F7 RID: 503 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001F7")]
	[Address(RVA = "0x1DC170", Offset = "0x1DB170", VA = "0x101DC170")]
	public void SetSolo(bool isOn)
	{
	}

	// Token: 0x060001F8 RID: 504 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001F8")]
	[Address(RVA = "0x1DBFA0", Offset = "0x1DAFA0", VA = "0x101DBFA0")]
	public void SetMute(bool isOn)
	{
	}

	// Token: 0x060001F9 RID: 505 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001F9")]
	[Address(RVA = "0x1DB210", Offset = "0x1DA210", VA = "0x101DB210")]
	public void OnMetronome(bool isOn)
	{
	}

	// Token: 0x060001FA RID: 506 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001FA")]
	[Address(RVA = "0x1DACD0", Offset = "0x1D9CD0", VA = "0x101DACD0")]
	public void OnAutoPlay(bool isAuto)
	{
	}

	// Token: 0x060001FB RID: 507 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001FB")]
	[Address(RVA = "0x1DBFB0", Offset = "0x1DAFB0", VA = "0x101DBFB0")]
	public void SetPointer(bool isOn)
	{
	}

	// Token: 0x060001FC RID: 508 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001FC")]
	[Address(RVA = "0x1DC070", Offset = "0x1DB070", VA = "0x101DC070")]
	public void SetRedDot(bool isOn)
	{
	}

	// Token: 0x060001FD RID: 509 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001FD")]
	[Address(RVA = "0x1DB990", Offset = "0x1DA990", VA = "0x101DB990")]
	public void SetABLoop(bool isOn)
	{
	}

	// Token: 0x060001FE RID: 510 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001FE")]
	[Address(RVA = "0x1DB110", Offset = "0x1DA110", VA = "0x101DB110")]
	public void OnFlip()
	{
	}

	// Token: 0x060001FF RID: 511 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001FF")]
	[Address(RVA = "0x1DB410", Offset = "0x1DA410", VA = "0x101DB410")]
	public void OnWriting()
	{
	}

	// Token: 0x06000200 RID: 512 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000200")]
	[Address(RVA = "0x1DAC30", Offset = "0x1D9C30", VA = "0x101DAC30")]
	public void On3D()
	{
	}

	// Token: 0x06000201 RID: 513 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000201")]
	[Address(RVA = "0x1DB3B0", Offset = "0x1DA3B0", VA = "0x101DB3B0")]
	public void OnTest()
	{
	}

	// Token: 0x06000202 RID: 514 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000202")]
	[Address(RVA = "0x1DAE10", Offset = "0x1D9E10", VA = "0x101DAE10")]
	public void OnChangeGameViewMode(GameViewMode mode)
	{
	}

	// Token: 0x06000203 RID: 515 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000203")]
	[Address(RVA = "0x1DB2A0", Offset = "0x1DA2A0", VA = "0x101DB2A0")]
	public void OnPadEvent(EInputDevice type, int deviceID, STInputEvent evt)
	{
	}

	// Token: 0x06000204 RID: 516 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000204")]
	[Address(RVA = "0x1DB220", Offset = "0x1DA220", VA = "0x101DB220")]
	public void OnMidiEvent(EInputDevice type, int deviceID, STInputEvent evt)
	{
	}

	// Token: 0x06000205 RID: 517 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000205")]
	[Address(RVA = "0x1DB610", Offset = "0x1DA610", VA = "0x101DB610")]
	public void RegeisterEvents(InstrumentType type)
	{
	}

	// Token: 0x06000206 RID: 518 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000206")]
	[Address(RVA = "0x1DB730", Offset = "0x1DA730", VA = "0x101DB730")]
	public void RemoveEvents(InstrumentType type)
	{
	}

	// Token: 0x06000207 RID: 519 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000207")]
	[Address(RVA = "0x1D9890", Offset = "0x1D8890", VA = "0x101D9890")]
	public static void EnterGameScene(GameRunConfig config)
	{
	}

	// Token: 0x06000208 RID: 520 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x6000208")]
	[Address(RVA = "0x1DC350", Offset = "0x1DB350", VA = "0x101DC350")]
	private static System.Collections.IEnumerator StartGame(GameRunConfig config)
	{
		return null;
	}

	// Token: 0x06000209 RID: 521 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x6000209")]
	[Address(RVA = "0x1D9250", Offset = "0x1D8250", VA = "0x101D9250")]
	public static BaseScene CreateGameScene(int scene, GameRun gameRun, GameRunConfig config)
	{
		return null;
	}

	// Token: 0x0600020A RID: 522 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600020A")]
	[Address(RVA = "0x1D95C0", Offset = "0x1D85C0", VA = "0x101D95C0")]
	public static void CreateStaffScene(GameRun run, GameRunConfig config)
	{
	}

	// Token: 0x17000029 RID: 41
	// (get) Token: 0x0600020B RID: 523 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x17000029")]
	public PlayerData CurrentPlayerData
	{
		[Token(Token = "0x600020B")]
		[Address(RVA = "0x1DD030", Offset = "0x1DC030", VA = "0x101DD030")]
		get
		{
			return null;
		}
	}

	// Token: 0x0600020C RID: 524 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600020C")]
	[Address(RVA = "0x1DB850", Offset = "0x1DA850", VA = "0x101DB850")]
	public void ResetPlayerData(int drumTotalNum)
	{
	}

	// Token: 0x0600020D RID: 525 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600020D")]
	[Address(RVA = "0x1D8EC0", Offset = "0x1D7EC0", VA = "0x101D8EC0")]
	public void CalculatePlayerScore(int deviceID, CChip chip, Judge judge)
	{
	}

	// Token: 0x0600020E RID: 526 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600020E")]
	[Address(RVA = "0x1D8BD0", Offset = "0x1D7BD0", VA = "0x101D8BD0")]
	public void CalcAccurate(int deviceID, CChip chip, float time_ms)
	{
	}

	// Token: 0x0600020F RID: 527 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600020F")]
	[Address(RVA = "0x1D8E30", Offset = "0x1D7E30", VA = "0x101D8E30")]
	public void CalcStable(int deviceID, float time_ms)
	{
	}

	// Token: 0x06000210 RID: 528 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000210")]
	[Address(RVA = "0x1D8A40", Offset = "0x1D7A40", VA = "0x101D8A40")]
	public void AddHitChip(int deviceID, int chipIdx)
	{
	}

	// Token: 0x06000211 RID: 529 RVA: 0x00002670 File Offset: 0x00000870
	[Token(Token = "0x6000211")]
	[Address(RVA = "0x1D91A0", Offset = "0x1D81A0", VA = "0x101D91A0")]
	public bool ContainsHitChip(int deviceID, int chipIdx)
	{
		return default(bool);
	}

	// Token: 0x040001C6 RID: 454
	[Token(Token = "0x40001C6")]
	public const float SCROLL_FACTOR = 0.00164531241f;

	// Token: 0x040001C7 RID: 455
	[Token(Token = "0x40001C7")]
	[FieldOffset(Offset = "0x8")]
	public System.Collections.Generic.Dictionary<LogicType, BaseGameLogic> m_GameLogic;

	// Token: 0x040001C8 RID: 456
	[Token(Token = "0x40001C8")]
	[FieldOffset(Offset = "0xC")]
	public SongFile songFile;

	// Token: 0x040001C9 RID: 457
	[Token(Token = "0x40001C9")]
	[FieldOffset(Offset = "0x10")]
	public InstrumentType instrumentType;

	// Token: 0x040001CA RID: 458
	[Token(Token = "0x40001CA")]
	[FieldOffset(Offset = "0x14")]
	public Folder songInfo;

	// Token: 0x040001CB RID: 459
	[Token(Token = "0x40001CB")]
	[FieldOffset(Offset = "0x18")]
	public int bgmOffsetGobal_ms;

	// Token: 0x040001CC RID: 460
	[Token(Token = "0x40001CC")]
	[FieldOffset(Offset = "0x1C")]
	public int bgmOffset_ms;

	// Token: 0x040001CD RID: 461
	[Token(Token = "0x40001CD")]
	[FieldOffset(Offset = "0x20")]
	public int midiInOffset_ms;

	// Token: 0x040001CE RID: 462
	[Token(Token = "0x40001CE")]
	[FieldOffset(Offset = "0x24")]
	public int startBar;

	// Token: 0x040001CF RID: 463
	[Token(Token = "0x40001CF")]
	[FieldOffset(Offset = "0x28")]
	public int endBar;

	// Token: 0x040001D0 RID: 464
	[Token(Token = "0x40001D0")]
	[FieldOffset(Offset = "0x2C")]
	public int firstNoteExistBar;

	// Token: 0x040001D1 RID: 465
	[Token(Token = "0x40001D1")]
	[FieldOffset(Offset = "0x30")]
	public GameViewMode gameViewMode;

	// Token: 0x040001D2 RID: 466
	[Token(Token = "0x40001D2")]
	[FieldOffset(Offset = "0x34")]
	public float BPM;

	// Token: 0x040001D3 RID: 467
	[Token(Token = "0x40001D3")]
	[FieldOffset(Offset = "0x38")]
	public float gameSpeed;

	// Token: 0x040001D4 RID: 468
	[Token(Token = "0x40001D4")]
	[FieldOffset(Offset = "0x3C")]
	public float volume;

	// Token: 0x040001D5 RID: 469
	[Token(Token = "0x40001D5")]
	[FieldOffset(Offset = "0x40")]
	public bool isBlueBG;

	// Token: 0x040001D6 RID: 470
	[Token(Token = "0x40001D6")]
	[FieldOffset(Offset = "0x41")]
	public bool isPointer;

	// Token: 0x040001D7 RID: 471
	[Token(Token = "0x40001D7")]
	[FieldOffset(Offset = "0x42")]
	public bool isRedDot;

	// Token: 0x040001D8 RID: 472
	[Token(Token = "0x40001D8")]
	[FieldOffset(Offset = "0x43")]
	public bool isABLoop;

	// Token: 0x040001D9 RID: 473
	[Token(Token = "0x40001D9")]
	[FieldOffset(Offset = "0x44")]
	public bool isCMD;

	// Token: 0x040001DA RID: 474
	[Token(Token = "0x40001DA")]
	[FieldOffset(Offset = "0x45")]
	public bool isAutoPlay;

	// Token: 0x040001DB RID: 475
	[Token(Token = "0x40001DB")]
	[FieldOffset(Offset = "0x46")]
	public bool isBgmMute;

	// Token: 0x040001DC RID: 476
	[Token(Token = "0x40001DC")]
	[FieldOffset(Offset = "0x47")]
	public bool isMute;

	// Token: 0x040001DD RID: 477
	[Token(Token = "0x40001DD")]
	[FieldOffset(Offset = "0x48")]
	public bool isMetronome;

	// Token: 0x040001DE RID: 478
	[Token(Token = "0x40001DE")]
	[FieldOffset(Offset = "0x49")]
	public bool isBlind;

	// Token: 0x040001DF RID: 479
	[Token(Token = "0x40001DF")]
	[FieldOffset(Offset = "0x4A")]
	public bool isSolo;

	// Token: 0x040001E0 RID: 480
	[Token(Token = "0x40001E0")]
	[FieldOffset(Offset = "0x4B")]
	public bool isEnd;

	// Token: 0x040001E1 RID: 481
	[Token(Token = "0x40001E1")]
	[FieldOffset(Offset = "0x4C")]
	public bool isStaffEnd;

	// Token: 0x040001E2 RID: 482
	[Token(Token = "0x40001E2")]
	[FieldOffset(Offset = "0x4D")]
	public bool isEnableEndGame;

	// Token: 0x040001E3 RID: 483
	[Token(Token = "0x40001E3")]
	[FieldOffset(Offset = "0x4E")]
	public bool isLoopPlay;

	// Token: 0x040001E4 RID: 484
	[Token(Token = "0x40001E4")]
	[FieldOffset(Offset = "0x4F")]
	public bool isShowSettlement;

	// Token: 0x040001E5 RID: 485
	[Token(Token = "0x40001E5")]
	[FieldOffset(Offset = "0x50")]
	public bool isFlip;

	// Token: 0x040001E6 RID: 486
	[Token(Token = "0x40001E6")]
	[FieldOffset(Offset = "0x51")]
	public bool isWriting;

	// Token: 0x040001E7 RID: 487
	[Token(Token = "0x40001E7")]
	[FieldOffset(Offset = "0x52")]
	public bool isTouch;

	// Token: 0x040001E8 RID: 488
	[Token(Token = "0x40001E8")]
	[FieldOffset(Offset = "0x53")]
	public bool isNoBG;

	// Token: 0x040001E9 RID: 489
	[Token(Token = "0x40001E9")]
	[FieldOffset(Offset = "0x54")]
	public bool is3D;

	// Token: 0x040001EA RID: 490
	[Token(Token = "0x40001EA")]
	[FieldOffset(Offset = "0x55")]
	public bool isBlockPause;

	// Token: 0x040001EB RID: 491
	[Token(Token = "0x40001EB")]
	[FieldOffset(Offset = "0x56")]
	public bool isCheat;

	// Token: 0x040001EC RID: 492
	[Token(Token = "0x40001EC")]
	[FieldOffset(Offset = "0x57")]
	public bool isPK;

	// Token: 0x040001ED RID: 493
	[Token(Token = "0x40001ED")]
	[FieldOffset(Offset = "0x58")]
	public bool isShowBarLine;

	// Token: 0x040001EE RID: 494
	[Token(Token = "0x40001EE")]
	[FieldOffset(Offset = "0x59")]
	public bool isShowLaneLine;

	// Token: 0x040001EF RID: 495
	[Token(Token = "0x40001EF")]
	[FieldOffset(Offset = "0x5A")]
	public bool isShowBgMask;

	// Token: 0x040001F0 RID: 496
	[Token(Token = "0x40001F0")]
	[FieldOffset(Offset = "0x5B")]
	public bool isStrictHH;

	// Token: 0x040001F1 RID: 497
	[Token(Token = "0x40001F1")]
	[FieldOffset(Offset = "0x5C")]
	public bool isSkipEmptyBar;

	// Token: 0x040001F2 RID: 498
	[Token(Token = "0x40001F2")]
	[FieldOffset(Offset = "0x60")]
	public BoolCrypto isEnableChangeToStaff;

	// Token: 0x040001F3 RID: 499
	[Token(Token = "0x40001F3")]
	[FieldOffset(Offset = "0x64")]
	public System.Collections.Generic.Dictionary<int, Sprite> m_BGAList;

	// Token: 0x040001F4 RID: 500
	[Token(Token = "0x40001F4")]
	[FieldOffset(Offset = "0x68")]
	public System.Collections.Generic.List<ELane> openLanes;

	// Token: 0x040001F5 RID: 501
	[Token(Token = "0x40001F5")]
	[FieldOffset(Offset = "0x6C")]
	public float[] laneWidth;

	// Token: 0x040001F6 RID: 502
	[Token(Token = "0x40001F6")]
	[FieldOffset(Offset = "0x70")]
	private GameState gameState;

	// Token: 0x040001F7 RID: 503
	[Token(Token = "0x40001F7")]
	[FieldOffset(Offset = "0x74")]
	public System.Action<GameState> StateChangeCallback;

	// Token: 0x040001F8 RID: 504
	[Token(Token = "0x40001F8")]
	[FieldOffset(Offset = "0x0")]
	public static System.Collections.Generic.List<ELane> lane8;

	// Token: 0x040001F9 RID: 505
	[Token(Token = "0x40001F9")]
	[FieldOffset(Offset = "0x4")]
	public static System.Collections.Generic.List<ELane> lane5;

	// Token: 0x040001FA RID: 506
	[Token(Token = "0x40001FA")]
	[FieldOffset(Offset = "0x8")]
	public static System.Collections.Generic.List<ELane> lane3;

	// Token: 0x040001FB RID: 507
	[Token(Token = "0x40001FB")]
	[FieldOffset(Offset = "0xC")]
	public static System.Collections.Generic.List<ELane> lane2;

	// Token: 0x040001FC RID: 508
	[Token(Token = "0x40001FC")]
	[FieldOffset(Offset = "0x10")]
	public static float[] lane8W;

	// Token: 0x040001FD RID: 509
	[Token(Token = "0x40001FD")]
	[FieldOffset(Offset = "0x78")]
	public float SectionStartPosition_ms;

	// Token: 0x040001FE RID: 510
	[Token(Token = "0x40001FE")]
	[FieldOffset(Offset = "0x7C")]
	public float StartTime_ms;

	// Token: 0x040001FF RID: 511
	[Token(Token = "0x40001FF")]
	[FieldOffset(Offset = "0x80")]
	public float TotalGameTime_ms;

	// Token: 0x04000200 RID: 512
	[Token(Token = "0x4000200")]
	[FieldOffset(Offset = "0x84")]
	public float LastedTime_ms;

	// Token: 0x04000201 RID: 513
	[Token(Token = "0x4000201")]
	[FieldOffset(Offset = "0x14")]
	public static GameRun m_Run;

	// Token: 0x04000202 RID: 514
	[Token(Token = "0x4000202")]
	[FieldOffset(Offset = "0x18")]
	public static BaseScene m_GameScene;

	// Token: 0x04000203 RID: 515
	[Token(Token = "0x4000203")]
	[FieldOffset(Offset = "0x88")]
	public IntCrypto m_DeviceNumber;

	// Token: 0x04000204 RID: 516
	[Token(Token = "0x4000204")]
	[FieldOffset(Offset = "0x1C")]
	public static int m_CurrentDeviceID;

	// Token: 0x04000205 RID: 517
	[Token(Token = "0x4000205")]
	[FieldOffset(Offset = "0x8C")]
	public System.Collections.Generic.Dictionary<int, PlayerData> m_PlayerData;
}
