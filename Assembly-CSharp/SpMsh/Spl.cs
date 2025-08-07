using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

namespace SpMsh
{
	// Token: 0x02000165 RID: 357
	[Token(Token = "0x2000165")]
	[SelectionBase]
	[ExecuteInEditMode]
	[DisallowMultipleComponent]
	public class Spl : MonoBehaviour
	{
		// Token: 0x170000BC RID: 188
		// (get) Token: 0x0600091A RID: 2330 RVA: 0x000032E8 File Offset: 0x000014E8
		// (set) Token: 0x0600091B RID: 2331 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000BC")]
		public bool IsLoop
		{
			[Token(Token = "0x600091A")]
			[Address(RVA = "0x2AC6D0", Offset = "0x2AB6D0", VA = "0x102AC6D0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600091B")]
			[Address(RVA = "0x2AC760", Offset = "0x2AB760", VA = "0x102AC760")]
			set
			{
			}
		}

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x0600091C RID: 2332 RVA: 0x00002050 File Offset: 0x00000250
		// (remove) Token: 0x0600091D RID: 2333 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x14000001")]
		public event ListChangeHandler<SpNode> NodeListChanged
		{
			[Token(Token = "0x600091C")]
			[Address(RVA = "0x2AC650", Offset = "0x2AB650", VA = "0x102AC650")]
			[System.Runtime.CompilerServices.CompilerGenerated]
			add
			{
			}
			[Token(Token = "0x600091D")]
			[Address(RVA = "0x2AC6E0", Offset = "0x2AB6E0", VA = "0x102AC6E0")]
			[System.Runtime.CompilerServices.CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x0600091E RID: 2334 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600091E")]
		[Address(RVA = "0x2AC060", Offset = "0x2AB060", VA = "0x102AC060")]
		private void Reset()
		{
		}

		// Token: 0x0600091F RID: 2335 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600091F")]
		[Address(RVA = "0x2ABB50", Offset = "0x2AAB50", VA = "0x102ABB50")]
		private void OnEnable()
		{
		}

		// Token: 0x06000920 RID: 2336 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000920")]
		[Address(RVA = "0x2AB060", Offset = "0x2AA060", VA = "0x102AB060")]
		public System.Collections.ObjectModel.ReadOnlyCollection<CubicBezierCurve> GetCurves()
		{
			return null;
		}

		// Token: 0x06000921 RID: 2337 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000921")]
		[Address(RVA = "0x2ABB60", Offset = "0x2AAB60", VA = "0x102ABB60")]
		private void RaiseNodeListChanged(ListChangedEventArgs<SpNode> args)
		{
		}

		// Token: 0x06000922 RID: 2338 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000922")]
		[Address(RVA = "0x2AC420", Offset = "0x2AB420", VA = "0x102AC420")]
		private void UpdateAfterCurveChanged()
		{
		}

		// Token: 0x06000923 RID: 2339 RVA: 0x00003300 File Offset: 0x00001500
		[Token(Token = "0x6000923")]
		[Address(RVA = "0x2AB7E0", Offset = "0x2AA7E0", VA = "0x102AB7E0")]
		public CurveSample GetSample(float t)
		{
			return default(CurveSample);
		}

		// Token: 0x06000924 RID: 2340 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000924")]
		[Address(RVA = "0x2AB000", Offset = "0x2AA000", VA = "0x102AB000")]
		public CubicBezierCurve GetCurve(float t)
		{
			return null;
		}

		// Token: 0x06000925 RID: 2341 RVA: 0x00003318 File Offset: 0x00001518
		[Token(Token = "0x6000925")]
		[Address(RVA = "0x2AB0A0", Offset = "0x2AA0A0", VA = "0x102AB0A0")]
		private int GetNodeIndexForTime(float t)
		{
			return 0;
		}

		// Token: 0x06000926 RID: 2342 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000926")]
		[Address(RVA = "0x2ABB90", Offset = "0x2AAB90", VA = "0x102ABB90")]
		public void RefreshCurves()
		{
		}

		// Token: 0x06000927 RID: 2343 RVA: 0x00003330 File Offset: 0x00001530
		[Token(Token = "0x6000927")]
		[Address(RVA = "0x2AB520", Offset = "0x2AA520", VA = "0x102AB520")]
		public CurveSample GetSampleAtDistance(float d)
		{
			return default(CurveSample);
		}

		// Token: 0x06000928 RID: 2344 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000928")]
		[Address(RVA = "0x2AAC20", Offset = "0x2A9C20", VA = "0x102AAC20")]
		public void AddNode(SpNode node)
		{
		}

		// Token: 0x06000929 RID: 2345 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000929")]
		[Address(RVA = "0x2AB8A0", Offset = "0x2AA8A0", VA = "0x102AB8A0")]
		public void InsertNode(int index, SpNode node)
		{
		}

		// Token: 0x0600092A RID: 2346 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600092A")]
		[Address(RVA = "0x2ABD80", Offset = "0x2AAD80", VA = "0x102ABD80")]
		public void RemoveNode(SpNode node)
		{
		}

		// Token: 0x0600092B RID: 2347 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600092B")]
		[Address(RVA = "0x2AC780", Offset = "0x2AB780", VA = "0x102AC780")]
		private void updateLoopBinding()
		{
		}

		// Token: 0x0600092C RID: 2348 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600092C")]
		[Address(RVA = "0x2AC260", Offset = "0x2AB260", VA = "0x102AC260")]
		private void StartNodeChanged(object sender, System.EventArgs e)
		{
		}

		// Token: 0x0600092D RID: 2349 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600092D")]
		[Address(RVA = "0x2AAE30", Offset = "0x2A9E30", VA = "0x102AAE30")]
		private void EndNodeChanged(object sender, System.EventArgs e)
		{
		}

		// Token: 0x0600092E RID: 2350 RVA: 0x00003348 File Offset: 0x00001548
		[Token(Token = "0x600092E")]
		[Address(RVA = "0x2AB230", Offset = "0x2AA230", VA = "0x102AB230")]
		public CurveSample GetProjectionSample(Vector3 pointToProject)
		{
			return default(CurveSample);
		}

		// Token: 0x0600092F RID: 2351 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600092F")]
		[Address(RVA = "0x2AC580", Offset = "0x2AB580", VA = "0x102AC580")]
		public Spl()
		{
		}

		// Token: 0x0400091C RID: 2332
		[Token(Token = "0x400091C")]
		[FieldOffset(Offset = "0xC")]
		public System.Collections.Generic.List<SpNode> nodes;

		// Token: 0x0400091D RID: 2333
		[Token(Token = "0x400091D")]
		[FieldOffset(Offset = "0x10")]
		[HideInInspector]
		public System.Collections.Generic.List<CubicBezierCurve> curves;

		// Token: 0x0400091E RID: 2334
		[Token(Token = "0x400091E")]
		[FieldOffset(Offset = "0x14")]
		public float Length;

		// Token: 0x0400091F RID: 2335
		[Token(Token = "0x400091F")]
		[FieldOffset(Offset = "0x18")]
		[SerializeField]
		private bool isLoop;

		// Token: 0x04000921 RID: 2337
		[Token(Token = "0x4000921")]
		[FieldOffset(Offset = "0x20")]
		[HideInInspector]
		public UnityEvent CurveChanged;

		// Token: 0x04000922 RID: 2338
		[Token(Token = "0x4000922")]
		[FieldOffset(Offset = "0x24")]
		private SpNode start;

		// Token: 0x04000923 RID: 2339
		[Token(Token = "0x4000923")]
		[FieldOffset(Offset = "0x28")]
		private SpNode end;
	}
}
