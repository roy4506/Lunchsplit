using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LunchSplit.core
{
    public class ReceiptFormatter
    {
        public string Format(
            Bill bill,
            List<Attendee> attendees,
            List<Share> roundedShares)
        {
            StringBuilder receipt = new StringBuilder();

            decimal tip = bill.TipMode switch
            {
                TipMode.Percent => bill.Subtotal * (bill.TipInput / 100m),
                TipMode.Fixed => bill.TipInput,
                _ => 0m
            };

            decimal grandTotal =
                bill.Subtotal + bill.Tax + tip;

            receipt.AppendLine("===== LunchSplit Receipt =====");
            receipt.AppendLine($"Subtotal: ${bill.Subtotal:F2}");
            receipt.AppendLine($"Tax: ${bill.Tax:F2}");
            receipt.AppendLine($"Tip: ${tip:F2}");
            receipt.AppendLine($"Grand Total: ${grandTotal:F2}");
            receipt.AppendLine();

            receipt.AppendLine("Individual Shares:");

            foreach (Share share in roundedShares)
            {
                receipt.AppendLine(
                    $"{share.Name}: ${share.Amount:F2}");
            }

            receipt.AppendLine();
            receipt.AppendLine("===== Metadata =====");
            receipt.AppendLine("Student Name: Chinonso Nneji");
            receipt.AppendLine(
                $"Date: {DateTime.Now:yyyy-MM-dd}");
            receipt.AppendLine(
                $"Created: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");

            return receipt.ToString();
        }
    }
}