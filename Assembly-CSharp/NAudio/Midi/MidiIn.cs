using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace NAudio.Midi
{
	// Token: 0x02000188 RID: 392
	[Token(Token = "0x2000188")]
	public class MidiIn : System.IDisposable
	{
		// Token: 0x14000003 RID: 3
		// (add) Token: 0x060009F5 RID: 2549 RVA: 0x00002050 File Offset: 0x00000250
		// (remove) Token: 0x060009F6 RID: 2550 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x14000003")]
		public event System.EventHandler<MidiInMessageEventArgs> MessageReceived
		{
			[Token(Token = "0x60009F5")]
			[Address(RVA = "0x2C3280", Offset = "0x2C2280", VA = "0x102C3280")]
			[System.Runtime.CompilerServices.CompilerGenerated]
			add
			{
			}
			[Token(Token = "0x60009F6")]
			[Address(RVA = "0x2C33E0", Offset = "0x2C23E0", VA = "0x102C33E0")]
			[System.Runtime.CompilerServices.CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x060009F7 RID: 2551 RVA: 0x00002050 File Offset: 0x00000250
		// (remove) Token: 0x060009F8 RID: 2552 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x14000004")]
		public event System.EventHandler<MidiInMessageEventArgs> ErrorReceived
		{
			[Token(Token = "0x60009F7")]
			[Address(RVA = "0x2C3200", Offset = "0x2C2200", VA = "0x102C3200")]
			[System.Runtime.CompilerServices.CompilerGenerated]
			add
			{
			}
			[Token(Token = "0x60009F8")]
			[Address(RVA = "0x2C3360", Offset = "0x2C2360", VA = "0x102C3360")]
			[System.Runtime.CompilerServices.CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x060009F9 RID: 2553 RVA: 0x00003750 File Offset: 0x00001950
		[Token(Token = "0x170000D5")]
		public static int NumberOfDevices
		{
			[Token(Token = "0x60009F9")]
			[Address(RVA = "0x2C3300", Offset = "0x2C2300", VA = "0x102C3300")]
			get
			{
				return 0;
			}
		}

		// Token: 0x060009FA RID: 2554 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009FA")]
		[Address(RVA = "0x2C3030", Offset = "0x2C2030", VA = "0x102C3030")]
		public MidiIn(int deviceNo)
		{
		}

		// Token: 0x060009FB RID: 2555 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009FB")]
		[Address(RVA = "0x2C2AA0", Offset = "0x2C1AA0", VA = "0x102C2AA0")]
		public void Close()
		{
		}

		// Token: 0x060009FC RID: 2556 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009FC")]
		[Address(RVA = "0x2C2AA0", Offset = "0x2C1AA0", VA = "0x102C2AA0", Slot = "4")]
		public void Dispose()
		{
		}

		// Token: 0x060009FD RID: 2557 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009FD")]
		[Address(RVA = "0x2C2E80", Offset = "0x2C1E80", VA = "0x102C2E80")]
		public void Start()
		{
		}

		// Token: 0x060009FE RID: 2558 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009FE")]
		[Address(RVA = "0x2C2F60", Offset = "0x2C1F60", VA = "0x102C2F60")]
		public void Stop()
		{
		}

		// Token: 0x060009FF RID: 2559 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009FF")]
		[Address(RVA = "0x2C2DB0", Offset = "0x2C1DB0", VA = "0x102C2DB0")]
		public void Reset()
		{
		}

		// Token: 0x06000A00 RID: 2560 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A00")]
		[Address(RVA = "0x2C29C0", Offset = "0x2C19C0", VA = "0x102C29C0")]
		private void Callback(System.IntPtr midiInHandle, MidiInterop.MidiInMessage message, System.IntPtr userData, System.IntPtr messageParameter1, System.IntPtr messageParameter2)
		{
		}

		// Token: 0x06000A01 RID: 2561 RVA: 0x00003768 File Offset: 0x00001968
		[Token(Token = "0x6000A01")]
		[Address(RVA = "0x2C2B10", Offset = "0x2C1B10", VA = "0x102C2B10")]
		public static MidiInCapabilities DeviceInfo(int midiInDeviceNumber)
		{
			return default(MidiInCapabilities);
		}

		// Token: 0x06000A02 RID: 2562 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A02")]
		[Address(RVA = "0x2C2C90", Offset = "0x2C1C90", VA = "0x102C2C90", Slot = "5")]
		protected virtual void Dispose(bool disposing)
		{
		}

		// Token: 0x06000A03 RID: 2563 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A03")]
		[Address(RVA = "0x2C2D00", Offset = "0x2C1D00", VA = "0x102C2D00", Slot = "1")]
		protected override void Finalize()
		{
		}

		// Token: 0x04000A85 RID: 2693
		[Token(Token = "0x4000A85")]
		[FieldOffset(Offset = "0x8")]
		private System.IntPtr hMidiIn;

		// Token: 0x04000A86 RID: 2694
		[Token(Token = "0x4000A86")]
		[FieldOffset(Offset = "0xC")]
		public bool disposed;

		// Token: 0x04000A87 RID: 2695
		[Token(Token = "0x4000A87")]
		[FieldOffset(Offset = "0x10")]
		private MidiInterop.MidiInCallback callback;
	}
}
