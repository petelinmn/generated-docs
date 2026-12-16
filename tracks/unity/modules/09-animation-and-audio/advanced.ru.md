---
title: "Анимация и звук: продвинутая теория"
lang: ru
track: unity
kind: module
doc: advanced
slug: 09-animation-and-audio
part: 2
tags: [unity, animator, timeline, audio-mixer, state-machine]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Анимация и звук: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Переходы

У перехода есть длительность смешивания и **Exit Time**. С включённым Exit Time персонаж ждёт конца клипа и кажется «ватным».

## Смешивание и слои

**Blend Tree** смешивает ходьбу и бег по параметру. Слои с маской позволяют стрелять верхней частью тела на бегу.

## Громкость в микшере

```csharp
// A slider is linear, an audio mixer works in decibels.
foreach (var slider in new[] { 1.0, 0.5, 0.25, 0.1, 0.0001 })
    Console.WriteLine($"slider {slider,6:0.####} -> {20 * Math.Log10(slider),6:0.0} dB");
```

```text
slider      1 ->    0.0 dB
slider    0.5 ->   -6.0 dB
slider   0.25 ->  -12.0 dB
slider    0.1 ->  -20.0 dB
slider 0.0001 ->  -80.0 dB
```

Ползунок переводят в децибелы перед передачей в микшер:

```csharp
mixer.SetFloat("MusicVolume", Mathf.Log10(Mathf.Max(value, 0.0001f)) * 20f);
```

## Timeline

Дорожки анимации, звука и активации по общему времени: катсцены и вступления.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Unity: Animation](https://docs.unity.com/en-us/engine/current/manual)
- [Unity: Audio Mixer](https://docs.unity.com/en-us/engine/current/manual)
