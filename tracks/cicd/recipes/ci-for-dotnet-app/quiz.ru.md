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
updated: 2026-12-08
---

# Квиз: CI для .NET-приложения

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 В каком порядке идут команды?

- A) test, restore, build
- B) restore, build, test
- C) test, build, restore
- D) build, restore, test

<details><summary>Ответ</summary>

**B.** Каждый шаг опирается на предыдущий.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что делает `actions/setup-dotnet`?

- A) Запускает тесты
- B) Клонирует репозиторий
- C) Устанавливает нужный SDK
- D) Собирает проект

<details><summary>Ответ</summary>

**C.** Код берёт `checkout`.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Какая конфигурация обычно проверяется в CI?

- A) Debug
- B) Обе всегда обязательны
- C) Никакая
- D) Release

<details><summary>Ответ</summary>

**D.** Её и поставляют.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что происходит при проваленном тесте?

- A) Job завершается с ошибкой
- B) Тест повторяется сам
- C) Только предупреждение
- D) Релиз публикуется

<details><summary>Ответ</summary>

**A.** Ненулевой код возврата.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Версию пакета изменили, lock не обновили, `--locked-mode`:

- A) Предупреждение
- B) Ошибка NU1004
- C) Lock обновится сам
- D) Старая версия молча

<details><summary>Ответ</summary>

**B.** Для этого режим и нужен.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Где сделать предупреждения ошибками только в CI?

- A) В `README`
- B) Нельзя
- C) Условие по `CI` в `Directory.Build.props`
- D) В `.gitignore`

<details><summary>Ответ</summary>

**C.** Свойство MSBuild читает окружение.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Нужны отчёты даже при провале тестов. Условие шага:

- A) `success()`
- B) Без условия
- C) `failure()` только
- D) `!cancelled()`

<details><summary>Ответ</summary>

**D.** По умолчанию действует `success()`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что кэширует `cache: true`?

- A) Пакеты NuGet
- B) Папку `bin`
- C) Результаты тестов
- D) SDK

<details><summary>Ответ</summary>

**A.** Ключ строится по lock-файлам.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Фильтр тестов ничего не нашёл. Результат:

- A) Тесты выполнятся все
- B) Код 8
- C) Успех
- D) Код 2

<details><summary>Ответ</summary>

**B.** Microsoft.Testing.Platform считает это ошибкой.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Почему сборка неизменённого кода вдруг упала?

- A) Сменилась дата
- B) Так не бывает
- C) NuGet Audit нашёл новую уязвимость
- D) Истёк кэш

<details><summary>Ответ</summary>

**C.** Предупреждение стало ошибкой.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Какое право нужно для Trusted Publishing?

- A) `contents: write`
- B) `packages: delete`
- C) Никакое
- D) `id-token: write`

<details><summary>Ответ</summary>

**D.** Выдаётся OIDC-токен.
→ [Экспертная теория](expert.ru.md)

</details>
