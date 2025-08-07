using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

// Token: 0x020000AB RID: 171
[Token(Token = "0x20000AB")]
public class Video : MonoBehaviour
{
	// Token: 0x17000051 RID: 81
	// (get) Token: 0x06000429 RID: 1065 RVA: 0x00002052 File Offset: 0x00000252
	// (set) Token: 0x0600042A RID: 1066 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x17000051")]
	public static Video Instance
	{
		[Token(Token = "0x6000429")]
		[Address(RVA = "0x25AF10", Offset = "0x259F10", VA = "0x1025AF10")]
		[System.Runtime.CompilerServices.CompilerGenerated]
		get
		{
			return null;
		}
		[Token(Token = "0x600042A")]
		[Address(RVA = "0x25AF70", Offset = "0x259F70", VA = "0x1025AF70")]
		[System.Runtime.CompilerServices.CompilerGenerated]
		private set
		{
		}
	}

	// Token: 0x17000052 RID: 82
	// (get) Token: 0x0600042B RID: 1067 RVA: 0x00002052 File Offset: 0x00000252
	// (set) Token: 0x0600042C RID: 1068 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x17000052")]
	public static string URL
	{
		[Token(Token = "0x600042B")]
		[Address(RVA = "0x25AF40", Offset = "0x259F40", VA = "0x1025AF40")]
		[System.Runtime.CompilerServices.CompilerGenerated]
		get
		{
			return null;
		}
		[Token(Token = "0x600042C")]
		[Address(RVA = "0x25AFA0", Offset = "0x259FA0", VA = "0x1025AFA0")]
		[System.Runtime.CompilerServices.CompilerGenerated]
		set
		{
		}
	}

	// Token: 0x0600042D RID: 1069 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600042D")]
	[Address(RVA = "0x25A560", Offset = "0x259560", VA = "0x1025A560")]
	private void Awake()
	{
	}

	// Token: 0x0600042E RID: 1070 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600042E")]
	[Address(RVA = "0x25ADB0", Offset = "0x259DB0", VA = "0x1025ADB0")]
	public void SetDepth(int depth)
	{
	}

	// Token: 0x0600042F RID: 1071 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600042F")]
	[Address(RVA = "0x25A590", Offset = "0x259590", VA = "0x1025A590")]
	public void ChangeVideoSpeed(float speed)
	{
	}

	// Token: 0x06000430 RID: 1072 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000430")]
	[Address(RVA = "0x25A6F0", Offset = "0x2596F0", VA = "0x1025A6F0")]
	public void PlayVideo(bool mute, string path, float time = 0f)
	{
	}

	// Token: 0x06000431 RID: 1073 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000431")]
	[Address(RVA = "0x25A620", Offset = "0x259620", VA = "0x1025A620")]
	private void OnVideoPrepared(VideoPlayer vp)
	{
	}

	// Token: 0x06000432 RID: 1074 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000432")]
	[Address(RVA = "0x25A660", Offset = "0x259660", VA = "0x1025A660")]
	public void PauseVideo()
	{
	}

	// Token: 0x06000433 RID: 1075 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000433")]
	[Address(RVA = "0x25ADE0", Offset = "0x259DE0", VA = "0x1025ADE0")]
	public void StopVideo()
	{
	}

	// Token: 0x06000434 RID: 1076 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000434")]
	[Address(RVA = "0x25AC60", Offset = "0x259C60", VA = "0x1025AC60")]
	public void SetBga(Sprite sprite)
	{
	}

	// Token: 0x06000435 RID: 1077 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000435")]
	[Address(RVA = "0x25AA40", Offset = "0x259A40", VA = "0x1025AA40")]
	public void ResetAll()
	{
	}

	// Token: 0x06000436 RID: 1078 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000436")]
	[Address(RVA = "0x25AB20", Offset = "0x259B20", VA = "0x1025AB20")]
	public void SetBgAlpha(float a)
	{
	}

	// Token: 0x06000437 RID: 1079 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000437")]
	[Address(RVA = "0x1C0B60", Offset = "0x1BFB60", VA = "0x101C0B60")]
	public Video()
	{
	}

	// Token: 0x040004CB RID: 1227
	[Token(Token = "0x40004CB")]
	[FieldOffset(Offset = "0x4")]
	public static bool isWin7;

	// Token: 0x040004CD RID: 1229
	[Token(Token = "0x40004CD")]
	[FieldOffset(Offset = "0xC")]
	public Image bga;

	// Token: 0x040004CE RID: 1230
	[Token(Token = "0x40004CE")]
	[FieldOffset(Offset = "0x10")]
	public VideoPlayer video;

	// Token: 0x040004CF RID: 1231
	[Token(Token = "0x40004CF")]
	[FieldOffset(Offset = "0x14")]
	public RawImage m_RawImage;

	// Token: 0x040004D0 RID: 1232
	[Token(Token = "0x40004D0")]
	[FieldOffset(Offset = "0x18")]
	public double startTimeInSeconds;

	// Token: 0x040004D1 RID: 1233
	[Token(Token = "0x40004D1")]
	[FieldOffset(Offset = "0x20")]
	public Camera m_Camera;
}
