---
title: "Шейдеры: экспертная теория"
lang: ru
track: unity
kind: module
doc: expert
slug: 15-shaders
part: 3
tags: [unity, shaders, shader-graph, hlsl, lighting]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Шейдеры: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Варианты

Ключевые слова порождают **варианты** шейдера; комбинации растут степенно и увеличивают сборку и время загрузки. Лишние отключают (stripping).

## Ветвления и точность

`half` там, где хватает точности, — на мобильных это выгодно. Ветвления по постоянным значениям дешевле, чем по пиксельным.

## Compute shaders

Вычисления общего назначения на GPU: частицы, симуляции.

## Отладка

Frame Debugger показывает проходы и значения свойств.

## Справочник

| Этап | Вход | Выход |
|---|---|---|
| вершинный | вершина меша | позиция на экране |
| растеризация | треугольник | фрагменты |
| фрагментный | фрагмент | цвет |

| Тип | Точность |
|---|---|
| `float` | 32 бита |
| `half` | 16 бит |

## Подвохи

### Подвох 1. Розовый материал

Шейдер не скомпилировался или не для этого конвейера.

### Подвох 2. `discard` и прозрачность

Отключают ранние проверки глубины на части устройств.

### Подвох 3. Тысячи вариантов

Долгая сборка и подтормаживания при загрузке.

## Чек-лист code review

- [ ] Минимум выборок текстур
- [ ] Точность подобрана
- [ ] Варианты под контролем
- [ ] Совместим с конвейером
- [ ] Проверен на целевом GPU
- [ ] SRP Batcher поддерживается

## Вопросы с собеседований

**1. Вершинный против фрагментного?**

<details><summary>Ответ</summary>

Позиция вершин против цвета пикселей.

</details>

**2. Что такое Shader Graph?**

<details><summary>Ответ</summary>

Визуальный редактор шейдеров.

</details>

**3. Подвох: может ли пиксель знать соседа?**

<details><summary>Ответ</summary>

Напрямую нет: считается независимо.

</details>

**4. Что такое UV?**

<details><summary>Ответ</summary>

Координаты на текстуре.

</details>

**5. Что такое нормаль?**

<details><summary>Ответ</summary>

Направление поверхности.

</details>

**6. Почему варианты опасны?**

<details><summary>Ответ</summary>

Растут комбинаторно.

</details>

**7. Что такое ShaderLab?**

<details><summary>Ответ</summary>

Обёртка Unity над кодом шейдера.

</details>

**8. Зачем compute shader?**

<details><summary>Ответ</summary>

Вычисления вне рисования.

</details>

**9. Почему прозрачность дорогая?**

<details><summary>Ответ</summary>

Перерисовка.

</details>

**10. `half` против `float`?**

<details><summary>Ответ</summary>

Скорость против точности.

</details>

## Шпаргалка

```text
vertex -> rasterize -> fragment
same code per pixel, independent
diffuse = max(0, dot(n, l))
watch variants and overdraw
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [Unity: Shader Graph](https://docs.unity3d.com/Packages/com.unity.shadergraph@latest)
- [Unity: Writing shaders](https://docs.unity.com/en-us/engine/current/manual)
