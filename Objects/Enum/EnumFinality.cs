namespace ControleGastos.Objects.Enum
{
    public enum EnumFinality
    {
        Revenue = 1,
        Expense = 2,
        Both = 3
    }

    public static class EnumFinalityModel
    {
        public static string GetDescription(this EnumFinality finality)
        {
            return finality switch
            {
                EnumFinality.Revenue => "Receita",
                EnumFinality.Expense => "Despesa",
                EnumFinality.Both => "Ambas",
                _ => "",
            };
        }
    }
}