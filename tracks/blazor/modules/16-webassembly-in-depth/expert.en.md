---
title: "Blazor: WebAssembly — expert"
lang: en
track: blazor
kind: module
doc: expert
slug: 16-webassembly-in-depth
part: 3
tags: [blazor, webassembly, js-interop, lazy-loading, aot, trimming]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: WebAssembly — expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/)

## Under the hood

The browser downloads `blazor.webassembly.js`, the `dotnet.native.wasm` runtime and the application assemblies. Assemblies are packed in the Webcil format with the `.wasm` extension so that network filters do not block them. By default the assembly code is run by an interpreter (with partial compilation of hot parts); AOT compiles it to WebAssembly ahead of time.

## Size

Publishing the example of this module without the `wasm-tools` workload gives about 7 MB of `.wasm` files and about 3 MB compressed with Brotli. Publishing warns that without `wasm-tools` extra optimizations of the runtime are not performed.

| Tool | Effect |
|---|---|
| `wasm-tools` (`dotnet workload install wasm-tools`) | relinks the runtime for the application, gives access to AOT |
| `RunAOTCompilation` | faster computation, a noticeably bigger download |
| `InvariantGlobalization` | removes localization data |
| `BlazorWebAssemblyLazyLoad` | deferred assemblies |
| Trimming | removes unused code on publishing |

## Threads

By default everything runs on one UI thread: `Task.Run` does not move work to the background. Heavy computations are split into parts with `await Task.Yield()` or moved to a Web Worker; .NET 11 has the `blazorwebworker` template for that.

## Reference table

| Tool | Purpose |
|---|---|
| `WebAssemblyHostBuilder` | application setup |
| `IWebAssemblyHostEnvironment` | environment and base address |
| `OperatingSystem.IsBrowser()` | platform check |
| `RendererInfo` | where and how a component renders |
| `[JSImport]`, `[JSExport]`, `JSHost` | direct interop |
| `LazyAssemblyLoader` | loading deferred assemblies |
| `[SupportedOSPlatform("browser")]` | marks browser-only code |

## Gotchas

### Gotcha: works in Development, not after publishing

Publishing turns trimming on. Code found only by reflection may be removed; serialize with the `System.Text.Json` source generator.

### Gotcha: `Task.Run` does not free the UI

There is one thread, and the task runs on it.

### Gotcha: the client of a Blazor Web App also runs on the server

During prerendering a component from the `.Client` project renders on the server, where `[JSImport]` is unavailable and the services must be registered too.

### Gotcha: the path in `ImportAsync`

A relative path is counted from the `_framework` folder, hence `../js/interop.js` in the example.

## Trade-offs and alternatives

- **WebAssembly or Server.** No network delay on every action against a fast first load and code on the server.
- **Auto.** The first visit goes through the server, later ones run in the browser; the application must work in both modes.
- **AOT or the interpreter.** Only a measurement shows whether the speed pays for the size.

## Interview questions

**1. Where does Blazor WebAssembly code run?**

<details><summary>Answer</summary>

In the browser, in a .NET runtime compiled to WebAssembly.

</details>

**2. Why can secrets not be kept in the client?**

<details><summary>Answer</summary>

The user can download and read all the files.

</details>

**3. How does `[JSImport]` differ from `IJSRuntime`?**

<details><summary>Answer</summary>

It works only in the browser, supports synchronous calls and does not go through JSON.

</details>

**4. What is trimming and what is its danger?**

<details><summary>Answer</summary>

Removal of unused code; it may remove what is called only by reflection.

</details>

**5. When do you enable AOT?**

<details><summary>Answer</summary>

For heavy computation, if the bigger download is acceptable.

</details>

**6. How do you defer loading an assembly?**

<details><summary>Answer</summary>

`BlazorWebAssemblyLazyLoad` and `LazyAssemblyLoader` in `OnNavigateAsync`.

</details>

**7. Why does `Task.Run` not help?**

<details><summary>Answer</summary>

Execution is single-threaded.

</details>

**8. What is Webcil?**

<details><summary>Answer</summary>

A format for packing assemblies into `.wasm` files.

</details>

**9. Where does `IConfiguration` come from in standalone?**

<details><summary>Answer</summary>

From `wwwroot/appsettings.json` and the environment files, readable by everyone.

</details>

**10. Why does an API on another domain not answer the application?**

<details><summary>Answer</summary>

The browser requires CORS permission from the API.

</details>

## Related materials

- Next: [17 · Interactive Server in depth](../17-interactive-server-in-depth/expert.en.md)
- [Rendering performance](../15-rendering-performance/expert.en.md)

## Sources

- [WebAssembly build tools and AOT](https://learn.microsoft.com/aspnet/core/blazor/webassembly-build-tools-and-aot?view=aspnetcore-11.0)
- [Performance: app download size](https://learn.microsoft.com/aspnet/core/blazor/performance/app-download-size?view=aspnetcore-11.0)
- [ASP.NET Core 11 release notes](https://learn.microsoft.com/aspnet/core/release-notes/aspnetcore-11)
