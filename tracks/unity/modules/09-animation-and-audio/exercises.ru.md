---
title: "Упражнения: анимация и звук"
lang: ru
track: unity
kind: module
doc: exercises
slug: 09-animation-and-audio
part: 2
tags: [unity, animator, timeline, audio-mixer, state-machine]
status: draft
updated: 2026-12-16
---

# Упражнения: анимация и звук

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Прыжок

Запустите анимацию прыжка.

<details><summary>Подсказка</summary>

Триггер.

</details>

<details><summary>Решение</summary>

```csharp
animator.SetTrigger("Jump");
```

</details>

## 2. Громкость

Привяжите ползунок к микшеру.

<details><summary>Подсказка</summary>

Логарифм.

</details>

<details><summary>Решение</summary>

```csharp
slider.onValueChanged.AddListener(v =>
    mixer.SetFloat("Master", Mathf.Log10(Mathf.Max(v, 0.0001f)) * 20f));
```

</details>

## 3. Расчёт

Сколько дБ у ползунка 0,1?

<details><summary>Подсказка</summary>

20·log10.

</details>

<details><summary>Решение</summary>

−20 дБ.

</details>
