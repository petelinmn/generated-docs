---
title: "Квиз: CI для .NET-приложения"
lang: ru
track: cicd
kind: recipe
doc: quiz
slug: ci-for-dotnet-app
part: 2
tags: [cicd, github-actions, dotnet, testing, code-coverage, nuget]
versions: ".NET SDK 11.0.100, xunit.v3 4.0.3, actionlint 1.7.12"
status: draft
updated: 2026-12-07
---

# Квиз: CI для .NET-приложения

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что делает `actions/setup-dotnet`?

- A) Клонирует репозиторий
- B) Устанавливает нужный SDK
- C) Собирает проект
- D) Запускает тесты

<details><summary>Ответ</summary>

**B.** Код берёт `checkout`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какая конфигурация обычно проверяется в CI?

- A) Обе всегда обязательны
- B) Никакая
- C) Release
- D) Debug

<details><summary>Ответ</summary>

**C.** Её и поставляют.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что происходит при проваленном тесте?

- A) Тест повторяется сам
- B) Только предупреждение
- C) Релиз публикуется
- D) Job завершается с ошибкой

<details><summary>Ответ</summary>

**D.** Ненулевой код возврата.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Версию пакета изменили, lock не обновили, `--locked-mode`:

- A) Ошибка NU1004
- B) Lock обновится сам
- C) Старая версия молча
- D) Предупреждение

<details><summary>Ответ</summary>

**A.** Для этого режим и нужен.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Где сделать предупреждения ошибками только в CI?

- A) Нельзя
- B) Условие по `CI` в `Directory.Build.props`
- C) В `.gitignore`
- D) В `README`

<details><summary>Ответ</summary>

**B.** Свойство MSBuild читает окружение.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Нужны отчёты даже при провале тестов. Условие шага:

- A) Без условия
- B) `failure()` только
- C) `!cancelled()`
- D) `success()`

<details><summary>Ответ</summary>

**C.** По умолчанию действует `success()`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что кэширует `cache: true`?

- A) Папку `bin`
- B) Результаты тестов
- C) SDK
- D) Пакеты NuGet

<details><summary>Ответ</summary>

**D.** Ключ строится по lock-файлам.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Фильтр тестов ничего не нашёл. Результат:

- A) Код 8
- B) Успех
- C) Код 2
- D) Тесты выполнятся все

<details><summary>Ответ</summary>

**A.** Microsoft.Testing.Platform считает это ошибкой.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Почему сборка неизменённого кода вдруг упала?

- A) Так не бывает
- B) NuGet Audit нашёл новую уязвимость
- C) Истёк кэш
- D) Сменилась дата

<details><summary>Ответ</summary>

**B.** Предупреждение стало ошибкой.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Какое право нужно для Trusted Publishing?

- A) `packages: delete`
- B) Никакое
- C) `id-token: write`
- D) `contents: write`

<details><summary>Ответ</summary>

**C.** Выдаётся OIDC-токен.
→ [Экспертная теория](expert.ru.md)

</details>
