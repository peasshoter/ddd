using System;
using System.Collections;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine.Networking;

// Token: 0x020000A1 RID: 161
[Token(Token = "0x20000A1")]
public class DownloadTask
{
	// Token: 0x060003E5 RID: 997 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60003E5")]
	[Address(RVA = "0x249710", Offset = "0x248710", VA = "0x10249710")]
	public DownloadTask(Folder folder, string rootPath, string zipFile, string url, int fileSize)
	{
	}

	// Token: 0x060003E6 RID: 998 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x60003E6")]
	[Address(RVA = "0x249620", Offset = "0x248620", VA = "0x10249620")]
	public System.Collections.IEnumerator WebRequest(string url)
	{
		return null;
	}

	// Token: 0x060003E7 RID: 999 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x60003E7")]
	[Address(RVA = "0x2490F0", Offset = "0x2480F0", VA = "0x102490F0")]
	public System.Collections.IEnumerator Run(bool retry)
	{
		return null;
	}

	// Token: 0x060003E8 RID: 1000 RVA: 0x00002A30 File Offset: 0x00000C30
	[Token(Token = "0x60003E8")]
	[Address(RVA = "0x248F40", Offset = "0x247F40", VA = "0x10248F40")]
	public int GetCurrentLength()
	{
		return 0;
	}

	// Token: 0x060003E9 RID: 1001 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60003E9")]
	[Address(RVA = "0x249150", Offset = "0x248150", VA = "0x10249150")]
	private void SaveDownLoadFile(byte[] downloadData)
	{
	}

	// Token: 0x060003EA RID: 1002 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x60003EA")]
	[Address(RVA = "0x249540", Offset = "0x248540", VA = "0x10249540")]
	public System.Collections.IEnumerator UnZipFolderCoroutine(string rootPath, string zipFile)
	{
		return null;
	}

	// Token: 0x060003EB RID: 1003 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x60003EB")]
	[Address(RVA = "0x2495B0", Offset = "0x2485B0", VA = "0x102495B0")]
	public System.Collections.IEnumerator UnZip(string ZipFile, string TargetDirectory, string Password, bool OverWrite = true)
	{
		return null;
	}

	// Token: 0x060003EC RID: 1004 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60003EC")]
	[Address(RVA = "0x249680", Offset = "0x248680", VA = "0x10249680")]
	public void _FixedUpdate()
	{
	}

	// Token: 0x060003ED RID: 1005 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60003ED")]
	[Address(RVA = "0x248F60", Offset = "0x247F60", VA = "0x10248F60")]
	private void RefreshProgress(float progress, string text)
	{
	}

	// Token: 0x060003EE RID: 1006 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60003EE")]
	[Address(RVA = "0x248DD0", Offset = "0x247DD0", VA = "0x10248DD0")]
	public void CallDownloadFinish()
	{
	}

	// Token: 0x0400046F RID: 1135
	[Token(Token = "0x400046F")]
	[FieldOffset(Offset = "0x8")]
	public DownloadTask.State m_State;

	// Token: 0x04000470 RID: 1136
	[Token(Token = "0x4000470")]
	[FieldOffset(Offset = "0xC")]
	private Folder m_Folder;

	// Token: 0x04000471 RID: 1137
	[Token(Token = "0x4000471")]
	[FieldOffset(Offset = "0x10")]
	private string m_ZipFilePath;

	// Token: 0x04000472 RID: 1138
	[Token(Token = "0x4000472")]
	[FieldOffset(Offset = "0x14")]
	private string m_ZipFile;

	// Token: 0x04000473 RID: 1139
	[Token(Token = "0x4000473")]
	[FieldOffset(Offset = "0x18")]
	private string m_RootPath;

	// Token: 0x04000474 RID: 1140
	[Token(Token = "0x4000474")]
	[FieldOffset(Offset = "0x1C")]
	private string m_Url;

	// Token: 0x04000475 RID: 1141
	[Token(Token = "0x4000475")]
	[FieldOffset(Offset = "0x20")]
	private int m_TotalSize;

	// Token: 0x04000476 RID: 1142
	[Token(Token = "0x4000476")]
	[FieldOffset(Offset = "0x24")]
	private float m_Progress;

	// Token: 0x04000477 RID: 1143
	[Token(Token = "0x4000477")]
	[FieldOffset(Offset = "0x28")]
	private string m_ProgressText;

	// Token: 0x04000478 RID: 1144
	[Token(Token = "0x4000478")]
	[FieldOffset(Offset = "0x2C")]
	public System.Collections.Generic.List<ProgressListener> m_Listener;

	// Token: 0x04000479 RID: 1145
	[Token(Token = "0x4000479")]
	[FieldOffset(Offset = "0x30")]
	public DownloadTask.ErrorType errCode;

	// Token: 0x0400047A RID: 1146
	[Token(Token = "0x400047A")]
	[FieldOffset(Offset = "0x34")]
	public string errMsg;

	// Token: 0x0400047B RID: 1147
	[Token(Token = "0x400047B")]
	[FieldOffset(Offset = "0x38")]
	private UnityWebRequest m_WebRequest;

	// Token: 0x0400047C RID: 1148
	[Token(Token = "0x400047C")]
	[FieldOffset(Offset = "0x3C")]
	private byte[] downloadData;

	// Token: 0x020000A2 RID: 162
	[Token(Token = "0x20000A2")]
	public enum ErrorType
	{
		// Token: 0x0400047E RID: 1150
		[Token(Token = "0x400047E")]
		None,
		// Token: 0x0400047F RID: 1151
		[Token(Token = "0x400047F")]
		FileSizeError,
		// Token: 0x04000480 RID: 1152
		[Token(Token = "0x4000480")]
		NetworkError,
		// Token: 0x04000481 RID: 1153
		[Token(Token = "0x4000481")]
		CreateFileError
	}

	// Token: 0x020000A3 RID: 163
	[Token(Token = "0x20000A3")]
	public enum State
	{
		// Token: 0x04000483 RID: 1155
		[Token(Token = "0x4000483")]
		Downloading,
		// Token: 0x04000484 RID: 1156
		[Token(Token = "0x4000484")]
		Unzip,
		// Token: 0x04000485 RID: 1157
		[Token(Token = "0x4000485")]
		Done
	}
}
