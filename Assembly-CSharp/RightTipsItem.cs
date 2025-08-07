using System;
using DG.Tweening;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200013F RID: 319
[Token(Token = "0x200013F")]
public class RightTipsItem : MonoBehaviour
{
	// Token: 0x06000828 RID: 2088 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000828")]
	[Address(RVA = "0x299960", Offset = "0x298960", VA = "0x10299960")]
	private void Awake()
	{
	}

	// Token: 0x06000829 RID: 2089 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000829")]
	[Address(RVA = "0x299E80", Offset = "0x298E80", VA = "0x10299E80")]
	private void Update()
	{
	}

	// Token: 0x0600082A RID: 2090 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600082A")]
	[Address(RVA = "0x299B00", Offset = "0x298B00", VA = "0x10299B00")]
	private void InovkeHide()
	{
	}

	// Token: 0x0600082B RID: 2091 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600082B")]
	[Address(RVA = "0x299BC0", Offset = "0x298BC0", VA = "0x10299BC0")]
	public void SetText(string title, string content, float delayHide, int msgType)
	{
	}

	// Token: 0x0600082C RID: 2092 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600082C")]
	[Address(RVA = "0x299A00", Offset = "0x298A00", VA = "0x10299A00")]
	public void CalculateSize()
	{
	}

	// Token: 0x170000AA RID: 170
	// (get) Token: 0x0600082D RID: 2093 RVA: 0x00003090 File Offset: 0x00001290
	[Token(Token = "0x170000AA")]
	public float SizeY
	{
		[Token(Token = "0x600082D")]
		[Address(RVA = "0x299F50", Offset = "0x298F50", VA = "0x10299F50")]
		get
		{
			return 0f;
		}
	}

	// Token: 0x0600082E RID: 2094 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600082E")]
	[Address(RVA = "0x1C0B60", Offset = "0x1BFB60", VA = "0x101C0B60")]
	public RightTipsItem()
	{
	}

	// Token: 0x040007D6 RID: 2006
	[Token(Token = "0x40007D6")]
	[FieldOffset(Offset = "0xC")]
	public Image m_BG;

	// Token: 0x040007D7 RID: 2007
	[Token(Token = "0x40007D7")]
	[FieldOffset(Offset = "0x10")]
	public Text m_Title;

	// Token: 0x040007D8 RID: 2008
	[Token(Token = "0x40007D8")]
	[FieldOffset(Offset = "0x14")]
	public Text m_Content;

	// Token: 0x040007D9 RID: 2009
	[Token(Token = "0x40007D9")]
	[FieldOffset(Offset = "0x18")]
	public Image m_QRCode;

	// Token: 0x040007DA RID: 2010
	[Token(Token = "0x40007DA")]
	[FieldOffset(Offset = "0x1C")]
	public Text m_Content2;

	// Token: 0x040007DB RID: 2011
	[Token(Token = "0x40007DB")]
	[FieldOffset(Offset = "0x20")]
	public ContentSizeFitter m_SizeFitter;

	// Token: 0x040007DC RID: 2012
	[Token(Token = "0x40007DC")]
	[FieldOffset(Offset = "0x24")]
	public Tweener m_Tweener;

	// Token: 0x040007DD RID: 2013
	[Token(Token = "0x40007DD")]
	[FieldOffset(Offset = "0x28")]
	public RectTransform m_SelfRect;

	// Token: 0x040007DE RID: 2014
	[Token(Token = "0x40007DE")]
	[FieldOffset(Offset = "0x2C")]
	public float m_TargetY;

	// Token: 0x040007DF RID: 2015
	[Token(Token = "0x40007DF")]
	[FieldOffset(Offset = "0x30")]
	public RightTips m_ChatUI;

	// Token: 0x040007E0 RID: 2016
	[Token(Token = "0x40007E0")]
	[FieldOffset(Offset = "0x34")]
	private RectTransform m_ContentRect;
}
