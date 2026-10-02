namespace LunchSplit.core
{
    public record Bill(
        decimal Subtotal,
        decimal Tax,
        TipMode TipMode,
        decimal TipInput)
    {
        public decimal GrandTotal =>
            Subtotal + Tax + CalculateTip();

        private decimal CalculateTip()
        {
            return TipMode switch
            {
                TipMode.Percent => Subtotal * (TipInput / 100m),
                TipMode.Fixed => TipInput,
                _ => 0m
            };
        }
    }
}