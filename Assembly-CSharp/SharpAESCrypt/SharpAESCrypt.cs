using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using Il2CppDummyDll;

namespace SharpAESCrypt
{
	// Token: 0x020002C0 RID: 704
	[Token(Token = "0x20002C0")]
	public class SharpAESCrypt : System.IO.Stream
	{
		// Token: 0x06001145 RID: 4421 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001145")]
		[Address(RVA = "0x22FB80", Offset = "0x22EB80", VA = "0x1022FB80")]
		public static void SetPasswords(System.Collections.Generic.Dictionary<int, string> passwords)
		{
		}

		// Token: 0x17000262 RID: 610
		// (get) Token: 0x06001146 RID: 4422 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000262")]
		private System.Security.Cryptography.CryptoStream Crypto
		{
			[Token(Token = "0x6001146")]
			[Address(RVA = "0x231020", Offset = "0x230020", VA = "0x10231020")]
			get
			{
				return null;
			}
		}

		// Token: 0x06001147 RID: 4423 RVA: 0x00006C78 File Offset: 0x00004E78
		[Token(Token = "0x6001147")]
		[Address(RVA = "0x22E6E0", Offset = "0x22D6E0", VA = "0x1022E6E0")]
		public static bool IsAESFile(byte[] buff)
		{
			return default(bool);
		}

		// Token: 0x06001148 RID: 4424 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001148")]
		[Address(RVA = "0x22EC50", Offset = "0x22DC50", VA = "0x1022EC50")]
		private void ReadEncryptionHeader(string password)
		{
		}

		// Token: 0x06001149 RID: 4425 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001149")]
		[Address(RVA = "0x22FBD0", Offset = "0x22EBD0", VA = "0x1022FBD0")]
		private void WriteEncryptionHeader()
		{
		}

		// Token: 0x0600114A RID: 4426 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600114A")]
		[Address(RVA = "0x230390", Offset = "0x22F390", VA = "0x10230390")]
		private void WriteExtension(string identifier, byte[] value)
		{
		}

		// Token: 0x0600114B RID: 4427 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600114B")]
		[Address(RVA = "0x22FA00", Offset = "0x22EA00", VA = "0x1022FA00")]
		internal static byte[] RepeatRead(System.IO.Stream stream, int count)
		{
			return null;
		}

		// Token: 0x0600114C RID: 4428 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600114C")]
		[Address(RVA = "0x22E1A0", Offset = "0x22D1A0", VA = "0x1022E1A0")]
		public static void Encrypt(string password, System.IO.Stream input, System.IO.Stream output, int passwordID = 0)
		{
		}

		// Token: 0x0600114D RID: 4429 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600114D")]
		[Address(RVA = "0x22DE20", Offset = "0x22CE20", VA = "0x1022DE20")]
		public static void Decrypt(string password, System.IO.Stream input, System.IO.Stream output)
		{
		}

		// Token: 0x0600114E RID: 4430 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600114E")]
		[Address(RVA = "0x22E030", Offset = "0x22D030", VA = "0x1022E030")]
		public static void Encrypt(string password, string inputfile, string outputfile)
		{
		}

		// Token: 0x0600114F RID: 4431 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600114F")]
		[Address(RVA = "0x22E270", Offset = "0x22D270", VA = "0x1022E270")]
		public static void Encrypt(int passwordID, string inputfile, string outputfile)
		{
		}

		// Token: 0x06001150 RID: 4432 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001150")]
		[Address(RVA = "0x22DC00", Offset = "0x22CC00", VA = "0x1022DC00")]
		public static void Decrypt(string password, string inputfile, string outputfile)
		{
		}

