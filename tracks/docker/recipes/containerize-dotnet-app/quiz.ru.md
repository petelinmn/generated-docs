---
title: "Квиз: Контейнеризация приложения ASP.NET Core"
lang: ru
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

# Квиз: Контейнеризация приложения ASP.NET Core

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Какой образ используют на этапе сборки?

- A) `alpine` без .NET
- B) `dotnet/sdk`
- C) `dotnet/aspnet`
- D) `scratch`

<details><summary>Ответ</summary>

**B.** SDK содержит компилятор.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какой образ используют для запуска?

- A) `docker:dind`
- B) `busybox`
- C) `dotnet/aspnet`
- D) `dotnet/sdk`

<details><summary>Ответ</summary>

**C.** Он легче SDK.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что копирует `COPY --from=build /app .`?

- A) Исходный код
- B) Образ SDK
- C) Кэш NuGet
- D) Результат публикации из этапа сборки

<details><summary>Ответ</summary>

**D.** Только результат попадает в итоговый образ.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Как запускается приложение в контейнере?

- A) `dotnet Web.dll`
- B) `Web.csproj`
- C) `dotnet build`
- D) `docker run`

<details><summary>Ответ</summary>

**A.** Имя DLL совпадает с проектом.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Зачем сначала копировать только `.csproj` и делать `restore`?

- A) Чтобы уменьшить код
- B) Чтобы слой пакетов кэшировался
- C) Чтобы ускорить сеть
- D) Это требование NuGet

<details><summary>Ответ</summary>

**B.** Исходники меняются чаще зависимостей.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Как запустить контейнер не от root в официальных образах?

- A) `--privileged`
- B) Нельзя
- C) `USER $APP_UID`
- D) `USER root`

<details><summary>Ответ</summary>

**C.** Образ определяет пользователя `app`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Какой порт слушает приложение в образах .NET 8+ по умолчанию?

- A) 80
- B) 5000
- C) 443
- D) 8080

<details><summary>Ответ</summary>

**D.** Меняется через `ASPNETCORE_HTTP_PORTS`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что произойдёт, если сделать `COPY . .` до `dotnet restore`?

- A) Любая правка кода сбросит кэш пакетов
- B) Ничего
- C) Сборка не запустится
- D) Образ уменьшится

<details><summary>Ответ</summary>

**A.** Слой зависит от всех файлов.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Что содержит образ `aspnet`?

- A) Исходники
- B) Общие среды выполнения без компилятора
- C) Весь SDK
- D) Только ядро Linux

<details><summary>Ответ</summary>

**B.** Поэтому он меньше SDK.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Что важно при выборе образов SDK и runtime?

- A) Одинаковый тег `latest`
- B) Ничего
- C) Совпадение мажорной версии с целевым фреймворком
- D) Только размер

<details><summary>Ответ</summary>

**C.** `net10.0` требует runtime 10.x.
→ [Экспертная теория](expert.ru.md)

</details>
