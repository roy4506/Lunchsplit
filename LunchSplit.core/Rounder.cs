namespace LunchSplit.core
{
    public class Rounder
    {
        public List<Share> RoundShares(
            List<Share> rawShares,
            RoundingMode mode)
        {
            if (rawShares.Count == 0)
            {
                return new List<Share>();
            }

            if (mode == RoundingMode.None)
            {
                return rawShares
                    .Select(s => new Share(s.Name, s.Amount))
                    .ToList();
            }

            decimal originalTotal = rawShares.Sum(s => s.Amount);

            List<Share> roundedShares = rawShares
                .Select(s => new Share(
                    s.Name,
                    RoundAmount(s.Amount, mode)))
                .ToList();

            decimal targetTotal =
                Math.Round(originalTotal, 2, MidpointRounding.ToEven);

            decimal roundedTotal =
                roundedShares.Sum(s => s.Amount);

            decimal difference = targetTotal - roundedTotal;

            int index = 0;

            while (difference != 0 && mode == RoundingMode.Bankers)
            {
                decimal adjustment =
                    difference > 0 ? 0.01m : -0.01m;

                Share current = roundedShares[index];

                roundedShares[index] = new Share(
                    current.Name,
                    current.Amount + adjustment);

                difference -= adjustment;

                index++;

                if (index >= roundedShares.Count)
                {
                    index = 0;
                }
            }

            return roundedShares;
        }

        private decimal RoundAmount(
            decimal amount,
            RoundingMode mode)
        {
            return mode switch
            {
                RoundingMode.Bankers =>
                    Math.Round(amount, 2, MidpointRounding.ToEven),

                RoundingMode.RoundUp =>
                    Math.Ceiling(amount * 100m) / 100m,

                RoundingMode.RoundDown =>
                    Math.Floor(amount * 100m) / 100m,

                _ => amount
            };
        }
    }
}