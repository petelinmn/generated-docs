---
title: "Шейдеры: продвинутая теория"
lang: ru
track: unity
kind: module
doc: advanced
slug: 15-shaders
part: 3
tags: [unity, shaders, shader-graph, hlsl, lighting]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Шейдеры: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## HLSL

```hlsl
struct Varyings { float4 positionHCS : SV_POSITION; float2 uv : TEXCOORD0; };

half4 frag(Varyings input) : SV_Target
{
    half4 color = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv);
    return color * _BaseColor;
}
```

В Unity HLSL оборачивают в **ShaderLab** (`Shader`, `SubShader`, `Pass`) и подключают библиотеки конвейера.

> ⚠️ Проверить: фрагмент не компилировался; имена библиотек и макросов зависят от конвейера и версии.

## Освещение

Диффузный свет ∝ косинусу угла между нормалью и направлением света — это и делает модель.

## Стоимость

Фрагментный шейдер выполняется миллионы раз: лишняя выборка текстуры заметна, особенно на мобильных.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Unity: Shader Graph](https://docs.unity3d.com/Packages/com.unity.shadergraph@latest)
- [Unity: Writing shaders](https://docs.unity.com/en-us/engine/current/manual)
