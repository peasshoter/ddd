using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using DTXLite;
using FMOD;
using Il2CppDummyDll;
using UnityEngine;

// Token: 0x02000040 RID: 64
[Token(Token = "0x2000040")]
public class FmodMusicManager : MonoBehaviour
{
	// Token: 0x1700001D RID: 29
	// (get) Token: 0x06000130 RID: 304 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x1700001D")]
	public static FmodMusicManager Instance
	{
		[Token(Token = "0x6000130")]
		[Address(RVA = "0x1CB120", Offset = "0x1CA120", VA = "0x101CB120")]
		get
		{
			return null;
		}
	}

	// Token: 0x06000131 RID: 305 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000131")]
	[Address(RVA = "0x1C8480", Offset = "0x1C7480", VA = "0x101C8480")]
	private void Awake()
	{
	}

	// Token: 0x06000132 RID: 306 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000132")]
	[Address(RVA = "0x1C9520", Offset = "0x1C8520", VA = "0x101C9520")]
	public void LoadDefaultSound(string toneQuality)
	{
	}

	// Token: 0x06000133 RID: 307 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x6000133")]
	[Address(RVA = "0x1C9220", Offset = "0x1C8220", VA = "0x101C9220")]
	public System.Collections.IEnumerator LoadDefaultSoundAndroid(string tonekey)
	{
		return null;
	}

	// Token: 0x06000134 RID: 308 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000134")]
	[Address(RVA = "0x1C9280", Offset = "0x1C8280", VA = "0x101C9280")]
	private void LoadDefaultSound(string baseDir, string tonekey)
	{
	}

	// Token: 0x06000135 RID: 309 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000135")]
	[Address(RVA = "0x1C9620", Offset = "0x1C8620", VA = "0x101C9620")]
	public void LoadPianoKey()
	{
	}

	// Token: 0x06000136 RID: 310 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000136")]
	[Address(RVA = "0x1CA5E0", Offset = "0x1C95E0", VA = "0x101CA5E0")]
	public void PlayNoteOn(int note)
	{
	}

	// Token: 0x06000137 RID: 311 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000137")]
	[Address(RVA = "0x1CA500", Offset = "0x1C9500", VA = "0x101CA500")]
	public void PlayNoteOff(int note)
	{
	}

	// Token: 0x06000138 RID: 312 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000138")]
	[Address(RVA = "0x1CAC70", Offset = "0x1C9C70", VA = "0x101CAC70")]
	private void Update()
	{
	}

	// Token: 0x06000139 RID: 313 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000139")]
	[Address(RVA = "0x1C8700", Offset = "0x1C7700", VA = "0x101C8700")]
	public static void Dispose()
	{
	}

	// Token: 0x0600013A RID: 314 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600013A")]
	[Address(RVA = "0x1C8F30", Offset = "0x1C7F30", VA = "0x101C8F30")]
	public void Init()
	{
	}

	// Token: 0x0600013B RID: 315 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600013B")]
	[Address(RVA = "0x1C9780", Offset = "0x1C8780", VA = "0x101C9780")]
	public void LoadSound(SongFile songFile, string songFolder)
	{
	}

	// Token: 0x0600013C RID: 316 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600013C")]
	[Address(RVA = "0x1CAA10", Offset = "0x1C9A10", VA = "0x101CAA10")]
	public void SetBgmVolume(float t)
	{
	}

	// Token: 0x0600013D RID: 317 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600013D")]
	[Address(RVA = "0x1CA9F0", Offset = "0x1C99F0", VA = "0x101CA9F0")]
	public void SetBgmMute(bool b)
	{
	}

	// Token: 0x0600013E RID: 318 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600013E")]
	[Address(RVA = "0x1CAA60", Offset = "0x1C9A60", VA = "0x101CAA60")]
	public void SetEffcetVolume(float t)
	{
	}

	// Token: 0x0600013F RID: 319 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600013F")]
	[Address(RVA = "0x1CAAD0", Offset = "0x1C9AD0", VA = "0x101CAAD0")]
	public void SetPitch(float speed)
	{
	}

	// Token: 0x06000140 RID: 320 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000140")]
	[Address(RVA = "0x1CAAB0", Offset = "0x1C9AB0", VA = "0x101CAAB0")]
	public void SetMidiInOffset(int offset_ms)
	{
	}

	// Token: 0x06000141 RID: 321 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000141")]
	[Address(RVA = "0x1C82F0", Offset = "0x1C72F0", VA = "0x101C82F0")]
	public void AlignBgmTime()
	{
	}

	// Token: 0x06000142 RID: 322 RVA: 0x000024F0 File Offset: 0x000006F0
	[Token(Token = "0x6000142")]
	[Address(RVA = "0x1C8CE0", Offset = "0x1C7CE0", VA = "0x101C8CE0")]
	public uint GetBgmPostion()
	{
		return 0u;
	}

