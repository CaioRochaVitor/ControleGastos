namespace ControleGastos.Objects.Enum
{
    public enum EnumTables
    {
        Person = 1,
        Category = 2,
        Transaction = 3
    }

    public static class EnumTableModel
    {
        public static string GetTableName(this EnumTables table) => string.Concat("tb", ((int)table).ToString("D8"));
        public static string GetNameFieldId(this EnumTables table) => string.Concat(table.GetTableName(), "_id");
    }
}