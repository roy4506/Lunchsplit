namespace LunchSplit.core
{
	public record Bill(
		decimal Subtotal,
		decimal Tax,
		TipMode TipMode,
		decimal TipInput)
	{
		public decimal GrandTotal
		{
			get
			{
				decimal tip = TipMode switch
				{
					TipMode.Percent => Subtotal * (TipInput / 100m),
					TipMode.Fixed => TipInput,
					_ => 0m
				};

				return Subtotal + Tax + tip;
			}
		}
	}
}