	// Token: 0x06000143 RID: 323 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000143")]
	[Address(RVA = "0x1C8250", Offset = "0x1C7250", VA = "0x101C8250")]
	public void AddBgmOffset(int offset_ms)
	{
	}

	// Token: 0x06000144 RID: 324 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000144")]
	[Address(RVA = "0x1C9EB0", Offset = "0x1C8EB0", VA = "0x101C9EB0")]
	public void PlayBGM(EChannel channel, int nNumber, int noteOnTime_ms, float LastedTime_ms, int bgmOffset_ms)
	{
	}

	// Token: 0x06000145 RID: 325 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000145")]
	[Address(RVA = "0x1C9E80", Offset = "0x1C8E80", VA = "0x101C9E80")]
	public void PlayBGM()
	{
	}

	// Token: 0x06000146 RID: 326 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000146")]
	[Address(RVA = "0x1C9E60", Offset = "0x1C8E60", VA = "0x101C9E60")]
	public void PauseBGM()
	{
	}

	// Token: 0x06000147 RID: 327 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000147")]
	[Address(RVA = "0x1C8EE0", Offset = "0x1C7EE0", VA = "0x101C8EE0")]
	public void InitMusic()
	{
	}

	// Token: 0x06000148 RID: 328 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000148")]
	[Address(RVA = "0x1CAB50", Offset = "0x1C9B50", VA = "0x101CAB50")]
	public void StopAllMusic()
	{
	}

	// Token: 0x06000149 RID: 329 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000149")]
	[Address(RVA = "0x1C8D50", Offset = "0x1C7D50", VA = "0x101C8D50")]
	public void HandleMusicByExit()
	{
	}

	// Token: 0x0600014A RID: 330 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600014A")]
	[Address(RVA = "0x1CA0D0", Offset = "0x1C90D0", VA = "0x101CA0D0")]
	public void PlayClickSound(CChip chip)
	{
	}

	// Token: 0x0600014B RID: 331 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600014B")]
	[Address(RVA = "0x1CA220", Offset = "0x1C9220", VA = "0x101CA220")]
	public void PlayClickSound(Sound clickSoud)
	{
	}

	// Token: 0x0600014C RID: 332 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600014C")]
	[Address(RVA = "0x1CA2F0", Offset = "0x1C92F0", VA = "0x101CA2F0")]
	public void PlayDrumPad(int wavIndex, EChannel eChannel, bool forceDefault = false)
	{
	}

	// Token: 0x0600014D RID: 333 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600014D")]
	[Address(RVA = "0x1CA870", Offset = "0x1C9870", VA = "0x101CA870")]
	public void PlaySoundEffect(string key)
	{
	}

	// Token: 0x0600014E RID: 334 RVA: 0x00002508 File Offset: 0x00000708
	[Token(Token = "0x600014E")]
	[Address(RVA = "0x1C86D0", Offset = "0x1C76D0", VA = "0x101C86D0")]
	public Sound CreateSound(string soundPath, MODE mode = MODE.CREATESTREAM)
	{
		return default(Sound);
	}

	// Token: 0x0600014F RID: 335 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600014F")]
	[Address(RVA = "0x1CA710", Offset = "0x1C9710", VA = "0x101CA710")]
	public void PlayPreviewSound(string realPath)
	{
	}

	// Token: 0x06000150 RID: 336 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x6000150")]
	[Address(RVA = "0x1CA990", Offset = "0x1C9990", VA = "0x101CA990")]
	private System.Collections.IEnumerator RealPlayPreviewSound(string realPath)
	{
		return null;
	}

	// Token: 0x06000151 RID: 337 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000151")]
	[Address(RVA = "0x1CABA0", Offset = "0x1C9BA0", VA = "0x101CABA0")]
	public void StopPreviewSound()
	{
	}

	// Token: 0x06000152 RID: 338 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x6000152")]
	[Address(RVA = "0x1CB060", Offset = "0x1CA060", VA = "0x101CB060")]
	public byte[] byteFromStringUTF8(string s)
	{
		return null;
	}

	// Token: 0x06000153 RID: 339 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000153")]
	[Address(RVA = "0x1CAF10", Offset = "0x1C9F10", VA = "0x101CAF10")]
	public FmodMusicManager()
	{
	}

	// Token: 0x0400013C RID: 316
	[Token(Token = "0x400013C")]
	private const string encryptionKey = "kgi3@.xxf";

	// Token: 0x0400013D RID: 317
	[Token(Token = "0x400013D")]
	[FieldOffset(Offset = "0x0")]
	private static FmodMusicManager m_Instance;

	// Token: 0x0400013E RID: 318
	[Token(Token = "0x400013E")]
	[FieldOffset(Offset = "0xC")]
	private System.Collections.Generic.List<int> bgmStartTime;

