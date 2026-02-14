# Invoice Manager & Credit Card Processing Kit

A professional-grade financial management application built with WPF and .NET 6.0.

## Features
* **Financial Modeling**: Robust Invoice and LineItem models.
* **Payment Gateway Simulation**: Credit card processing with Luhn validation and RestSharp.
* **High-Speed Search**: Integrated Lucene.NET indexing for instant record retrieval.
* **Embedded Browser**: Integrated CefSharp for external payment portal support.
* **Professional UI**: Intuit-inspired styling and responsive design.

## Prerequisites
* [.NET 6.0 SDK](https://dotnet.microsoft.com/download/dotnet/6.0)
* [Visual Studio 2022](https://visualstudio.microsoft.com/)

## Quick Start
1.  Run the setup script:
    `powershell -ExecutionPolicy Bypass -File scripts/setup_environment.ps1`
2.  Open the solution:
    `start InvoiceManager.sln`
3.  Build and Run:
    Press `F5` in Visual Studio.

## Project Structure
* `src/Models`: Data contracts for financial records.
* `src/Services`: Business logic for payments and search.
* `src/Data`: Local persistence handling.
* `src/Resources`: XAML styles and branding assets.

## Legal Notices
This software uses third-party libraries:
* Adobe (License terms apply to branding fonts)
* Microsoft (MIT License)
* Apache (Lucene.Net)
