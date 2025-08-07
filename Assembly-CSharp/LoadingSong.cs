using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000120 RID: 288
[Token(Token = "0x2000120")]
public class LoadingSong : BaseUI
{
	// Token: 0x17000091 RID: 145
	// (get) Token: 0x0600074C RID: 1868 RVA: 0x00002052 File Offset: 0x00000252
	// (set) Token: 0x0600074D RID: 1869 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x17000091")]
	private static LoadingSong.ConfirmDelegate m_Confirm
	{
		[Token(Token = "0x600074C")]
		[Address(RVA = "0x28F7A0", Offset = "0x28E7A0", VA = "0x1028F7A0")]
		[System.Runtime.CompilerServices.CompilerGenerated]
		get
		{
			return null;
		}
		[Token(Token = "0x600074D")]
		[Address(RVA = "0x28F800", Offset = "0x28E800", VA = "0x1028F800")]
		[System.Runtime.CompilerServices.CompilerGenerated]
		set
		{
		}
	}

	// Token: 0x17000092 RID: 146
	// (get) Token: 0x0600074E RID: 1870 RVA: 0x00002052 File Offset: 0x00000252
	// (set) Token: 0x0600074F RID: 1871 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x17000092")]
	private static LoadingSong.CancelDelegate m_Cancel
	{
		[Token(Token = "0x600074E")]
		[Address(RVA = "0x28F770", Offset = "0x28E770", VA = "0x1028F770")]
		[System.Runtime.CompilerServices.CompilerGenerated]
		get
		{
			return null;
		}
		[Token(Token = "0x600074F")]
		[Address(RVA = "0x28F7D0", Offset = "0x28E7D0", VA = "0x1028F7D0")]
		[System.Runtime.CompilerServices.CompilerGenerated]
		set
		{
		}
	}

	// Token: 0x17000093 RID: 147
	// (get) Token: 0x06000750 RID: 1872 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x17000093")]
	public static LoadingSong Instance
	{
		[Token(Token = "0x6000750")]
		[Address(RVA = "0x28F6D0", Offset = "0x28E6D0", VA = "0x1028F6D0")]
		get
		{
			return null;
		}
	}

	// Token: 0x06000751 RID: 1873 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000751")]
	[Address(RVA = "0x28EEA0", Offset = "0x28DEA0", VA = "0x1028EEA0", Slot = "4")]
	protected override void Awake()
	{
	}

	// Token: 0x06000752 RID: 1874 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000752")]
	[Address(RVA = "0x28F0A0", Offset = "0x28E0A0", VA = "0x1028F0A0")]
	private void FixedUpdate()
	{
	}

	// Token: 0x06000753 RID: 1875 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000753")]
	[Address(RVA = "0x28F280", Offset = "0x28E280", VA = "0x1028F280")]
	public static void Show(LoadingSong.TYPE type, LoadingSong.ConfirmDelegate confirm = null, LoadingSong.CancelDelegate cancel = null)
	{
	}

	// Token: 0x06000754 RID: 1876 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000754")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "6")]
	protected override void OnPadEventUI(EInputDevice type, int deviceID, STInputEvent evt)
	{
	}

	// Token: 0x06000755 RID: 1877 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000755")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "5")]
	protected override void OnKeyboardEventUI(EInputDevice type, int deviceID, STInputEvent evt)
	{
	}

	// Token: 0x06000756 RID: 1878 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000756")]
	[Address(RVA = "0x28F680", Offset = "0x28E680", VA = "0x1028F680")]
	public LoadingSong()
	{
	}

	// Token: 0x040006F7 RID: 1783
	[Token(Token = "0x40006F7")]
	[FieldOffset(Offset = "0x14")]
	public GameObject m_YesOrNo;

	// Token: 0x040006F8 RID: 1784
	[Token(Token = "0x40006F8")]
	[FieldOffset(Offset = "0x18")]
	public Button m_ButtonYes;

	// Token: 0x040006F9 RID: 1785
	[Token(Token = "0x40006F9")]
	[FieldOffset(Offset = "0x1C")]
	public Button m_ButtonNo;

	// Token: 0x040006FA RID: 1786
	[Token(Token = "0x40006FA")]
	[FieldOffset(Offset = "0x20")]
	public Button m_ButtonHelp;

	// Token: 0x040006FB RID: 1787
	[Token(Token = "0x40006FB")]
	[FieldOffset(Offset = "0x24")]
	public Text m_DesText;

	// Token: 0x040006FE RID: 1790
	[Token(Token = "0x40006FE")]
	[FieldOffset(Offset = "0x8")]
	private static LoadingSong m_Instance;

	// Token: 0x040006FF RID: 1791
	[Token(Token = "0x40006FF")]
	[FieldOffset(Offset = "0x28")]
	public LoadingSong.TYPE type;

	// Token: 0x04000700 RID: 1792
	[Token(Token = "0x4000700")]
	[FieldOffset(Offset = "0x2C")]
	private LoadingSong.STATE state;

	// Token: 0x04000701 RID: 1793
	[Token(Token = "0x4000701")]
	[FieldOffset(Offset = "0x30")]
	private float m_Timer;

	// Token: 0x02000121 RID: 289
	// (Invoke) Token: 0x06000759 RID: 1881
	[Token(Token = "0x2000121")]
	public delegate void ConfirmDelegate();

	// Token: 0x02000122 RID: 290
	// (Invoke) Token: 0x0600075D RID: 1885
	[Token(Token = "0x2000122")]
	public delegate void CancelDelegate();

	// Token: 0x02000123 RID: 291
	[Token(Token = "0x2000123")]
	public enum TYPE
	{
		// Token: 0x04000703 RID: 1795
		[Token(Token = "0x4000703")]
		Normal,
		// Token: 0x04000704 RID: 1796
		[Token(Token = "0x4000704")]
		PK
	}

	// Token: 0x02000124 RID: 292
	[Token(Token = "0x2000124")]
	public enum STATE
	{
		// Token: 0x04000706 RID: 1798
		[Token(Token = "0x4000706")]
		WaitOtherPlayer,
		// Token: 0x04000707 RID: 1799
		[Token(Token = "0x4000707")]
		WaitRandomJoin
	}
}
