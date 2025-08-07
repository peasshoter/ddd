using System;
using System.Collections.Generic;
using DG.Tweening;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace Staff
{
	// Token: 0x0200027E RID: 638
	[Token(Token = "0x200027E")]
	public class StaffLogic : BaseGameLogic
	{
		// Token: 0x06000EC6 RID: 3782 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EC6")]
		[Address(RVA = "0x219970", Offset = "0x218970", VA = "0x10219970")]
		private void AddNoteByKeyEpad(int deviceID, EPad pad, float lastedTime_ms)
		{
		}

		// Token: 0x06000EC7 RID: 3783 RVA: 0x00005880 File Offset: 0x00003A80
		[Token(Token = "0x6000EC7")]
		[Address(RVA = "0x21ADA0", Offset = "0x219DA0", VA = "0x1021ADA0")]
		private int GetNearTime(float hitTime, EPad pad, int model, ref int state, ref RedNote redinfo)
		{
			return 0;
		}

		// Token: 0x06000EC8 RID: 3784 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EC8")]
		[Address(RVA = "0x219DC0", Offset = "0x218DC0", VA = "0x10219DC0")]
		private void AddToHitList(int deviceID, float curHitTime, int nearTime, int hitState, RedNote redInfo)
		{
		}

		// Token: 0x06000EC9 RID: 3785 RVA: 0x00005898 File Offset: 0x00003A98
		[Token(Token = "0x6000EC9")]
		[Address(RVA = "0x21BF80", Offset = "0x21AF80", VA = "0x1021BF80")]
		private bool IsContainHitInfo(int deviceID, CNote noteInfo)
		{
			return default(bool);
		}

		// Token: 0x06000ECA RID: 3786 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000ECA")]
		[Address(RVA = "0x21A3E0", Offset = "0x2193E0", VA = "0x1021A3E0")]
		private void CheckMissNote(float LastedTime_ms)
		{
		}

		// Token: 0x06000ECB RID: 3787 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000ECB")]
		[Address(RVA = "0x219810", Offset = "0x218810", VA = "0x10219810")]
		private void AddMissToHitList(int deviceID, RedNote redNote)
		{
		}

		// Token: 0x06000ECC RID: 3788 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000ECC")]
		[Address(RVA = "0x219620", Offset = "0x218620", VA = "0x10219620")]
		private void AddDefaultMissData(int deviceID)
		{
		}

		// Token: 0x06000ECD RID: 3789 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000ECD")]
		[Address(RVA = "0x219B40", Offset = "0x218B40", VA = "0x10219B40")]
		private void AddToCheckList(System.Collections.Generic.Dictionary<int, System.Collections.Generic.List<RedNote>> checkDic, int barNumber)
		{
		}

		// Token: 0x06000ECE RID: 3790 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000ECE")]
		[Address(RVA = "0x21B600", Offset = "0x21A600", VA = "0x1021B600")]
		private void HideRedNotes()
		{
		}

		// Token: 0x06000ECF RID: 3791 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000ECF")]
		[Address(RVA = "0x219E80", Offset = "0x218E80", VA = "0x10219E80")]
		public void ChangePlayer(int deviceID)
		{
		}

		// Token: 0x06000ED0 RID: 3792 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000ED0")]
		[Address(RVA = "0x21AA10", Offset = "0x219A10", VA = "0x1021AA10")]
		public void ClearPlayerHitInfo(int deviceID)
		{
		}

		// Token: 0x06000ED1 RID: 3793 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000ED1")]
		[Address(RVA = "0x21A840", Offset = "0x219840", VA = "0x1021A840")]
		private void ClearHitList()
		{
		}

		// Token: 0x06000ED2 RID: 3794 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000ED2")]
		[Address(RVA = "0x21E470", Offset = "0x21D470", VA = "0x1021E470")]
		private void ShowRedNotes(int deviceID)
		{
		}

		// Token: 0x06000ED3 RID: 3795 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000ED3")]
		[Address(RVA = "0x21E1B0", Offset = "0x21D1B0", VA = "0x1021E1B0")]
		private void ShowRedNote(RedNote redInfo)
		{
		}

		// Token: 0x06000ED4 RID: 3796 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000ED4")]
		[Address(RVA = "0x21EAE0", Offset = "0x21DAE0", VA = "0x1021EAE0")]
		public StaffLogic(GameRun run)
		{
		}

		// Token: 0x06000ED5 RID: 3797 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000ED5")]
		[Address(RVA = "0x21BE40", Offset = "0x21AE40", VA = "0x1021BE40", Slot = "4")]
		public override void Init(MonoBehaviour scene, float scrollSpeed)
		{
		}

		// Token: 0x06000ED6 RID: 3798 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000ED6")]
		[Address(RVA = "0x21C520", Offset = "0x21B520", VA = "0x1021C520", Slot = "6")]
		public override void OnChangeGameViewMode(GameViewMode mode)
		{
		}

		// Token: 0x06000ED7 RID: 3799 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000ED7")]
		[Address(RVA = "0x21E180", Offset = "0x21D180", VA = "0x1021E180", Slot = "9")]
		public override void ShowPanel()
		{
		}

		// Token: 0x06000ED8 RID: 3800 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000ED8")]
		[Address(RVA = "0x21B5D0", Offset = "0x21A5D0", VA = "0x1021B5D0", Slot = "10")]
		public override void HidePanel()
		{
		}

		// Token: 0x06000ED9 RID: 3801 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000ED9")]
		[Address(RVA = "0x21ABD0", Offset = "0x219BD0", VA = "0x1021ABD0", Slot = "13")]
		public override void GameStart()
		{
		}

		// Token: 0x06000EDA RID: 3802 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EDA")]
		[Address(RVA = "0x21AD10", Offset = "0x219D10", VA = "0x1021AD10", Slot = "15")]
		public override void GameStop()
		{
		}

		// Token: 0x06000EDB RID: 3803 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EDB")]
		[Address(RVA = "0x21AB80", Offset = "0x219B80", VA = "0x1021AB80", Slot = "14")]
		public override void GamePause(bool pause)
		{
		}

		// Token: 0x06000EDC RID: 3804 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EDC")]
		[Address(RVA = "0x21AAC0", Offset = "0x219AC0", VA = "0x1021AAC0", Slot = "5")]
		public override void Destroy()
		{
		}

		// Token: 0x06000EDD RID: 3805 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EDD")]
		[Address(RVA = "0x21B9F0", Offset = "0x21A9F0", VA = "0x1021B9F0")]
		private void InitGameStartData()
		{
		}

		// Token: 0x06000EDE RID: 3806 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EDE")]
		[Address(RVA = "0x21D200", Offset = "0x21C200", VA = "0x1021D200")]
		private void ReleaseData()
		{
		}

		// Token: 0x06000EDF RID: 3807 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EDF")]
		[Address(RVA = "0x21CDA0", Offset = "0x21BDA0", VA = "0x1021CDA0")]
		private void RecursionStartPlayTimeOfBar(int index = 0)
		{
		}

		// Token: 0x06000EE0 RID: 3808 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EE0")]
		[Address(RVA = "0x219FA0", Offset = "0x218FA0", VA = "0x10219FA0")]
		public void ChangeTimeLine(bool ison)
		{
		}

		// Token: 0x06000EE1 RID: 3809 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EE1")]
		[Address(RVA = "0x21E010", Offset = "0x21D010", VA = "0x1021E010")]
		public void Set_AB_Bar(int barNumber)
		{
		}

		// Token: 0x06000EE2 RID: 3810 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EE2")]
		[Address(RVA = "0x21D890", Offset = "0x21C890", VA = "0x1021D890")]
		public void SetBarBlueActive(int start, int end, bool active)
		{
		}

		// Token: 0x06000EE3 RID: 3811 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EE3")]
		[Address(RVA = "0x21A750", Offset = "0x219750", VA = "0x1021A750")]
		public void ClearAllSelectBar()
		{
		}

		// Token: 0x06000EE4 RID: 3812 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EE4")]
		[Address(RVA = "0x21D2A0", Offset = "0x21C2A0", VA = "0x1021D2A0")]
		public void ResetAllBgColor()
		{
		}

		// Token: 0x06000EE5 RID: 3813 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EE5")]
		[Address(RVA = "0x21CC20", Offset = "0x21BC20", VA = "0x1021CC20")]
		public void OnPageUp()
		{
		}

		// Token: 0x06000EE6 RID: 3814 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EE6")]
		[Address(RVA = "0x21CBF0", Offset = "0x21BBF0", VA = "0x1021CBF0")]
		public void OnPageDown()
		{
		}

		// Token: 0x06000EE7 RID: 3815 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EE7")]
		[Address(RVA = "0x21CD70", Offset = "0x21BD70", VA = "0x1021CD70")]
		public void OnScrollRectChanged()
		{
		}

		// Token: 0x06000EE8 RID: 3816 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EE8")]
		[Address(RVA = "0x21CAC0", Offset = "0x21BAC0", VA = "0x1021CAC0", Slot = "17")]
		public override void OnPadEvent(EInputDevice type, int deviceID, EPad pad, float timeStamp = 0f, int velocity = 127)
		{
		}

		// Token: 0x06000EE9 RID: 3817 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EE9")]
		[Address(RVA = "0x21E7C0", Offset = "0x21D7C0", VA = "0x1021E7C0", Slot = "12")]
		public override void _Update()
		{
		}

		// Token: 0x06000EEA RID: 3818 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EEA")]
		[Address(RVA = "0x21E6C0", Offset = "0x21D6C0", VA = "0x1021E6C0", Slot = "11")]
		public override void _FixedUpdate()
		{
		}

		// Token: 0x06000EEB RID: 3819 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EEB")]
		[Address(RVA = "0x21DB30", Offset = "0x21CB30", VA = "0x1021DB30")]
		private void SetTargetNote()
		{
		}

		// Token: 0x06000EEC RID: 3820 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EEC")]
		[Address(RVA = "0x21C410", Offset = "0x21B410", VA = "0x1021C410")]
		private void MoveTimeLine(CNote note, float distance)
		{
		}

		// Token: 0x06000EED RID: 3821 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EED")]
		[Address(RVA = "0x21A020", Offset = "0x219020", VA = "0x1021A020")]
		private void CheckChangeLineOrBar()
		{
		}

		// Token: 0x06000EEE RID: 3822 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EEE")]
		[Address(RVA = "0x21D710", Offset = "0x21C710", VA = "0x1021D710")]
		public void ScrollForStaffMode(int tragetLine, bool ignoreTween = false)
		{
		}

		// Token: 0x06000EEF RID: 3823 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EEF")]
		[Address(RVA = "0x21D3F0", Offset = "0x21C3F0", VA = "0x1021D3F0")]
		public void ScrollForMixMode(int barNumber)
		{
		}

		// Token: 0x06000EF0 RID: 3824 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EF0")]
		[Address(RVA = "0x21DAE0", Offset = "0x21CAE0", VA = "0x1021DAE0")]
		private void SetSelectImage(BarInfo barinfo, bool isOn)
		{
		}

		// Token: 0x06000EF1 RID: 3825 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EF1")]
		[Address(RVA = "0x21C0D0", Offset = "0x21B0D0", VA = "0x1021C0D0")]
		private void JumpRedDot()
		{
		}

		// Token: 0x06000EF2 RID: 3826 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EF2")]
		[Address(RVA = "0x21D950", Offset = "0x21C950", VA = "0x1021D950")]
		private void SetImageAdvance(BarInfo barinfo, float BeatTime, int barNum, int loopnum = 1)
		{
		}

		// Token: 0x04000EAB RID: 3755
		[Token(Token = "0x4000EAB")]
		private const int Default_Miss = -1;

		// Token: 0x04000EAC RID: 3756
		[Token(Token = "0x4000EAC")]
		[FieldOffset(Offset = "0xC")]
		private int curBar;

		// Token: 0x04000EAD RID: 3757
		[Token(Token = "0x4000EAD")]
		[FieldOffset(Offset = "0x10")]
		private System.Collections.Generic.List<int> m_DeviceIDs;

		// Token: 0x04000EAE RID: 3758
		[Token(Token = "0x4000EAE")]
		[FieldOffset(Offset = "0x14")]
		private System.Collections.Generic.Dictionary<int, System.Collections.Generic.List<RedNote>> m_PlayerHitList;

		// Token: 0x04000EAF RID: 3759
		[Token(Token = "0x4000EAF")]
		[FieldOffset(Offset = "0x18")]
		private System.Collections.Generic.Dictionary<int, System.Collections.Generic.List<RedNote>> CheckMissRedDic;

		// Token: 0x04000EB0 RID: 3760
		[Token(Token = "0x4000EB0")]
		[FieldOffset(Offset = "0x1C")]
		private StaffUI m_Panel;

		// Token: 0x04000EB1 RID: 3761
		[Token(Token = "0x4000EB1")]
		[FieldOffset(Offset = "0x20")]
		private System.Collections.Generic.Dictionary<BarInfo, float> m_BarStartTimeDic;

		// Token: 0x04000EB2 RID: 3762
		[Token(Token = "0x4000EB2")]
		[FieldOffset(Offset = "0x24")]
		private ScrollRect scrollRect;

		// Token: 0x04000EB3 RID: 3763
		[Token(Token = "0x4000EB3")]
		[FieldOffset(Offset = "0x28")]
		public StaffMain s_Main;

		// Token: 0x04000EB4 RID: 3764
		[Token(Token = "0x4000EB4")]
		[FieldOffset(Offset = "0x2C")]
		public BarInfo targetBarInfo;

		// Token: 0x04000EB5 RID: 3765
		[Token(Token = "0x4000EB5")]
		[FieldOffset(Offset = "0x30")]
		public BarInfo curBarInfo;

		// Token: 0x04000EB6 RID: 3766
		[Token(Token = "0x4000EB6")]
		[FieldOffset(Offset = "0x34")]
		private StaffPlay s_Play;

		// Token: 0x04000EB7 RID: 3767
		[Token(Token = "0x4000EB7")]
		[FieldOffset(Offset = "0x38")]
		private Tweener blueTween;

		// Token: 0x04000EB8 RID: 3768
		[Token(Token = "0x4000EB8")]
		[FieldOffset(Offset = "0x3C")]
		private Sequence redDotTween;

		// Token: 0x0200027F RID: 639
		[Token(Token = "0x200027F")]
		private struct sortTime
		{
			// Token: 0x04000EB9 RID: 3769
			[Token(Token = "0x4000EB9")]
			[FieldOffset(Offset = "0x0")]
			public float dis;

			// Token: 0x04000EBA RID: 3770
			[Token(Token = "0x4000EBA")]
			[FieldOffset(Offset = "0x4")]
			public int time;

			// Token: 0x04000EBB RID: 3771
			[Token(Token = "0x4000EBB")]
			[FieldOffset(Offset = "0x8")]
			public RedNote redinfo;
		}
	}
}
