
using System;
using System.IO;
using System.Text.Json;

namespace LunchSplit.Infrastructure;

/// <summary>
/// Loads Square Sandbox credentials from configuration.
/// </summary>
public record SquareSandboxSettings(
    string AccessToken,
    string LocationId)
{
    public static SquareSandboxSettings Load(string path)
    {
        // Read environment variables first.
        string? token = Environment.GetEnvironmentVariable(
            "SQUARE_SANDBOX_ACCESS_TOKEN");

        string? location = Environment.GetEnvironmentVariable(
            "SQUARE_SANDBOX_LOCATION_ID");

        // Use JSON configuration if environment variables are missing.
        if (string.IsNullOrWhiteSpace(token) ||
            string.IsNullOrWhiteSpace(location))
        {
            if (!File.Exists(path))
            {
                throw new InvalidOperationException(
                    "Square Sandbox credentials are missing.");
            }

            using var document = JsonDocument.Parse(
                File.ReadAllText(path));

            var square = document.RootElement.GetProperty("Square");

            token ??= square.GetProperty("AccessToken").GetString();
            location ??= square.GetProperty("LocationId").GetString();
        }

        if (string.IsNullOrWhiteSpace(token) ||
            string.IsNullOrWhiteSpace(location) ||
            token.StartsWith("YOUR_") ||
            location.StartsWith("YOUR_"))
        {
            throw new InvalidOperationException(
                "Configure valid Square Sandbox credentials.");
        }

        return new SquareSandboxSettings(token, location);
    }
}
