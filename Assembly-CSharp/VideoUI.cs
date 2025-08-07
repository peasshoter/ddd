using System;
using Il2CppDummyDll;
using UnityEngine.UI;

// Token: 0x0200015A RID: 346
[Token(Token = "0x200015A")]
public class VideoUI : BaseUI
{
	// Token: 0x170000B6 RID: 182
	// (get) Token: 0x060008DC RID: 2268 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x170000B6")]
	public static VideoUI Instance
	{
		[Token(Token = "0x60008DC")]
		[Address(RVA = "0x2B31A0", Offset = "0x2B21A0", VA = "0x102B31A0")]
		get
		{
			return null;
		}
	}

	// Token: 0x060008DD RID: 2269 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60008DD")]
	[Address(RVA = "0x2B2D50", Offset = "0x2B1D50", VA = "0x102B2D50", Slot = "4")]
	protected override void Awake()
	{
	}

	// Token: 0x060008DE RID: 2270 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60008DE")]
	[Address(RVA = "0x2B2DF0", Offset = "0x2B1DF0", VA = "0x102B2DF0", Slot = "5")]
	protected override void OnKeyboardEventUI(EInputDevice type, int deviceID, STInputEvent evt)
	{
	}

	// Token: 0x060008DF RID: 2271 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60008DF")]
	[Address(RVA = "0x2B3150", Offset = "0x2B2150", VA = "0x102B3150")]
	public VideoUI()
	{
	}

	// Token: 0x040008B0 RID: 2224
	[Token(Token = "0x40008B0")]
	[FieldOffset(Offset = "0x0")]
	private static VideoUI m_Instance;

	// Token: 0x040008B1 RID: 2225
	[Token(Token = "0x40008B1")]
	[FieldOffset(Offset = "0x14")]
	public Button m_Back;
}
