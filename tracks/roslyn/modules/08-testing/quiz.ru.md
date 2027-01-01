---
title: "Квиз: 08 · Тестирование"
lang: ru
track: roslyn
kind: module
doc: quiz
slug: 08-testing
part: 2
tags: [roslyn, testing, analyzers, source-generators, snapshot-testing, xunit]
versions: ".NET 11, Microsoft.CodeAnalysis.Testing 1.1.4, xUnit v3 4.0"
status: draft
updated: 2027-01-01
---

# Квиз: 08 · Тестирование

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что означает `[|DateTime.Now|]` в примере?

- A) курсор
- B) здесь ожидается диагностика
- C) этот код пропустить
- D) массив

<details>
<summary>Ответ</summary>

**B.** Перед компиляцией скобки убираются. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 В примере без разметки правило нашло нарушение. Результат?

- A) тест прошёл
- B) тест упал: диагностика лишняя
- C) предупреждение
- D) тест пропущен

<details>
<summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Какой пример для `SHOP002` важнее всего добавить к обычному?

- A) ещё один `DateTime.Now`
- B) чужое свойство `Now`
- C) пустой файл
- D) большой класс

<details>
<summary>Ответ</summary>

**B.** Он отличает проверку символа от поиска по тексту. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что проверяет тест исправления?

<details>
<summary>Ответ</summary>

Диагностику в исходном тексте, текст после правки, правку всех мест сразу и то, что после неё правило молчит. → [Базовая теория](basics.ru.md)

</details>

## 5. 🟢 Зачем указывать версию `Microsoft.CodeAnalysis.CSharp.Workspaces`?

- A) ради скорости
- B) иначе придёт старый компилятор без нового синтаксиса
- C) без неё нет xUnit
- D) так требует NuGet

<details>
<summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Как проверить имя внутри сообщения?

- A) `[|…|]`
- B) `{|#0:…|}` и `WithLocation(0).WithArguments("order")`
- C) регулярным выражением
- D) никак

<details>
<summary>Ответ</summary>

**B.** → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Снимок зелёный, а проект с генератором не собирается. Чего не хватает?

<details>
<summary>Ответ</summary>

Теста, который компилирует результат: снимок проверяет только неизменность текста. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Какой файл снимка не хранят в репозитории?

- A) `*.verified.*`
- B) `*.received.*`
- C) оба
- D) хранят оба

<details>
<summary>Ответ</summary>

**B.** Это полученный, ещё не принятый текст. → [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Где в тесте задать `.editorconfig`?

- A) на диске рядом с тестом
- B) `TestState.AnalyzerConfigFiles`
- C) `ExpectedDiagnostics`
- D) `FixedCode`

<details>
<summary>Ответ</summary>

**B.** → [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🔴 После посторонней правки шаг модели `Modified`. О чём это говорит?

<details>
<summary>Ответ</summary>

Модель не равна прежней: в ней узел, символ или массив. Кэш не работает. → [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Какие причины шага допустимы после посторонней правки?

- A) `New`, `Modified`
- B) `Cached`, `Unchanged`
- C) только `New`
- D) `Removed`

<details>
<summary>Ответ</summary>

**B.** → [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Тесты проходят у всех, кроме закрытого CI без интернета. Почему?

<details>
<summary>Ответ</summary>

`ReferenceAssemblies` загружаются как пакеты NuGet; их нужно положить в кэш. → [Экспертная теория](expert.ru.md)

</details>
