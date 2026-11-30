class ParameterConverter :
    WriteOnlyJsonConverter<SqlParameter>
{
    static AsyncLocal<bool> omitName = new();

    public static void OmitName() =>
        omitName.Value = true;

    public static void ClearOmitName() =>
        omitName.Value = false;

    public override void Write(VerifyJsonWriter writer, SqlParameter parameter)
    {
        writer.WriteStartObject();
        if (!omitName.Value)
        {
            writer.WriteMember(parameter, parameter.ParameterName, "Name");
        }
        writer.WriteMember(parameter, GetValue(parameter), "Value");

        var (tempDbType, tempSqlDbType, tempSqlValue) = InferExpectedProperties(parameter);
        if (!IsExpectedSqlValue(parameter, tempSqlValue))
        {
            writer.WriteMember(parameter, parameter.SqlValue, "SqlValue");
        }

        if (tempDbType != parameter.DbType)
        {
            writer.WriteMember(parameter, parameter.DbType, "DbType");
        }

        if (tempSqlDbType != parameter.SqlDbType &&
            parameter.SqlDbType != parameter.DbType.ToSqlDbType())
        {
            writer.WriteMember(parameter, parameter.SqlDbType, "SqlDbType");
        }

        if (parameter.Direction != ParameterDirection.Input)
        {
            writer.WriteMember(parameter, parameter.Direction, "Direction");
        }

        if (parameter.Offset != 0)
        {
            writer.WriteMember(parameter, parameter.Offset, "Offset");
        }

        if (parameter.Precision != 0)
        {
            writer.WriteMember(parameter, parameter.Precision, "Precision");
        }

        if (parameter.Scale != 0)
        {
            writer.WriteMember(parameter, parameter.Scale, "Scale");
        }

        if (parameter.Size != 0)
        {
            writer.WriteMember(parameter, parameter.Size, "Size");
        }

        if (parameter.CompareInfo != SqlCompareOptions.None)
        {
            writer.WriteMember(parameter, parameter.CompareInfo, "CompareInfo");
        }

        if (parameter.IsNullable)
        {
            writer.WriteMember(parameter, parameter.IsNullable, "IsNullable");
        }

        if (parameter.LocaleId != 0)
        {
            writer.WriteMember(parameter, parameter.LocaleId, "LocaleId");
        }

        if (parameter.SourceColumn != "")
        {
            writer.WriteMember(parameter, parameter.SourceColumn, "SourceColumn");
        }

        if (parameter.SourceVersion != DataRowVersion.Current)
        {
            writer.WriteMember(parameter, parameter.SourceVersion, "SourceVersion");
        }

        if (parameter.TypeName != "")
        {
            writer.WriteMember(parameter, parameter.TypeName, "TypeName");
        }

        if (parameter.ForceColumnEncryption)
        {
            writer.WriteMember(parameter, parameter.ForceColumnEncryption, "ForceColumnEncryption");
        }

        if (parameter.UdtTypeName != "")
        {
            writer.WriteMember(parameter, parameter.UdtTypeName, "UdtTypeName");
        }

        if (parameter.SourceColumnNullMapping)
        {
            writer.WriteMember(parameter, parameter.SourceColumnNullMapping, "SourceColumnNullMapping");
        }

        if (parameter.XmlSchemaCollectionDatabase != "")
        {
            writer.WriteMember(parameter, parameter.XmlSchemaCollectionDatabase, "XmlSchemaCollectionDatabase");
        }

        if (parameter.XmlSchemaCollectionName != "")
        {
            writer.WriteMember(parameter, parameter.XmlSchemaCollectionName, "XmlSchemaCollectionName");
        }

        if (parameter.XmlSchemaCollectionOwningSchema != "")
        {
            writer.WriteMember(parameter, parameter.XmlSchemaCollectionOwningSchema, "XmlSchemaCollectionOwningSchema");
        }

        writer.WriteEndObject();
    }

    internal static bool IsOnlyValue(SqlParameter parameter)
    {
        var (tempDbType, tempSqlDbType, tempSqlValue) = InferExpectedProperties(parameter);
        return IsExpectedSqlValue(parameter, tempSqlValue) &&
               tempDbType == parameter.DbType &&
               (tempSqlDbType == parameter.SqlDbType ||
                parameter.SqlDbType == parameter.DbType.ToSqlDbType()) &&
               parameter is
               {
                   Direction: ParameterDirection.Input,
                   Offset: 0,
                   Precision: 0,
                   Scale: 0,
                   Size: 0,
                   CompareInfo: SqlCompareOptions.None,
                   IsNullable: false,
                   LocaleId: 0,
                   SourceColumn: "",
                   SourceVersion: DataRowVersion.Current,
                   TypeName: "",
                   ForceColumnEncryption: false,
                   UdtTypeName: "",
                   SourceColumnNullMapping: false,
                   XmlSchemaCollectionDatabase: "",
                   XmlSchemaCollectionName: "",
                   XmlSchemaCollectionOwningSchema: ""
               };
    }

    /// <summary>
    /// The value, with the null of a SqlTypes type, such as SqlInt32.Null, replaced by DBNull. Most
    /// members of a SqlTypes type, including Value, throw when it is null, so it can not be serialized.
    /// </summary>
    internal static object? GetValue(SqlParameter parameter)
    {
        var value = parameter.Value;
        if (IsSqlNull(value))
        {
            return DBNull.Value;
        }

        return value;
    }

    static bool IsSqlNull(object? value) =>
        value is INullable { IsNull: true };

    // A null SqlValue can not be serialized, and is always expected, since Value is also null
    static bool IsExpectedSqlValue(SqlParameter parameter, object? expected)
    {
        var sqlValue = parameter.SqlValue;
        return IsSqlNull(sqlValue) ||
               sqlValue == parameter.Value ||
               Equals(sqlValue, expected);
    }

    static (DbType? dbType, SqlDbType? sqlDbType, object? sqlValue) InferExpectedProperties(SqlParameter parameter)
    {
        var value = GetValue(parameter);
        if (value == null)
        {
            return (null, null, null);
        }

        var temp = new SqlParameter("temp", value);
        return (temp.DbType, temp.SqlDbType, temp.SqlValue);
    }
}