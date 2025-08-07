using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Il2CppDummyDll;

namespace LitJson
{
	// Token: 0x0200029A RID: 666
	[Token(Token = "0x200029A")]
	public class JsonMapper
	{
		// Token: 0x06000FF8 RID: 4088 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000FF8")]
		[Address(RVA = "0x20FE00", Offset = "0x20EE00", VA = "0x1020FE00")]
		private static void AddArrayMetadata(System.Type type)
		{
		}

		// Token: 0x06000FF9 RID: 4089 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000FF9")]
		[Address(RVA = "0x2101B0", Offset = "0x20F1B0", VA = "0x102101B0")]
		private static void AddObjectMetadata(System.Type type)
		{
		}

		// Token: 0x06000FFA RID: 4090 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000FFA")]
		[Address(RVA = "0x210710", Offset = "0x20F710", VA = "0x10210710")]
		private static void AddTypeProperties(System.Type type)
		{
		}

		// Token: 0x06000FFB RID: 4091 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000FFB")]
		[Address(RVA = "0x210AF0", Offset = "0x20FAF0", VA = "0x10210AF0")]
		private static System.Reflection.MethodInfo GetConvOp(System.Type t1, System.Type t2)
		{
			return null;
		}

		// Token: 0x06000FFC RID: 4092 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000FFC")]
		[Address(RVA = "0x211150", Offset = "0x210150", VA = "0x10211150")]
		private static object ReadValue(System.Type inst_type, JsonReader reader)
		{
			return null;
		}

		// Token: 0x06000FFD RID: 4093 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000FFD")]
		[Address(RVA = "0x211E80", Offset = "0x210E80", VA = "0x10211E80")]
		private static IJsonWrapper ReadValue(WrapperFactory factory, JsonReader reader)
		{
			return null;
		}

		// Token: 0x06000FFE RID: 4094 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000FFE")]
		[Address(RVA = "0x211040", Offset = "0x210040", VA = "0x10211040")]
		private static void ReadSkip(JsonReader reader)
		{
		}

		// Token: 0x06000FFF RID: 4095 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000FFF")]
		[Address(RVA = "0x2122E0", Offset = "0x2112E0", VA = "0x102122E0")]
		private static void RegisterBaseExporters()
		{
		}

		// Token: 0x06001000 RID: 4096 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001000")]
		[Address(RVA = "0x212C90", Offset = "0x211C90", VA = "0x10212C90")]
		private static void RegisterBaseImporters()
		{
		}

		// Token: 0x06001001 RID: 4097 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001001")]
		[Address(RVA = "0x213A50", Offset = "0x212A50", VA = "0x10213A50")]
		private static void RegisterImporter(System.Collections.Generic.IDictionary<System.Type, System.Collections.Generic.IDictionary<System.Type, ImporterFunc>> table, System.Type json_type, System.Type value_type, ImporterFunc importer)
		{
		}

		// Token: 0x06001002 RID: 4098 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001002")]
		[Address(RVA = "0x2143F0", Offset = "0x2133F0", VA = "0x102143F0")]
		private static void WriteValue(object obj, JsonWriter writer, bool writer_is_private, int depth)
		{
		}

		// Token: 0x06001003 RID: 4099 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6001003")]
		[Address(RVA = "0x213BC0", Offset = "0x212BC0", VA = "0x10213BC0")]
		public static string ToJson(object obj)
		{
			return null;
		}

		// Token: 0x06001004 RID: 4100 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001004")]
		[Address(RVA = "0x213B70", Offset = "0x212B70", VA = "0x10213B70")]
		public static void ToJson(object obj, JsonWriter writer)
		{
		}

		// Token: 0x06001005 RID: 4101 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6001005")]
		[Address(RVA = "0x213D50", Offset = "0x212D50", VA = "0x10213D50")]
		public static JsonData ToObject(JsonReader reader)
		{
			return null;
		}

		// Token: 0x06001006 RID: 4102 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6001006")]
		[Address(RVA = "0x2140B0", Offset = "0x2130B0", VA = "0x102140B0")]
		public static JsonData ToObject(System.IO.TextReader reader)
		{
			return null;
		}

		// Token: 0x06001007 RID: 4103 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6001007")]
		[Address(RVA = "0x213EB0", Offset = "0x212EB0", VA = "0x10213EB0")]
		public static JsonData ToObject(string json)
		{
			return null;
		}

		// Token: 0x06001008 RID: 4104 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6001008")]
		public static T ToObject<T>(JsonReader reader)
		{
			return null;
		}

		// Token: 0x06001009 RID: 4105 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6001009")]
		public static T ToObject<T>(System.IO.TextReader reader)
		{
			return null;
		}

		// Token: 0x0600100A RID: 4106 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600100A")]
		public static T ToObject<T>(string json)
		{
			return null;
		}

		// Token: 0x0600100B RID: 4107 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600100B")]
		[Address(RVA = "0x214030", Offset = "0x213030", VA = "0x10214030")]
		public static object ToObject(string json, System.Type ConvertType)
		{
			return null;
		}