	// Token: 0x0400013F RID: 319
	[Token(Token = "0x400013F")]
	[FieldOffset(Offset = "0x10")]
	private System.Collections.Generic.List<int> bgmOffsetTime;

	// Token: 0x04000140 RID: 320
	[Token(Token = "0x4000140")]
	[FieldOffset(Offset = "0x14")]
	private int midiInOffset_ms;

	// Token: 0x04000141 RID: 321
	[Token(Token = "0x4000141")]
	[FieldOffset(Offset = "0x18")]
	private System fmodSystem;

	// Token: 0x04000142 RID: 322
	[Token(Token = "0x4000142")]
	[FieldOffset(Offset = "0x1C")]
	private ChannelGroup musicGroup;

	// Token: 0x04000143 RID: 323
	[Token(Token = "0x4000143")]
	[FieldOffset(Offset = "0x20")]
	private ChannelGroup noteGroup;

	// Token: 0x04000144 RID: 324
	[Token(Token = "0x4000144")]
	[FieldOffset(Offset = "0x24")]
	private ChannelGroup effectGroup;

	// Token: 0x04000145 RID: 325
	[Token(Token = "0x4000145")]
	[FieldOffset(Offset = "0x28")]
	private ChannelGroup clickGroup;

	// Token: 0x04000146 RID: 326
	[Token(Token = "0x4000146")]
	[FieldOffset(Offset = "0x2C")]
	private ChannelGroup previewGroup;

	// Token: 0x04000147 RID: 327
	[Token(Token = "0x4000147")]
	[FieldOffset(Offset = "0x30")]
	private int maxchannels;

	// Token: 0x04000148 RID: 328
	[Token(Token = "0x4000148")]
	[FieldOffset(Offset = "0x34")]
	private float musicSpeed;

	// Token: 0x04000149 RID: 329
	[Token(Token = "0x4000149")]
	[FieldOffset(Offset = "0x38")]
	private float bgmVolume;

	// Token: 0x0400014A RID: 330
	[Token(Token = "0x400014A")]
	[FieldOffset(Offset = "0x3C")]
	private System.Collections.Generic.Dictionary<string, Sound> defaultSound;

	// Token: 0x0400014B RID: 331
	[Token(Token = "0x400014B")]
	[FieldOffset(Offset = "0x40")]
	private System.Collections.Generic.Dictionary<int, Sound> dtxWavSound;

	// Token: 0x0400014C RID: 332
	[Token(Token = "0x400014C")]
	[FieldOffset(Offset = "0x4")]
	private static string currentToneQuality;

	// Token: 0x0400014D RID: 333
	[Token(Token = "0x400014D")]
	[FieldOffset(Offset = "0x44")]
	private DSP dsp;

	// Token: 0x0400014E RID: 334
	[Token(Token = "0x400014E")]
	[FieldOffset(Offset = "0x8")]
	private static System.Collections.Generic.List<FmodMusicManager.FadeOutState> fadeOutState;

	// Token: 0x0400014F RID: 335
	[Token(Token = "0x400014F")]
	[FieldOffset(Offset = "0x48")]
	private System.Collections.Generic.Dictionary<int, Sound> m_PianoKey;

	// Token: 0x04000150 RID: 336
	[Token(Token = "0x4000150")]
	[FieldOffset(Offset = "0x4C")]
	private Sound curFSBSound;

	// Token: 0x04000151 RID: 337
	[Token(Token = "0x4000151")]
	[FieldOffset(Offset = "0x50")]
	private Sound curPreSound;

	// Token: 0x04000152 RID: 338
	[Token(Token = "0x4000152")]
	[FieldOffset(Offset = "0x54")]
	private string curPreSoundPath;

	// Token: 0x04000153 RID: 339
	[Token(Token = "0x4000153")]
	[FieldOffset(Offset = "0x58")]
	private Coroutine m_PreSoundCoroutine;

	// Token: 0x04000154 RID: 340
	[Token(Token = "0x4000154")]
	[FieldOffset(Offset = "0xC")]
	private static System.Threading.Thread m_ThreadCreatePreSound;

	// Token: 0x02000041 RID: 65
	[Token(Token = "0x2000041")]
	public class FadeOutState
	{
		// Token: 0x06000155 RID: 341 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000155")]
		[Address(RVA = "0x1C7260", Offset = "0x1C6260", VA = "0x101C7260")]
		public FadeOutState(Channel c, int n)
		{
		}

		// Token: 0x04000155 RID: 341
		[Token(Token = "0x4000155")]
		[FieldOffset(Offset = "0x8")]
		public Channel channel;

		// Token: 0x04000156 RID: 342
		[Token(Token = "0x4000156")]
		[FieldOffset(Offset = "0xC")]
		public int Note;

		// Token: 0x04000157 RID: 343
		[Token(Token = "0x4000157")]
		[FieldOffset(Offset = "0x10")]
		public float LifeTime;
	}
}
