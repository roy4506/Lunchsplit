using System;
using System.Collections.Generic;
using System.Linq;

namespace LunchSplit.core
{
    public class Splitter
    {
        public decimal ComputeTip(
            decimal subtotal,
            TipMode mode,
            decimal tipInput)
        {
            if (subtotal < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(subtotal));
            }

            if (mode == TipMode.Fixed && tipInput < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(tipInput));
            }

            if (mode == TipMode.None)
            {
                return 0m;
            }

            if (mode == TipMode.Percent)
            {
                return subtotal * (tipInput / 100m);
            }

            if (mode == TipMode.Fixed)
            {
                return tipInput;
            }

            return 0m;
        }

        public List<Share> CalculateShares(
            Bill bill,
            List<Attendee> attendees,
            RoundingMode roundingMode)
        {
            // Find attendees who are included in the split
            List<Attendee> includedAttendees =
                attendees.Where(a => a.Included).ToList();

            // Nobody is included
            if (includedAttendees.Count == 0)
            {
                throw new InvalidOperationException(
                    "At least one attendee must be included.");
            }

            // Add the weights of included attendees
            int totalWeight =
                includedAttendees.Sum(a => a.Weight);

            // Prevent division by zero
            if (totalWeight == 0)
            {
                throw new InvalidOperationException(
                    "Total attendee weight cannot be zero.");
            }

            decimal tip = ComputeTip(
                bill.Subtotal,
                bill.TipMode,
                bill.TipInput);

            decimal grandTotal =
                bill.Subtotal + bill.Tax + tip;

            List<Share> rawShares = new List<Share>();

            foreach (Attendee attendee in attendees)
            {
                // Excluded attendees receive $0
                if (!attendee.Included)
                {
                    rawShares.Add(
                        new Share(attendee.Name, 0m));

                    continue;
                }

                decimal amount =
                    grandTotal * attendee.Weight / totalWeight;

                rawShares.Add(
                    new Share(attendee.Name, amount));
            }

            Rounder rounder = new Rounder();

            return rounder.RoundShares(
                rawShares,
                roundingMode);
        }
    }
}