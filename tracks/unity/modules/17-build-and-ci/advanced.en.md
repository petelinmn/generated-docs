---
title: "Build and CI: advanced theory"
lang: en
track: unity
kind: module
doc: advanced
slug: 17-build-and-ci
part: 3
tags: [unity, build, ci-cd, il2cpp, batchmode]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Build and CI: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## The command line

```bash
Unity -batchmode -quit -projectPath . -executeMethod Build.Run -logFile build.log
```

`-executeMethod` calls a static method; a failure is reported by an exception or `EditorApplication.Exit` with a non-zero code. Tests are run separately and **without** `-quit`.

## Parsing arguments

```csharp
// A model of a CI build script: parse arguments, build, return an exit code.
foreach (var commandLine in new[]
{
    "-batchmode -quit -executeMethod Build.Run -target Windows -output out/game.exe",
    "-batchmode -quit -executeMethod Build.Run -target Switch",
})
{
    var parts = commandLine.Split(' ');
    var target = Value(parts, "-target");
    var output = Value(parts, "-output");
    var code = target is "Windows" or "Linux" && output is not null ? 0 : 1;
    Console.WriteLine($"target={target}, output={output ?? "(missing)"} -> exit code {code}");
}

static string? Value(string[] args, string name)
{
    var i = Array.IndexOf(args, name);
    return i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
}
```

```text
target=Windows, output=out/game.exe -> exit code 0
target=Switch, output=(missing) -> exit code 1
```

Own parameters are read from `Environment.GetCommandLineArgs()`.

## CI

`Library/` is cached so as not to import everything again; the license and signing keys are kept in secrets.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [Unity: Editor command line arguments](https://docs.unity.com/en-us/engine/6000.7/manual/unity-editor/command-line-arguments/editor)
- [Unity: Test Framework command line](https://docs.unity.com/en-us/engine/6000.7/manual/programming-environment/test-framework-introduction/reference-command-line)
