using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

// Token: 0x020000A0 RID: 160
[Token(Token = "0x20000A0")]
public class SongDownloadManager : MonoBehaviour
{
	// Token: 0x17000046 RID: 70
	// (get) Token: 0x060003DE RID: 990 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x17000046")]
	public static SongDownloadManager Instance
	{
		[Token(Token = "0x60003DE")]
		[Address(RVA = "0x2510D0", Offset = "0x2500D0", VA = "0x102510D0")]
		get
		{
			return null;
		}
	}

	// Token: 0x060003DF RID: 991 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60003DF")]
	[Address(RVA = "0x250E80", Offset = "0x24FE80", VA = "0x10250E80")]
	private void Awake()
	{
	}

	// Token: 0x17000047 RID: 71
	// (get) Token: 0x060003E0 RID: 992 RVA: 0x00002A18 File Offset: 0x00000C18
	[Token(Token = "0x17000047")]
	public static int TaskNumber
	{
		[Token(Token = "0x60003E0")]
		[Address(RVA = "0x251110", Offset = "0x250110", VA = "0x10251110")]
		get
		{
			return 0;
		}
	}

	// Token: 0x060003E1 RID: 993 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60003E1")]
	[Address(RVA = "0x250EE0", Offset = "0x24FEE0", VA = "0x10250EE0")]
	public static void _FixedUpdate()
	{
	}

	// Token: 0x060003E2 RID: 994 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60003E2")]
	[Address(RVA = "0x250CF0", Offset = "0x24FCF0", VA = "0x10250CF0")]
	public void AddDownloadTask(DownloadTask task, System.Collections.Generic.List<ProgressListener> listener, bool retry)
	{
	}

	// Token: 0x060003E3 RID: 995 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60003E3")]
	[Address(RVA = "0x1C0B60", Offset = "0x1BFB60", VA = "0x101C0B60")]
	public SongDownloadManager()
	{
	}

	// Token: 0x0400046D RID: 1133
	[Token(Token = "0x400046D")]
	[FieldOffset(Offset = "0x0")]
	private static SongDownloadManager m_Instance;

	// Token: 0x0400046E RID: 1134
	[Token(Token = "0x400046E")]
	[FieldOffset(Offset = "0x4")]
	private static System.Collections.Generic.List<DownloadTask> m_DownloadTasks;
}
