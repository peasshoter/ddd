using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Token: 0x0200011C RID: 284
[Token(Token = "0x200011C")]
[AddComponentMenu("UI/LinkImageText", 10)]
public class LinkSpriteText : Text, IPointerClickHandler, IEventSystemHandler, IPointerDownHandler
{
	// Token: 0x1700008F RID: 143
	// (get) Token: 0x0600073B RID: 1851 RVA: 0x00002052 File Offset: 0x00000252
	// (set) Token: 0x0600073C RID: 1852 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x1700008F")]
	public override string text
	{
		[Token(Token = "0x600073B")]
		[Address(RVA = "0x28EDE0", Offset = "0x28DDE0", VA = "0x1028EDE0", Slot = "74")]
		get
		{
			return null;
		}
		[Token(Token = "0x600073C")]
		[Address(RVA = "0x28EDF0", Offset = "0x28DDF0", VA = "0x1028EDF0", Slot = "75")]
		set
		{
		}
	}

	// Token: 0x0600073D RID: 1853 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600073D")]
	[Address(RVA = "0x28E450", Offset = "0x28D450", VA = "0x1028E450")]
	public void SetLinkColor(string c)
	{
	}

	// Token: 0x17000090 RID: 144
	// (get) Token: 0x0600073E RID: 1854 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x17000090")]
	public static System.Func<string, Sprite> FunLoadSprite
	{
		[Token(Token = "0x600073E")]
		[Address(RVA = "0x28ED80", Offset = "0x28DD80", VA = "0x1028ED80")]
		get
		{
			return null;
		}
	}

	// Token: 0x0600073F RID: 1855 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600073F")]
	[Address(RVA = "0x28E470", Offset = "0x28D470", VA = "0x1028E470", Slot = "28")]
	public override void SetVerticesDirty()
	{
	}

	// Token: 0x06000740 RID: 1856 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000740")]
	[Address(RVA = "0x28E4A0", Offset = "0x28D4A0", VA = "0x1028E4A0")]
	private void UpdateQuadImage()
	{
	}

	// Token: 0x06000741 RID: 1857 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000741")]
	[Address(RVA = "0x28DDF0", Offset = "0x28CDF0", VA = "0x1028DDF0", Slot = "44")]
	protected override void OnPopulateMesh(VertexHelper toFill)
	{
	}

	// Token: 0x06000742 RID: 1858 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x6000742")]
	[Address(RVA = "0x28CFF0", Offset = "0x28BFF0", VA = "0x1028CFF0", Slot = "87")]
	protected virtual string GetOutputText(string outputText)
	{
		return null;
	}

	// Token: 0x06000743 RID: 1859 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000743")]
	[Address(RVA = "0x28D970", Offset = "0x28C970", VA = "0x1028D970", Slot = "85")]
	public void OnPointerClick(PointerEventData eventData)
	{
	}

	// Token: 0x06000744 RID: 1860 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000744")]
	[Address(RVA = "0x28DBB0", Offset = "0x28CBB0", VA = "0x1028DBB0", Slot = "86")]
	public void OnPointerDown(PointerEventData eventData)
	{
	}

	// Token: 0x06000745 RID: 1861 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000745")]
	[Address(RVA = "0x28EC80", Offset = "0x28DC80", VA = "0x1028EC80")]
	public LinkSpriteText()
	{
	}

	// Token: 0x040006E5 RID: 1765
	[Token(Token = "0x40006E5")]
	[FieldOffset(Offset = "0x98")]
	[TextArea(3, 10)]
	[SerializeField]
	protected string originText;

	// Token: 0x040006E6 RID: 1766
	[Token(Token = "0x40006E6")]
	[FieldOffset(Offset = "0x9C")]
	public string customLinkColor;

	// Token: 0x040006E7 RID: 1767
	[Token(Token = "0x40006E7")]
	[FieldOffset(Offset = "0xA0")]
	private string _outputText;

	// Token: 0x040006E8 RID: 1768
	[Token(Token = "0x40006E8")]
	[FieldOffset(Offset = "0xA4")]
	private string _vertexText;

	// Token: 0x040006E9 RID: 1769
	[Token(Token = "0x40006E9")]
	[FieldOffset(Offset = "0xA8")]
	private bool _mTextDirty;

	// Token: 0x040006EA RID: 1770
	[Token(Token = "0x40006EA")]
	[FieldOffset(Offset = "0xAC")]
	private readonly System.Collections.Generic.List<Image> _mImagesPool;

	// Token: 0x040006EB RID: 1771
	[Token(Token = "0x40006EB")]
	[FieldOffset(Offset = "0xB0")]
	private readonly System.Collections.Generic.List<int> _mImagesVertexIndex;

	// Token: 0x040006EC RID: 1772
	[Token(Token = "0x40006EC")]
	[FieldOffset(Offset = "0xB4")]
	private readonly System.Collections.Generic.List<LinkSpriteText.LinkInfo> _mLinkInfos;

	// Token: 0x040006ED RID: 1773
	[Token(Token = "0x40006ED")]
	[FieldOffset(Offset = "0xB8")]
	public LinkSpriteText.LinkClickEvent onLinkClick;

	// Token: 0x040006EE RID: 1774
	[Token(Token = "0x40006EE")]
	[FieldOffset(Offset = "0xBC")]
	public LinkSpriteText.LinkClickEvent onLinkDown;

	// Token: 0x040006EF RID: 1775
	[Token(Token = "0x40006EF")]
	[FieldOffset(Offset = "0x0")]
	private static readonly Regex ImageRegex;

	// Token: 0x040006F0 RID: 1776
	[Token(Token = "0x40006F0")]
	[FieldOffset(Offset = "0x4")]
	private static readonly Regex LinkRegex;

	// Token: 0x0200011D RID: 285
	[Token(Token = "0x200011D")]
	[System.Serializable]
	public class LinkClickEvent : UnityEvent<string>
	{
		// Token: 0x06000747 RID: 1863 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000747")]
		[Address(RVA = "0x28CD80", Offset = "0x28BD80", VA = "0x1028CD80")]
		public LinkClickEvent()
		{
		}
	}

	// Token: 0x0200011E RID: 286
	[Token(Token = "0x200011E")]
	private class LinkInfo
	{
		// Token: 0x06000748 RID: 1864 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000748")]
		[Address(RVA = "0x28CDC0", Offset = "0x28BDC0", VA = "0x1028CDC0")]
		public LinkInfo()
		{
		}

		// Token: 0x040006F1 RID: 1777
		[Token(Token = "0x40006F1")]
		[FieldOffset(Offset = "0x8")]
		public int StartIndex;

		// Token: 0x040006F2 RID: 1778
		[Token(Token = "0x40006F2")]
		[FieldOffset(Offset = "0xC")]
		public int EndIndex;

		// Token: 0x040006F3 RID: 1779
		[Token(Token = "0x40006F3")]
		[FieldOffset(Offset = "0x10")]
		public string Name;

		// Token: 0x040006F4 RID: 1780
		[Token(Token = "0x40006F4")]
		[FieldOffset(Offset = "0x14")]
		public readonly System.Collections.Generic.List<Rect> Boxes;
	}
}
