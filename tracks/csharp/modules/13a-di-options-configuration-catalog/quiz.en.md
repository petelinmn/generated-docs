---
title: "Quiz: DI, Options and Configuration catalog"
lang: en
track: csharp
kind: module
doc: quiz
slug: 13a-di-options-configuration-catalog
part: 2
tags: [dependency-injection, service-lifetime, configuration, options-pattern, options-validation]
versions: ".NET 11, C# 15; Microsoft.Extensions.* 11.0.1"
status: verified
updated: 2026-12-22
---

# Quiz: DI, Options and Configuration catalog

🌐 [Русский](quiz.ru.md) · **English**

> Marks: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 The `IStep` interface is registered twice: `Validate`, then `Save`. What does `GetRequiredService<IStep>()` return?

- A. `Validate`
- B. `Save`
- C. an exception about two registrations
- D. both objects

<details><summary>Answer</summary>

**B.** A single request gets the last registration; `GetServices<IStep>()` returns both, in registration order. → [Basics](basics.en.md#several-registrations-of-one-interface)

</details>

## 2. 🟢 What does the code print?

```csharp
var config = new ConfigurationBuilder()
    .AddInMemoryCollection(new Dictionary<string, string?> { ["Mail:Host"] = "a" })
    .AddInMemoryCollection(new Dictionary<string, string?> { ["MAIL:HOST"] = "b" })
    .Build();
Console.WriteLine(config["mail:host"]);
```

<details><summary>Answer</summary>

**`b`.** Keys are case-insensitive, and a later source overrides an earlier one. → [Basics](basics.en.md#configuration)

</details>

## 3. 🟢 Which environment variable sets `Mail:Port`?

- A. `Mail:Port`
- B. `Mail__Port`
- C. `Mail.Port`
- D. `Mail_Port`

<details><summary>Answer</summary>

**B.** A double underscore is replaced with `:`; a colon in variable names is not valid on all systems. → [Basics](basics.en.md#which-sources-exist)

</details>

## 4. 🟢 A service must read settings that change without a restart, and it lives for the whole application. What do you inject?

- A. `IOptions<T>`
- B. `IOptionsSnapshot<T>`
- C. `IOptionsMonitor<T>`
- D. `IConfiguration` and read strings every time

<details><summary>Answer</summary>

**C.** `IOptions` does not update, `IOptionsSnapshot` is scoped and is not injected into a singleton, D loses types and validation. → [Basics](basics.en.md#the-options-pattern)

</details>

## 5. 🟢 What does `monitor.Get("primray")` return if only `"primary"` and `"backup"` are configured?

<details><summary>Answer</summary>

An object with default values, **without an error**. That is why option names are worth keeping in constants. → [Basics](basics.en.md#named-options)

</details>

## 6. 🟡 In what order do the configurators run?

```csharp
services.PostConfigure<Mail>(_ => Console.Write("post "));
services.Configure<Mail>(_ => Console.Write("first "));
services.Configure<Mail>(_ => Console.Write("second "));
_ = sp.GetRequiredService<IOptions<Mail>>().Value;
```

<details><summary>Answer</summary>

**`first second post`.** All `Configure` run in registration order, and `PostConfigure` after them, even if registered first. → [Advanced](advanced.en.md#options-configuration-order)

</details>

## 7. 🟡 Find the bug

```csharp
services.AddScoped<AppDbContext>();
services.AddSingleton<PriceCache>();        // PriceCache(AppDbContext db)
```

<details><summary>Answer</summary>

A captive dependency: `PriceCache` holds one database context for the whole application lifetime. `ValidateScopes` and `ValidateOnBuild` report `Cannot consume scoped service … from singleton …`. Use `IServiceScopeFactory`. → [Advanced](advanced.en.md#captive-dependency)

</details>

## 8. 🟡 Which statements about disposal are true? (several answers)

- A. the container disposes the services it created in reverse order of creation
- B. the container disposes an object passed to `AddSingleton(instance)`
- C. a transient `IDisposable` from the root provider is released only with the provider
- D. a service with only `IAsyncDisposable` can be released by a synchronous `Dispose` of the scope

<details><summary>Answer</summary>

**A, C.** A ready instance belongs to you (B is false). D throws `InvalidOperationException`: `DisposeAsync` is needed. → [Advanced](advanced.en.md#disposal)

</details>

## 9. 🟡 Asynchronous validation `Validate(async (o, ct) => …)` is registered without `ValidateOnStart`. What happens on `IOptions<T>.Value`?

<details><summary>Answer</summary>

`OptionsValidationException`: asynchronous validation does not run on the synchronous path. With `ValidateOnStart` it runs when the host starts. → [Advanced](advanced.en.md#asynchronous-validation-net-11)

</details>

## 10. 🟡 What does the code print?

```csharp
var holder = new Holder();   // Holder { List<string> Tags = ["default"] }
new ConfigurationBuilder()
    .AddInMemoryCollection(new Dictionary<string, string?> { ["Tags:0"] = "x" })
    .Build().Bind(holder);
Console.WriteLine(string.Join(",", holder.Tags));
```

<details><summary>Answer</summary>

**`default,x`.** Binding appends to a list rather than replacing it. → [Expert](expert.en.md#lists-are-appended-not-replaced)

</details>

## 11. 🔴 A singleton is registered with a factory that resolves a scoped service from `sp`. Does `ValidateOnBuild` catch it?

<details><summary>Answer</summary>

No: factories are not analyzed, `ValidateOnBuild` builds plans only from constructors. The error appears at the first resolution (with `ValidateScopes`), and without the checks the object silently becomes eternal. → [Expert](expert.en.md#interview-questions)

</details>

## 12. 🔴 Why is `IOptionsSnapshot<T>` expensive in a high-load service?

- A. it blocks all threads
- B. it runs all configurators and the configuration binding again in every scope
- C. it reads a file from disk on every request
- D. it recompiles the type

<details><summary>Answer</summary>

**B.** The value is created in every scope, that is, on every request; in the measurement 28 µs and 3.3 KB versus tens of nanoseconds for `IOptions`. No file is read: the provider data in memory is used. → [Expert](expert.en.md#cost)

</details>

## 13. 🔴 What does the monitor do if the settings fail validation after a file change?

<details><summary>Answer</summary>

`OnChange` is not called, and the next access to `CurrentValue` throws `OptionsValidationException`. The application does not crash by itself. → [Expert](expert.en.md#an-invalid-reload)

</details>