		// Token: 0x0600100C RID: 4108 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600100C")]
		[Address(RVA = "0x214240", Offset = "0x213240", VA = "0x10214240")]
		public static IJsonWrapper ToWrapper(WrapperFactory factory, JsonReader reader)
		{
			return null;
		}

		// Token: 0x0600100D RID: 4109 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600100D")]
		[Address(RVA = "0x214290", Offset = "0x213290", VA = "0x10214290")]
		public static IJsonWrapper ToWrapper(WrapperFactory factory, string json)
		{
			return null;
		}

		// Token: 0x0600100E RID: 4110 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600100E")]
		public static void RegisterExporter<T>(ExporterFunc<T> exporter)
		{
		}

		// Token: 0x0600100F RID: 4111 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600100F")]
		public static void RegisterImporter<TJson, TValue>(ImporterFunc<TJson, TValue> importer)
		{
		}

		// Token: 0x06001010 RID: 4112 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001010")]
		[Address(RVA = "0x214310", Offset = "0x213310", VA = "0x10214310")]
		public static void UnregisterExporters()
		{
		}

		// Token: 0x06001011 RID: 4113 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001011")]
		[Address(RVA = "0x214380", Offset = "0x213380", VA = "0x10214380")]
		public static void UnregisterImporters()
		{
		}

		// Token: 0x06001012 RID: 4114 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001012")]
		[Address(RVA = "0x1BFE80", Offset = "0x1BEE80", VA = "0x101BFE80")]
		public JsonMapper()
		{
		}

		// Token: 0x04000F3E RID: 3902
		[Token(Token = "0x4000F3E")]
		[FieldOffset(Offset = "0x0")]
		private static readonly int max_nesting_depth;

		// Token: 0x04000F3F RID: 3903
		[Token(Token = "0x4000F3F")]
		[FieldOffset(Offset = "0x4")]
		private static readonly System.IFormatProvider datetime_format;

		// Token: 0x04000F40 RID: 3904
		[Token(Token = "0x4000F40")]
		[FieldOffset(Offset = "0x8")]
		private static readonly System.Collections.Generic.IDictionary<System.Type, ExporterFunc> base_exporters_table;

		// Token: 0x04000F41 RID: 3905
		[Token(Token = "0x4000F41")]
		[FieldOffset(Offset = "0xC")]
		private static readonly System.Collections.Generic.IDictionary<System.Type, ExporterFunc> custom_exporters_table;

		// Token: 0x04000F42 RID: 3906
		[Token(Token = "0x4000F42")]
		[FieldOffset(Offset = "0x10")]
		private static readonly System.Collections.Generic.IDictionary<System.Type, System.Collections.Generic.IDictionary<System.Type, ImporterFunc>> base_importers_table;

		// Token: 0x04000F43 RID: 3907
		[Token(Token = "0x4000F43")]
		[FieldOffset(Offset = "0x14")]
		private static readonly System.Collections.Generic.IDictionary<System.Type, System.Collections.Generic.IDictionary<System.Type, ImporterFunc>> custom_importers_table;

		// Token: 0x04000F44 RID: 3908
		[Token(Token = "0x4000F44")]
		[FieldOffset(Offset = "0x18")]
		private static readonly System.Collections.Generic.IDictionary<System.Type, ArrayMetadata> array_metadata;

		// Token: 0x04000F45 RID: 3909
		[Token(Token = "0x4000F45")]
		[FieldOffset(Offset = "0x1C")]
		private static readonly object array_metadata_lock;

		// Token: 0x04000F46 RID: 3910
		[Token(Token = "0x4000F46")]
		[FieldOffset(Offset = "0x20")]
		private static readonly System.Collections.Generic.IDictionary<System.Type, System.Collections.Generic.IDictionary<System.Type, System.Reflection.MethodInfo>> conv_ops;

		// Token: 0x04000F47 RID: 3911
		[Token(Token = "0x4000F47")]
		[FieldOffset(Offset = "0x24")]
		private static readonly object conv_ops_lock;

		// Token: 0x04000F48 RID: 3912
		[Token(Token = "0x4000F48")]
		[FieldOffset(Offset = "0x28")]
		private static readonly System.Collections.Generic.IDictionary<System.Type, ObjectMetadata> object_metadata;

		// Token: 0x04000F49 RID: 3913
		[Token(Token = "0x4000F49")]
		[FieldOffset(Offset = "0x2C")]
		private static readonly object object_metadata_lock;

		// Token: 0x04000F4A RID: 3914
		[Token(Token = "0x4000F4A")]
		[FieldOffset(Offset = "0x30")]
		private static readonly System.Collections.Generic.IDictionary<System.Type, System.Collections.Generic.IList<PropertyMetadata>> type_properties;

		// Token: 0x04000F4B RID: 3915
		[Token(Token = "0x4000F4B")]
		[FieldOffset(Offset = "0x34")]
		private static readonly object type_properties_lock;

		// Token: 0x04000F4C RID: 3916
		[Token(Token = "0x4000F4C")]
		[FieldOffset(Offset = "0x38")]
		private static readonly JsonWriter static_writer;

		// Token: 0x04000F4D RID: 3917
		[Token(Token = "0x4000F4D")]
		[FieldOffset(Offset = "0x3C")]
		private static readonly object static_writer_lock;
	}
}