		// Token: 0x06001151 RID: 4433 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001151")]
		[Address(RVA = "0x230730", Offset = "0x22F730", VA = "0x10230730")]
		public SharpAESCrypt(string password, System.IO.Stream stream, OperationMode mode, int passwordID = 0)
		{
		}

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x06001152 RID: 4434 RVA: 0x00006C90 File Offset: 0x00004E90
		// (set) Token: 0x06001153 RID: 4435 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000263")]
		public byte Version
		{
			[Token(Token = "0x6001152")]
			[Address(RVA = "0x231120", Offset = "0x230120", VA = "0x10231120")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6001153")]
			[Address(RVA = "0x231180", Offset = "0x230180", VA = "0x10231180")]
			set
			{
			}
		}

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x06001154 RID: 4436 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000264")]
		public System.Collections.Generic.IList<System.Collections.Generic.KeyValuePair<string, byte[]>> Extensions
		{
			[Token(Token = "0x6001154")]
			[Address(RVA = "0x231040", Offset = "0x230040", VA = "0x10231040")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x06001155 RID: 4437 RVA: 0x00006CA8 File Offset: 0x00004EA8
		[Token(Token = "0x17000265")]
		public override bool CanRead
		{
			[Token(Token = "0x6001155")]
			[Address(RVA = "0x230F60", Offset = "0x22FF60", VA = "0x10230F60", Slot = "7")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x06001156 RID: 4438 RVA: 0x00006CC0 File Offset: 0x00004EC0
		[Token(Token = "0x17000266")]
		public override bool CanSeek
		{
			[Token(Token = "0x6001156")]
			[Address(RVA = "0x230FA0", Offset = "0x22FFA0", VA = "0x10230FA0", Slot = "8")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x06001157 RID: 4439 RVA: 0x00006CD8 File Offset: 0x00004ED8
		[Token(Token = "0x17000267")]
		public override bool CanWrite
		{
			[Token(Token = "0x6001157")]
			[Address(RVA = "0x230FE0", Offset = "0x22FFE0", VA = "0x10230FE0", Slot = "10")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06001158 RID: 4440 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001158")]
		[Address(RVA = "0x22E6A0", Offset = "0x22D6A0", VA = "0x1022E6A0", Slot = "20")]
		public override void Flush()
		{
		}

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x06001159 RID: 4441 RVA: 0x00006CF0 File Offset: 0x00004EF0
		[Token(Token = "0x17000268")]
		public override long Length
		{
			[Token(Token = "0x6001159")]
			[Address(RVA = "0x2310A0", Offset = "0x2300A0", VA = "0x102310A0", Slot = "11")]
			get
			{
				return 0L;
			}
		}

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x0600115A RID: 4442 RVA: 0x00006D08 File Offset: 0x00004F08
		// (set) Token: 0x0600115B RID: 4443 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000269")]
		public override long Position
		{
			[Token(Token = "0x600115A")]
			[Address(RVA = "0x2310E0", Offset = "0x2300E0", VA = "0x102310E0", Slot = "12")]
			get
			{
				return 0L;
			}
			[Token(Token = "0x600115B")]
			[Address(RVA = "0x231130", Offset = "0x230130", VA = "0x10231130", Slot = "13")]
			set
			{
			}
		}

		// Token: 0x0600115C RID: 4444 RVA: 0x00006D20 File Offset: 0x00004F20
		[Token(Token = "0x600115C")]
		[Address(RVA = "0x22FAE0", Offset = "0x22EAE0", VA = "0x1022FAE0", Slot = "29")]
		public override long Seek(long offset, System.IO.SeekOrigin origin)
		{
			return 0L;
		}

		// Token: 0x0600115D RID: 4445 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600115D")]
		[Address(RVA = "0x22FB30", Offset = "0x22EB30", VA = "0x1022FB30", Slot = "30")]
		public override void SetLength(long value)
		{
		}

		// Token: 0x0600115E RID: 4446 RVA: 0x00006D38 File Offset: 0x00004F38
		[Token(Token = "0x600115E")]
		[Address(RVA = "0x22F6C0", Offset = "0x22E6C0", VA = "0x1022F6C0", Slot = "31")]
		public override int Read(byte[] buffer, int offset, int count)
		{
			return 0;
		}

		// Token: 0x0600115F RID: 4447 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600115F")]
		[Address(RVA = "0x2304D0", Offset = "0x22F4D0", VA = "0x102304D0", Slot = "34")]
		public override void Write(byte[] buffer, int offset, int count)
		{
		}

		// Token: 0x06001160 RID: 4448 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001160")]
		[Address(RVA = "0x22E3F0", Offset = "0x22D3F0", VA = "0x1022E3F0")]
		public void FlushFinalBlock()
		{
		}

		// Token: 0x06001161 RID: 4449 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001161")]
		[Address(RVA = "0x22DEE0", Offset = "0x22CEE0", VA = "0x1022DEE0", Slot = "19")]
		protected override void Dispose(bool disposing)
		{
		}

		// Token: 0x06001162 RID: 4450 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001162")]
		[Address(RVA = "0x22E970", Offset = "0x22D970", VA = "0x1022E970")]
		public static void Main(string[] args)
		{
		}

		// Token: 0x0400110B RID: 4363
		[Token(Token = "0x400110B")]
		[FieldOffset(Offset = "0x0")]
		public static string PASSWORD_ENCODING;

		// Token: 0x0400110C RID: 4364
		[Token(Token = "0x400110C")]
		[FieldOffset(Offset = "0x4")]
		private static readonly byte[] MAGIC_HEADER;

		// Token: 0x0400110D RID: 4365
		[Token(Token = "0x400110D")]
		[FieldOffset(Offset = "0x8")]
		private static readonly byte[] MAGIC_HEADER20;

		// Token: 0x0400110E RID: 4366
		[Token(Token = "0x400110E")]
		[FieldOffset(Offset = "0xC")]
		private static readonly byte[] MAGIC_HEADER21;

		// Token: 0x0400110F RID: 4367
		[Token(Token = "0x400110F")]
		public const byte MAX_FILE_VERSION = 21;

		// Token: 0x04001110 RID: 4368
		[Token(Token = "0x4001110")]
		private const int BLOCK_SIZE = 16;

		// Token: 0x04001111 RID: 4369
		[Token(Token = "0x4001111")]
		private const int IV_SIZE = 16;

		// Token: 0x04001112 RID: 4370
		[Token(Token = "0x4001112")]
		private const int KEY_SIZE = 32;

		// Token: 0x04001113 RID: 4371
		[Token(Token = "0x4001113")]
		private const int HASH_SIZE = 32;

		// Token: 0x04001114 RID: 4372
		[Token(Token = "0x4001114")]
		[FieldOffset(Offset = "0x14")]
		private System.IO.Stream m_stream;

		// Token: 0x04001115 RID: 4373
		[Token(Token = "0x4001115")]
		[FieldOffset(Offset = "0x18")]
		private OperationMode m_mode;

		// Token: 0x04001116 RID: 4374
		[Token(Token = "0x4001116")]
		[FieldOffset(Offset = "0x1C")]
		private System.Security.Cryptography.CryptoStream m_crypto;

		// Token: 0x04001117 RID: 4375
		[Token(Token = "0x4001117")]
		[FieldOffset(Offset = "0x20")]
		private System.Security.Cryptography.HMAC m_hmac;

		// Token: 0x04001118 RID: 4376
		[Token(Token = "0x4001118")]
		[FieldOffset(Offset = "0x24")]
		private int m_length;

		// Token: 0x04001119 RID: 4377
		[Token(Token = "0x4001119")]
		[FieldOffset(Offset = "0x28")]
		private SharpAESCrypt.SetupHelper m_helper;

		// Token: 0x0400111A RID: 4378
		[Token(Token = "0x400111A")]
		[FieldOffset(Offset = "0x2C")]
		private System.Collections.Generic.List<System.Collections.Generic.KeyValuePair<string, byte[]>> m_extensions;

		// Token: 0x0400111B RID: 4379
		[Token(Token = "0x400111B")]
		[FieldOffset(Offset = "0x30")]
		private byte m_version;

		// Token: 0x0400111C RID: 4380
		[Token(Token = "0x400111C")]
		[FieldOffset(Offset = "0x31")]
		private bool m_hasWrittenHeader;

		// Token: 0x0400111D RID: 4381
		[Token(Token = "0x400111D")]
		[FieldOffset(Offset = "0x32")]
		private bool m_hasFlushedFinalBlock;

		// Token: 0x0400111E RID: 4382
		[Token(Token = "0x400111E")]
		[FieldOffset(Offset = "0x38")]
		private long m_payloadLength;

		// Token: 0x0400111F RID: 4383
		[Token(Token = "0x400111F")]
		[FieldOffset(Offset = "0x40")]
		private long m_readcount;

		// Token: 0x04001120 RID: 4384
		[Token(Token = "0x4001120")]
		[FieldOffset(Offset = "0x48")]
		private byte m_paddingSize;

		// Token: 0x04001121 RID: 4385
		[Token(Token = "0x4001121")]
		[FieldOffset(Offset = "0x49")]
		private bool m_hasReadFooter;

		// Token: 0x04001122 RID: 4386
		[Token(Token = "0x4001122")]
		[FieldOffset(Offset = "0x4C")]
		public int m_PasswordID;

		// Token: 0x04001123 RID: 4387
		[Token(Token = "0x4001123")]
		[FieldOffset(Offset = "0x10")]
		private static System.Collections.Generic.Dictionary<int, string> m_Passwords;

		// Token: 0x04001124 RID: 4388
		[Token(Token = "0x4001124")]
		[FieldOffset(Offset = "0x14")]
		public static string Extension_CreatedByIdentifier;

		// Token: 0x04001125 RID: 4389
		[Token(Token = "0x4001125")]
		[FieldOffset(Offset = "0x18")]
		public static bool Extension_InsertCreateByIdentifier;

		// Token: 0x04001126 RID: 4390
		[Token(Token = "0x4001126")]
		[FieldOffset(Offset = "0x19")]
		public static bool Extension_InsertTimeStamp;

		// Token: 0x04001127 RID: 4391
		[Token(Token = "0x4001127")]
		[FieldOffset(Offset = "0x1A")]
		public static bool Extension_InsertPlaceholder;

		// Token: 0x04001128 RID: 4392
		[Token(Token = "0x4001128")]
		[FieldOffset(Offset = "0x1B")]
		public static byte DefaultFileVersion;

		// Token: 0x020002C1 RID: 705
		[Token(Token = "0x20002C1")]
		public class SetupHelper : System.IDisposable
		{
			// Token: 0x06001164 RID: 4452 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001164")]
			[Address(RVA = "0x22DA50", Offset = "0x22CA50", VA = "0x1022DA50")]
			public SetupHelper(OperationMode mode, string password, byte[] iv)
			{
			}

			// Token: 0x06001165 RID: 4453 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x6001165")]
			[Address(RVA = "0x22CF80", Offset = "0x22BF80", VA = "0x1022CF80")]
			private byte[] EncodePassword(string password)
			{
				return null;
			}

			// Token: 0x1700026A RID: 618
			// (get) Token: 0x06001166 RID: 4454 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x1700026A")]
			public byte[] IV1
			{
				[Token(Token = "0x6001166")]
				[Address(RVA = "0x1F3D60", Offset = "0x1F2D60", VA = "0x101F3D60")]
				get
				{
					return null;
				}
			}

			// Token: 0x06001167 RID: 4455 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x6001167")]
			[Address(RVA = "0x22D6E0", Offset = "0x22C6E0", VA = "0x1022D6E0")]
			private byte[] GenerateIv1()
			{
				return null;
			}

			// Token: 0x06001168 RID: 4456 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x6001168")]
			[Address(RVA = "0x22D3C0", Offset = "0x22C3C0", VA = "0x1022D3C0")]
			private byte[] GenerateAESKey1(byte[] password)
			{
				return null;
			}

			// Token: 0x06001169 RID: 4457 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x6001169")]
			[Address(RVA = "0x22D910", Offset = "0x22C910", VA = "0x1022D910")]
			private byte[] GenerateIv2()
			{
				return null;
			}

			// Token: 0x0600116A RID: 4458 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x600116A")]
			[Address(RVA = "0x22D680", Offset = "0x22C680", VA = "0x1022D680")]
			private byte[] GenerateAESKey2()
			{
				return null;
			}

			// Token: 0x0600116B RID: 4459 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x600116B")]
			[Address(RVA = "0x22D150", Offset = "0x22C150", VA = "0x1022D150")]
			public byte[] EncryptAESKey2()
			{
				return null;
			}

			// Token: 0x0600116C RID: 4460 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x600116C")]
			[Address(RVA = "0x22C8C0", Offset = "0x22B8C0", VA = "0x1022C8C0")]
			public byte[] CalculateKeyHmac()
			{
				return null;
			}

			// Token: 0x0600116D RID: 4461 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x600116D")]
			[Address(RVA = "0x22CC10", Offset = "0x22BC10", VA = "0x1022CC10")]
			private byte[] DigestRandomBytes(byte[] bytes, int repetitions)
			{
				return null;
			}

			// Token: 0x0600116E RID: 4462 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x600116E")]
			[Address(RVA = "0x22C930", Offset = "0x22B930", VA = "0x1022C930")]
			public System.Security.Cryptography.ICryptoTransform CreateCryptoStream(OperationMode mode)
			{
				return null;
			}

			// Token: 0x0600116F RID: 4463 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x600116F")]
			[Address(RVA = "0x22D970", Offset = "0x22C970", VA = "0x1022D970")]
			public System.Security.Cryptography.HMAC GetHMAC()
			{
				return null;
			}

			// Token: 0x06001170 RID: 4464 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x6001170")]
			[Address(RVA = "0x22C990", Offset = "0x22B990", VA = "0x1022C990")]
			public byte[] DecryptAESKey2(byte[] data)
			{
				return null;
			}

			// Token: 0x06001171 RID: 4465 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001171")]
			[Address(RVA = "0x22D9D0", Offset = "0x22C9D0", VA = "0x1022D9D0")]
			public void SetBulkKeyToKey1()
			{
			}

			// Token: 0x06001172 RID: 4466 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001172")]
			[Address(RVA = "0x22CED0", Offset = "0x22BED0", VA = "0x1022CED0", Slot = "4")]
			public void Dispose()
			{
			}

			// Token: 0x04001129 RID: 4393
			[Token(Token = "0x4001129")]
			[FieldOffset(Offset = "0x0")]
			private static readonly byte[] DEFAULT_MAC;

			// Token: 0x0400112A RID: 4394
			[Token(Token = "0x400112A")]
			private const string HASH_ALGORITHM = "SHA-256";

			// Token: 0x0400112B RID: 4395
			[Token(Token = "0x400112B")]
			private const string CRYPT_ALGORITHM = "Rijndael";

			// Token: 0x0400112C RID: 4396
			[Token(Token = "0x400112C")]
			private const string RAND_ALGORITHM = "SHA1PRNG";

			// Token: 0x0400112D RID: 4397
			[Token(Token = "0x400112D")]
			private const string HMAC_ALGORITHM = "HmacSHA256";

			// Token: 0x0400112E RID: 4398
			[Token(Token = "0x400112E")]
			[FieldOffset(Offset = "0x8")]
			private System.Security.Cryptography.SymmetricAlgorithm m_crypt;

			// Token: 0x0400112F RID: 4399
			[Token(Token = "0x400112F")]
			[FieldOffset(Offset = "0xC")]
			private System.Security.Cryptography.HashAlgorithm m_hash;

			// Token: 0x04001130 RID: 4400
			[Token(Token = "0x4001130")]
			[FieldOffset(Offset = "0x10")]
			private System.Security.Cryptography.RandomNumberGenerator m_rand;

			// Token: 0x04001131 RID: 4401
			[Token(Token = "0x4001131")]
			[FieldOffset(Offset = "0x14")]
			private System.Security.Cryptography.HMAC m_hmac;

			// Token: 0x04001132 RID: 4402
			[Token(Token = "0x4001132")]
			[FieldOffset(Offset = "0x18")]
			private byte[] m_iv1;

			// Token: 0x04001133 RID: 4403
			[Token(Token = "0x4001133")]
			[FieldOffset(Offset = "0x1C")]
			private byte[] m_aesKey1;

			// Token: 0x04001134 RID: 4404
			[Token(Token = "0x4001134")]
			[FieldOffset(Offset = "0x20")]
			private byte[] m_iv2;

			// Token: 0x04001135 RID: 4405
			[Token(Token = "0x4001135")]
			[FieldOffset(Offset = "0x24")]
			private byte[] m_aesKey2;
		}

		// Token: 0x020002C2 RID: 706
		[Token(Token = "0x20002C2")]
		private class StreamHider : System.IO.Stream
		{
			// Token: 0x06001174 RID: 4468 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001174")]
			[Address(RVA = "0x231690", Offset = "0x230690", VA = "0x10231690")]
			public StreamHider(System.IO.Stream stream, int count)
			{
			}

			// Token: 0x1700026B RID: 619
			// (get) Token: 0x06001175 RID: 4469 RVA: 0x00006D50 File Offset: 0x00004F50
			[Token(Token = "0x1700026B")]
			public override bool CanRead
			{
				[Token(Token = "0x6001175")]
				[Address(RVA = "0x2316F0", Offset = "0x2306F0", VA = "0x102316F0", Slot = "7")]
				get
				{
					return default(bool);
				}
			}

			// Token: 0x1700026C RID: 620
			// (get) Token: 0x06001176 RID: 4470 RVA: 0x00006D68 File Offset: 0x00004F68
			[Token(Token = "0x1700026C")]
			public override bool CanSeek
			{
				[Token(Token = "0x6001176")]
				[Address(RVA = "0x231720", Offset = "0x230720", VA = "0x10231720", Slot = "8")]
				get
				{
					return default(bool);
				}
			}

			// Token: 0x1700026D RID: 621
			// (get) Token: 0x06001177 RID: 4471 RVA: 0x00006D80 File Offset: 0x00004F80
			[Token(Token = "0x1700026D")]
			public override bool CanWrite
			{
				[Token(Token = "0x6001177")]
				[Address(RVA = "0x231750", Offset = "0x230750", VA = "0x10231750", Slot = "10")]
				get
				{
					return default(bool);
				}
			}

			// Token: 0x06001178 RID: 4472 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001178")]
			[Address(RVA = "0x2314B0", Offset = "0x2304B0", VA = "0x102314B0", Slot = "20")]
			public override void Flush()
			{
			}

			// Token: 0x1700026E RID: 622
			// (get) Token: 0x06001179 RID: 4473 RVA: 0x00006D98 File Offset: 0x00004F98
			[Token(Token = "0x1700026E")]
			public override long Length
			{
				[Token(Token = "0x6001179")]
				[Address(RVA = "0x231780", Offset = "0x230780", VA = "0x10231780", Slot = "11")]
				get
				{
					return 0L;
				}
			}

			// Token: 0x0600117A RID: 4474 RVA: 0x00006DB0 File Offset: 0x00004FB0
			[Token(Token = "0x600117A")]
			[Address(RVA = "0x2315E0", Offset = "0x2305E0", VA = "0x102315E0", Slot = "29")]
			public override long Seek(long offset, System.IO.SeekOrigin origin)
			{
				return 0L;
			}

			// Token: 0x0600117B RID: 4475 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600117B")]
			[Address(RVA = "0x231620", Offset = "0x230620", VA = "0x10231620", Slot = "30")]
			public override void SetLength(long value)
			{
			}

			// Token: 0x1700026F RID: 623
			// (get) Token: 0x0600117C RID: 4476 RVA: 0x00006DC8 File Offset: 0x00004FC8
			// (set) Token: 0x0600117D RID: 4477 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x1700026F")]
			public override long Position
			{
				[Token(Token = "0x600117C")]
				[Address(RVA = "0x2317B0", Offset = "0x2307B0", VA = "0x102317B0", Slot = "12")]
				get
				{
					return 0L;
				}
				[Token(Token = "0x600117D")]
				[Address(RVA = "0x2317E0", Offset = "0x2307E0", VA = "0x102317E0", Slot = "13")]
				set
				{
				}
			}

			// Token: 0x0600117E RID: 4478 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600117E")]
			[Address(RVA = "0x231650", Offset = "0x230650", VA = "0x10231650", Slot = "34")]
			public override void Write(byte[] buffer, int offset, int count)
			{
			}

			// Token: 0x0600117F RID: 4479 RVA: 0x00006DE0 File Offset: 0x00004FE0
			[Token(Token = "0x600117F")]
			[Address(RVA = "0x2314E0", Offset = "0x2304E0", VA = "0x102314E0", Slot = "31")]
			public override int Read(byte[] buffer, int offset, int count)
			{
				return 0;
			}

			// Token: 0x04001136 RID: 4406
			[Token(Token = "0x4001136")]
			[FieldOffset(Offset = "0x14")]
			private System.IO.Stream m_stream;

			// Token: 0x04001137 RID: 4407
			[Token(Token = "0x4001137")]
			[FieldOffset(Offset = "0x18")]
			private int m_hiddenByteCount;
		}
	}
}
