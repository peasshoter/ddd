using System;
using Il2CppDummyDll;
using UnityEngine;

// Token: 0x0200009D RID: 157
[Token(Token = "0x200009D")]
public class ProgressListener : MonoBehaviour
{
	// Token: 0x060003DA RID: 986 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60003DA")]
	[Address(RVA = "0x1C0B60", Offset = "0x1BFB60", VA = "0x101C0B60")]
	public ProgressListener()
	{
	}

	// Token: 0x04000465 RID: 1125
	[Token(Token = "0x4000465")]
	[FieldOffset(Offset = "0xC")]
	public System.Action<string, float, string> OnDownloadProgress;

	// Token: 0x04000466 RID: 1126
	[Token(Token = "0x4000466")]
	[FieldOffset(Offset = "0x10")]
	public System.Action OnDownloadFinish;
}
