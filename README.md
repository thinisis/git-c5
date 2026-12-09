# KiemThuTuDong

C#/.NET 6 NUnit project for Selenium login test cases driven by `TestCase/TestCase.xlsx`.

## Build

```bash
dotnet build
```

## Test

```bash
dotnet test
```

The login page URL defaults to the original demo site. Override it when testing another environment:

```bash
LOGIN_TEST_URL=https://example.test/Account/Login dotnet test
```

Chrome and a compatible ChromeDriver must be available for the Selenium test.
