# PlaywrightReqnrollAPI

A BDD (Behavior-Driven Development) API testing project using Reqnroll and RestSharp to test the Automation Exercise API (https://automationexercise.com/api_list).

## Project Structure

- **Features/**: Gherkin feature files defining API test scenarios
- **StepDefinitions/**: C# step implementations for API interactions
- **allureConfig.json**: Allure reporting configuration
- **reqnroll.json**: Reqnroll framework configuration

## Prerequisites

- .NET 8.0 SDK
- Java (for Allure reporting)
- Allure command-line tool

## Setup

1. Clone the repository
2. Restore dependencies: `dotnet restore`
3. Build the project: `dotnet build`

## Running Tests

```bash
# Run all tests
dotnet test

# Run with Allure reporting
dotnet test
allure generate bin/Debug/net8.0/allure-results --output allure-report --clean
allure open allure-report
```

## API Endpoints Tested

- User registration and login
- Product operations (GET, POST, DELETE)
- Cart operations
- Order management
- Search functionality

## Technologies

- **Reqnroll**: BDD framework for .NET
- **RestSharp**: HTTP client library
- **NUnit**: Unit testing framework
- **Allure**: Test reporting framework
- **Newtonsoft.Json**: JSON serialization/deserialization
