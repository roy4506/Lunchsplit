# LunchSplit

LunchSplit is a C# .NET 8 restaurant bill-splitting
application developed for CSCN72010 Software Quality I.

The project focuses on automated unit testing,
Test-Driven Development (TDD), bill calculations,
rounding, validation, and penny reconciliation.

## Features

- Calculates percentage tips
- Calculates fixed tips
- Supports bills with no tip
- Supports equal bill splitting
- Supports weighted bill splitting
- Supports excluding attendees from a split
- Includes tax in the grand total
- Supports Banker's rounding
- Supports rounding up and rounding down
- Reconciles fractional cents between attendees
- Validates bill and attendee information
- Generates formatted receipts
- Includes future TDD specifications for CSV export
  and payment processing

## Technologies

- C#
- .NET 8
- MSTest
- Visual Studio
- Git
- GitHub

## Project Structure

LunchSplit.core contains the production domain logic.

LunchSplit.Tests contains the MSTest unit test suite.

The primary production objects are:

- Bill
- Attendee
- Share
- Splitter
- Rounder
- BillValidator
- ReceiptFormatter

## Build Instructions

1. Open `Lunchsplit.sln` in Visual Studio.
2. Select `Build`.
3. Select `Rebuild Solution`.
4. Confirm that the solution builds without errors.

The project can also be built from a terminal using:

```bash
dotnet build