namespace LunchSplit.core
{
    public record ValidationResult(
        bool IsValid,
        string ErrorMessage);
}