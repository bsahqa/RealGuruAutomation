# SeleniumPOMFramework

A simple, production-ready Selenium Page Object Model framework in C# targeting .NET 7.

## How to open

1. Extract the ZIP.
2. Open `SeleniumPOMFramework.csproj` in Visual Studio 2022 or later.
3. Restore NuGet packages.
4. Update `appsettings.json` (BaseUrl, Headless) and `TestData/loginData.json` as needed.
5. Run tests via Test Explorer (NUnit) or `dotnet test`.

## Notes

- ChromeDriver package is included as a NuGet reference. If the browser version mismatch occurs, update the ChromeDriver package or use a driver manager.
- Reports will be generated in the `Reports` folder after test run.
- Logs will be written to `Logs/log.txt`.
