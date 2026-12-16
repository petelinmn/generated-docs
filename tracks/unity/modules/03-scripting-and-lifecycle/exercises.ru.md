---
title: "Упражнения: скрипты и жизненный цикл"
lang: ru
track: unity
kind: module
doc: exercises
slug: 03-scripting-and-lifecycle
part: 1
tags: [unity, monobehaviour, lifecycle, update, serialization]
status: draft
updated: 2026-12-16
---

# Упражнения: скрипты и жизненный цикл

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Пауза

Как поставить игру на паузу и анимировать меню?

<details><summary>Подсказка</summary>

`timeScale`.

</details>

<details><summary>Решение</summary>

`Time.timeScale = 0;` а меню двигать с `Time.unscaledDeltaTime`.

</details>

## 2. Подписка

Подпишитесь на событие без утечки.

<details><summary>Подсказка</summary>

Пара методов.

</details>

<details><summary>Решение</summary>

```csharp
void OnEnable() => health.Died += OnDied;
void OnDisable() => health.Died -= OnDied;
```

</details>

## 3. Счётчик

Сколько `FixedUpdate` в секунду при шаге 0,02?

<details><summary>Подсказка</summary>

Деление.

</details>

<details><summary>Решение</summary>

50, независимо от fps (пока кадры не упираются в ограничение).

</details>
