---
title: "Упражнения: тестирование"
lang: ru
track: unity
kind: module
doc: exercises
slug: 12-testing
part: 2
tags: [unity, testing, test-framework, editmode, playmode, nunit]
status: draft
updated: 2026-12-16
---

# Упражнения: тестирование

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. TestCase

Проверьте урон для нескольких значений.

<details><summary>Подсказка</summary>

`[TestCase]`.

</details>

<details><summary>Решение</summary>

```csharp
[TestCase(100, 30, 70)]
[TestCase(20, 30, 0)]
public void Damage(int hp, int hit, int expected) =>
    Assert.AreEqual(expected, Math.Max(hp - hit, 0));
```

</details>

## 2. Интерфейс времени

Уберите `Time.time` из правила.

<details><summary>Подсказка</summary>

Интерфейс.

</details>

<details><summary>Решение</summary>

```csharp
public interface IClock { float Now { get; } }
```

</details>

## 3. CI

Напишите команду PlayMode-тестов.

<details><summary>Подсказка</summary>

`-testPlatform`.

</details>

<details><summary>Решение</summary>

```bash
Unity -batchmode -projectPath . -runTests -testPlatform PlayMode -testResults play.xml
```

</details>
