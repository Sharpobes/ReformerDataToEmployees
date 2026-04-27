namespace ReformerDataToEmployees
{
    /// <summary>
    /// Одна запись выплаты: месяц и сумма.
    /// </summary>
    internal class Payment
    {
        public string Month { get; set; }
        public decimal Amount { get; set; }
    }
}
