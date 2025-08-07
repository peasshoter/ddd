using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000105 RID: 261
[Token(Token = "0x2000105")]
public class Withdraw : MonoBehaviour
{
	// Token: 0x060006C6 RID: 1734 RVA: 0x00002EB0 File Offset: 0x000010B0
	[Token(Token = "0x60006C6")]
	[Address(RVA = "0x287C50", Offset = "0x286C50", VA = "0x10287C50")]
	public static bool IsNumber(string input)
	{
		return default(bool);
	}

	// Token: 0x060006C7 RID: 1735 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60006C7")]
	[Address(RVA = "0x287B20", Offset = "0x286B20", VA = "0x10287B20")]
	private void Awake()
	{
	}

	// Token: 0x060006C8 RID: 1736 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60006C8")]
	[Address(RVA = "0x287C80", Offset = "0x286C80", VA = "0x10287C80")]
	private void OnEnable()
	{
	}

	// Token: 0x060006C9 RID: 1737 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60006C9")]
	[Address(RVA = "0x1C0B60", Offset = "0x1BFB60", VA = "0x101C0B60")]
	public Withdraw()
	{
	}

	// Token: 0x04000666 RID: 1638
	[Token(Token = "0x4000666")]
	[FieldOffset(Offset = "0xC")]
	public Button m_ButAll;

	// Token: 0x04000667 RID: 1639
	[Token(Token = "0x4000667")]
	[FieldOffset(Offset = "0x10")]
	public Button m_ButSendVerification;

	// Token: 0x04000668 RID: 1640
	[Token(Token = "0x4000668")]
	[FieldOffset(Offset = "0x14")]
	public Button m_ButConfirm;

	// Token: 0x04000669 RID: 1641
	[Token(Token = "0x4000669")]
	[FieldOffset(Offset = "0x18")]
	public Button m_ButCancel;

	// Token: 0x0400066A RID: 1642
	[Token(Token = "0x400066A")]
	[FieldOffset(Offset = "0x1C")]
	public Text m_Email;

	// Token: 0x0400066B RID: 1643
	[Token(Token = "0x400066B")]
	[FieldOffset(Offset = "0x20")]
	public Text m_AvailableNumber;

	// Token: 0x0400066C RID: 1644
	[Token(Token = "0x400066C")]
	[FieldOffset(Offset = "0x24")]
	public Text m_GasNumber;

	// Token: 0x0400066D RID: 1645
	[Token(Token = "0x400066D")]
	[FieldOffset(Offset = "0x28")]
	public InputField m_InputAddress;

	// Token: 0x0400066E RID: 1646
	[Token(Token = "0x400066E")]
	[FieldOffset(Offset = "0x2C")]
	public InputField m_InputNumber;

	// Token: 0x0400066F RID: 1647
	[Token(Token = "0x400066F")]
	[FieldOffset(Offset = "0x30")]
	public InputField m_InputEmail;
}
