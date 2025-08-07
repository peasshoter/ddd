using System;
using System.Collections;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

// Token: 0x020000F4 RID: 244
[Token(Token = "0x20000F4")]
public class TextureMgr : MonoBehaviour
{
	// Token: 0x17000077 RID: 119
	// (get) Token: 0x06000637 RID: 1591 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x17000077")]
	public static TextureMgr Instance
	{
		[Token(Token = "0x6000637")]
		[Address(RVA = "0x282010", Offset = "0x281010", VA = "0x10282010")]
		get
		{
			return null;
		}
	}

	// Token: 0x06000638 RID: 1592 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000638")]
	[Address(RVA = "0x2817E0", Offset = "0x2807E0", VA = "0x102817E0")]
	private void Awake()
	{
	}

	// Token: 0x06000639 RID: 1593 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000639")]
	[Address(RVA = "0x281830", Offset = "0x280830", VA = "0x10281830")]
	public static void ClearAllTexture()
	{
	}

	// Token: 0x0600063A RID: 1594 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x600063A")]
	[Address(RVA = "0x281D80", Offset = "0x280D80", VA = "0x10281D80")]
	public static System.Collections.IEnumerator LoadTexture(string path)
	{
		return null;
	}

	// Token: 0x0600063B RID: 1595 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x600063B")]
	[Address(RVA = "0x281D20", Offset = "0x280D20", VA = "0x10281D20")]
	public static System.Collections.IEnumerator LoadTextureList(System.Collections.Generic.List<string> texPath)
	{
		return null;
	}

	// Token: 0x0600063C RID: 1596 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600063C")]
	[Address(RVA = "0x281A40", Offset = "0x280A40", VA = "0x10281A40")]
	public static void ClearPreviewSprite()
	{
	}

	// Token: 0x0600063D RID: 1597 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600063D")]
	[Address(RVA = "0x281C60", Offset = "0x280C60", VA = "0x10281C60")]
	public static void LoadPreviewTexture(string imagePath, System.Action<Sprite, bool> callback, bool isScale)
	{
	}

	// Token: 0x0600063E RID: 1598 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x600063E")]
	[Address(RVA = "0x281DE0", Offset = "0x280DE0", VA = "0x10281DE0")]
	public static Texture2D ScaleTexture(Texture2D source, int targetWidth, int targetHeight)
	{
		return null;
	}

	// Token: 0x0600063F RID: 1599 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600063F")]
	[Address(RVA = "0x1C0B60", Offset = "0x1BFB60", VA = "0x101C0B60")]
	public TextureMgr()
	{
	}

	// Token: 0x040005F2 RID: 1522
	[Token(Token = "0x40005F2")]
	[FieldOffset(Offset = "0x0")]
	public static System.Collections.Generic.Dictionary<string, Texture2D> m_Textures;

	// Token: 0x040005F3 RID: 1523
	[Token(Token = "0x40005F3")]
	[FieldOffset(Offset = "0x4")]
	private static TextureMgr mInstance;

	// Token: 0x040005F4 RID: 1524
	[Token(Token = "0x40005F4")]
	[FieldOffset(Offset = "0x8")]
	private static System.Collections.Generic.List<Sprite> m_PreviewSprites;

	// Token: 0x040005F5 RID: 1525
	[Token(Token = "0x40005F5")]
	[FieldOffset(Offset = "0xC")]
	private static System.Collections.Generic.List<Texture2D> m_PreviewTextrues;
}
