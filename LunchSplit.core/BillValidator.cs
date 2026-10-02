using System.Collections.Generic;
using System.Linq;

namespace LunchSplit.core
{
    public class BillValidator
    {
        public ValidationResult Validate(
            Bill bill,
            List<Attendee> attendees)
        {
            if (bill.Subtotal < 0)
            {
                return new ValidationResult(
                    false,
                    "Subtotal cannot be negative.");
            }

            if (bill.Tax < 0)
            {
                return new ValidationResult(
                    false,
                    "Tax cannot be negative.");
            }

            if (attendees == null || attendees.Count == 0)
            {
                return new ValidationResult(
                    false,
                    "At least one attendee is required.");
            }

            if (attendees.Any(a => a.Weight < 0))
            {
                return new ValidationResult(
                    false,
                    "Attendee weight cannot be negative.");
            }

            return new ValidationResult(true, string.Empty);
        }
    }
}