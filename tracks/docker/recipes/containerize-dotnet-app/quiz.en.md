---
title: "Quiz: Containerizing an ASP.NET Core application"
lang: en
track: docker
kind: recipe
doc: quiz
slug: containerize-dotnet-app
part: 2
tags: [docker,dotnet,aspnet-core,multi-stage-build,dockerfile,non-root,nuget]
versions: "Docker 29.6, .NET SDK 10.0.302, ASP.NET Core runtime 10.0.10"
status: draft
updated: 2026-12-05
---

# Quiz: Containerizing an ASP.NET Core application

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Which image is used at the build stage?

- A) `alpine` without .NET
- B) `dotnet/sdk`
- C) `dotnet/aspnet`
- D) `scratch`

<details><summary>Answer</summary>

**B.** The SDK contains the compiler.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Which image is used to run?

- A) `docker:dind`
- B) `busybox`
- C) `dotnet/aspnet`
- D) `dotnet/sdk`

<details><summary>Answer</summary>

**C.** It is lighter than the SDK.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does `COPY --from=build /app .` copy?

- A) The source code
- B) The SDK image
- C) The NuGet cache
- D) The publish output from the build stage

<details><summary>Answer</summary>

**D.** Only the output lands in the final image.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 How does the application start in the container?

- A) `dotnet Web.dll`
- B) `Web.csproj`
- C) `dotnet build`
- D) `docker run`

<details><summary>Answer</summary>

**A.** The DLL name matches the project.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 Why copy only the `.csproj` first and run `restore`?

- A) To shrink the code
- B) So the package layer is cached
- C) To speed up the network
- D) It is a NuGet requirement

<details><summary>Answer</summary>

**B.** Sources change more often than dependencies.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 How to run the container not as root in the official images?

- A) `--privileged`
- B) You cannot
- C) `USER $APP_UID`
- D) `USER root`

<details><summary>Answer</summary>

**C.** The image defines the user `app`.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Which port does the application listen on by default in .NET 8+ images?

- A) 80
- B) 5000
- C) 443
- D) 8080

<details><summary>Answer</summary>

**D.** Changed via `ASPNETCORE_HTTP_PORTS`.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What happens if `COPY . .` comes before `dotnet restore`?

- A) Any code edit resets the package cache
- B) Nothing
- C) The build will not start
- D) The image shrinks

<details><summary>Answer</summary>

**A.** The layer depends on all files.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 What does the `aspnet` image contain?

- A) Sources
- B) The shared runtimes without a compiler
- C) The whole SDK
- D) Only the Linux kernel

<details><summary>Answer</summary>

**B.** Hence it is smaller than the SDK.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 What matters when choosing the SDK and runtime images?

- A) The same `latest` tag
- B) Nothing
- C) A matching major version with the target framework
- D) Only size

<details><summary>Answer</summary>

**C.** `net10.0` requires runtime 10.x.
→ [Expert theory](expert.en.md)

</details>
