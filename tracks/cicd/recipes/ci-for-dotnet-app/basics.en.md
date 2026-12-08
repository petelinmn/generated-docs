---
title: "CI for a .NET application: basics"
lang: en
track: cicd
kind: recipe
doc: basics
slug: ci-for-dotnet-app
part: 2
tags: [cicd, github-actions, dotnet, testing, code-coverage, nuget]
versions: ".NET SDK 11.0.100, xunit.v3 4.0.3, actionlint 1.7.12"
status: draft
updated: 2026-12-08
---

# CI for a .NET application: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The minimal working solution: one workflow for pushes to `main` and pull requests. The solution is a library and a test project.

## What gets built

`App.slnx`:

```xml
<Solution>
  <Folder Name="/src/">
    <Project Path="src/Pricing/Pricing.csproj" />
  </Folder>
  <Folder Name="/tests/">
    <Project Path="tests/Pricing.Tests/Pricing.Tests.csproj" />
  </Folder>
</Solution>
```

`global.json`:

```json
{
  "test": {
    "runner": "Microsoft.Testing.Platform"
  }
}
```

`src/Pricing/Discount.cs`:

```csharp
namespace Pricing;

public static class Discount
{
    public static decimal Apply(decimal price, int percent)
    {
        if (percent is < 0 or > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(percent));
        }

        return price - price * percent / 100m;
    }
}
```

`tests/Pricing.Tests/Pricing.Tests.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <IsPackable>false</IsPackable>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="xunit.v3" Version="4.0.3" />
    <PackageReference Include="Microsoft.Testing.Extensions.CodeCoverage" Version="18.12.0" />
    <PackageReference Include="Microsoft.Testing.Extensions.TrxReport" Version="2.5.2" />
  </ItemGroup>
  <ItemGroup>
    <ProjectReference Include="../../src/Pricing/Pricing.csproj" />
  </ItemGroup>
</Project>
```

`tests/Pricing.Tests/DiscountTests.cs`:

```csharp
using Xunit;

namespace Pricing.Tests;

public class DiscountTests
{
    [Theory]
    [InlineData(200, 10, 180)]
    [InlineData(200, 0, 200)]
    public void Applies_percent(decimal price, int percent, decimal expected) =>
        Assert.Equal(expected, Discount.Apply(price, percent));
}
```

`global.json` switches `dotnet test` to Microsoft.Testing.Platform, which xUnit v3 runs on.

## Locally first

```console
$ dotnet restore
  Restored src/Pricing/Pricing.csproj (in 57 ms).
  Restored tests/Pricing.Tests/Pricing.Tests.csproj (in 199 ms).
```

```console
$ dotnet build -c Release --no-restore
  Pricing -> src/Pricing/bin/Release/net11.0/Pricing.dll
  Pricing.Tests -> tests/Pricing.Tests/bin/Release/net11.0/Pricing.Tests.dll
Build succeeded.
    0 Warning(s)
    0 Error(s)
```

```console
$ dotnet test -c Release --no-build
tests/Pricing.Tests/bin/Release/net11.0/Pricing.Tests.dll (net11.0|x64) passed [+2/x0/?0] (427ms)
Test run summary: Passed!
  total: 2
  failed: 0
  succeeded: 2
  skipped: 0
```

## The workflow

`.github/workflows/ci.yml`:

```yaml
name: ci
on:
  push:
    branches: [main]
  pull_request:
jobs:
  build:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - uses: actions/setup-dotnet@v6
        with:
          dotnet-version: 11.0.x
      - run: dotnet restore
      - run: dotnet build -c Release --no-restore
      - run: dotnet test -c Release --no-build
```

This is enough for a pull request to show whether the code builds and the tests pass.

## A failing test

With 170 expected instead of 180 in the test data:

```console
$ dotnet test -c Release --no-build
failed Pricing.Tests.DiscountTests.Applies_percent(price: 200, percent: 10, expected: 170) (99ms)
  Assert.Equal() Failure: Values differ
  Expected: 170
  Actual:   180
tests/Pricing.Tests/bin/Release/net11.0/Pricing.Tests.dll (net11.0|x64) failed with 1 error(s) [+1/x1/?0] (452ms)
  total: 2
  failed: 1
  succeeded: 1
$ echo $?
2
```

A non-zero code stops the job. Code 2 means tests failed.

## Related materials

- [Advanced theory](advanced.en.md)
- [04 · Build and test](../../modules/04-build-and-test/overview.en.md)
- [07 · Reusable workflows](../../modules/07-reusable-workflows-and-actions/overview.en.md)
- [09 · Quality gates](../../modules/09-quality-gates/overview.en.md)
- [Unit testing in C#](../../../csharp/modules/16-testing-unit/overview.en.md)
- [actionlint](../../tools/actionlint/overview.en.md)

## Sources

- [Building and testing .NET](https://docs.github.com/en/actions/tutorials/build-and-test-code/net)
- [actions/setup-dotnet](https://github.com/actions/setup-dotnet/blob/v6/README.md)
- [dotnet test with Microsoft.Testing.Platform](https://learn.microsoft.com/en-us/dotnet/core/testing/unit-testing-with-dotnet-test)
- [NuGet lock files](https://learn.microsoft.com/en-us/nuget/consume-packages/package-references-in-project-files#locking-dependencies)
- [NuGet Trusted Publishing](https://learn.microsoft.com/en-us/nuget/nuget-org/trusted-publishing)
