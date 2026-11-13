
# LunchSplit — Assignment 3 Code Map

## Repository Structure

### Source Code

- `LunchSplit.core/`
  - Core application logic
  - `Payments/` — Payment interfaces, models, and coordinator

- `LunchSplit.Infrastructure/`
  - Square payment integration
  - `SquarePaymentService.cs`
  - `SquareSandboxSettings.cs`

### Test Code

- `LunchSplit.Tests/`
  - `PaymentProcessorMoqTests.cs`
    - M3-03: Zero amount validation
    - M3-04: Four-person payment split
    - M3-05: Declined payment
    - M3-06: Payment timeout
    - M3-07: Partial batch failure

  - `SquareSandboxTests.cs`
    - M3-01: Successful Sandbox payment
    - M3-02: Declined Sandbox payment
    - M3-08: Zero amount validation
    - M3-09: Invalid precision validation
    - M3-10: Transaction status retrieval

## Testing Framework

- MSTest
- Moq
- Square Sandbox API

## Configuration

Square Sandbox credentials are provided through
environment variables or a local `.runsettings` file.

Credentials must not be committed to Git.
