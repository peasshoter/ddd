using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Token: 0x02000119 RID: 281
[Token(Token = "0x2000119")]
public class HyperlinkText : Text, IPointerClickHandler, IEventSystemHandler
{
	// Token: 0x06000730 RID: 1840 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000730")]
	[Address(RVA = "0x28B8C0", Offset = "0x28A8C0", VA = "0x1028B8C0", Slot = "4")]
	protected override void Awake()
	{
	}

	// Token: 0x1700008E RID: 142
	// (get) Token: 0x06000731 RID: 1841 RVA: 0x00002052 File Offset: 0x00000252
	// (set) Token: 0x06000732 RID: 1842 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x1700008E")]
	public override string text
	{
		[Token(Token = "0x6000731")]
		[Address(RVA = "0x28C1E0", Offset = "0x28B1E0", VA = "0x1028C1E0", Slot = "74")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000732")]
		[Address(RVA = "0x28C1F0", Offset = "0x28B1F0", VA = "0x1028C1F0", Slot = "75")]
		set
		{
		}
	}

	// Token: 0x06000733 RID: 1843 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000733")]
	[Address(RVA = "0x28BC40", Offset = "0x28AC40", VA = "0x1028BC40", Slot = "44")]
	protected override void OnPopulateMesh(VertexHelper toFill)
	{
	}

	// Token: 0x06000734 RID: 1844 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000734")]
	[Address(RVA = "0x28B9D0", Offset = "0x28A9D0", VA = "0x1028B9D0", Slot = "85")]
	public void OnPointerClick(PointerEventData eventData)
	{
	}

	// Token: 0x06000735 RID: 1845 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000735")]
	[Address(RVA = "0x28B930", Offset = "0x28A930", VA = "0x1028B930")]
	private void OnClickHyperlinkText(string info)
	{
	}

	// Token: 0x06000736 RID: 1846 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000736")]
	[Address(RVA = "0x28C170", Offset = "0x28B170", VA = "0x1028C170")]
	public HyperlinkText()
	{
	}

	// Token: 0x040006DE RID: 1758
	[Token(Token = "0x40006DE")]
	[FieldOffset(Offset = "0x98")]
	private readonly System.Collections.Generic.List<HyperlinkText.HyperlinkInfo> m_HrefInfos;

	// Token: 0x040006DF RID: 1759
	[Token(Token = "0x40006DF")]
	[FieldOffset(Offset = "0x0")]
	private static readonly Regex s_HrefRegex;

	// Token: 0x040006E0 RID: 1760
	[Token(Token = "0x40006E0")]
	[FieldOffset(Offset = "0x9C")]
	private System.Action<string> OnClickEvent;

	// Token: 0x0200011A RID: 282
	[Token(Token = "0x200011A")]
	private class HyperlinkInfo
	{
		// Token: 0x06000738 RID: 1848 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000738")]
		[Address(RVA = "0x28B850", Offset = "0x28A850", VA = "0x1028B850")]
		public HyperlinkInfo()
		{
		}

		// Token: 0x040006E1 RID: 1761
		[Token(Token = "0x40006E1")]
		[FieldOffset(Offset = "0x8")]
		public int vertexIndexStart;

		// Token: 0x040006E2 RID: 1762
		[Token(Token = "0x40006E2")]
		[FieldOffset(Offset = "0xC")]
		public int vertexIndexEnd;

		// Token: 0x040006E3 RID: 1763
		[Token(Token = "0x40006E3")]
		[FieldOffset(Offset = "0x10")]
		public string href;

		// Token: 0x040006E4 RID: 1764
		[Token(Token = "0x40006E4")]
		[FieldOffset(Offset = "0x14")]
		public readonly System.Collections.Generic.List<Rect> boxes;
	}
}
