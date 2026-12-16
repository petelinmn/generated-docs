---
title: "Рендеринг: экспертная теория"
lang: ru
track: unity
kind: module
doc: expert
slug: 10-rendering
part: 2
tags: [unity, rendering, urp, hdrp, material, lighting, camera]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Рендеринг: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Кадр по шагам

Отсечение невидимого (frustum и occlusion culling) → непрозрачные → небо → прозрачные → постобработка → UI. Прозрачные рисуют от дальних к ближним, и они дороже из-за перерисовки пикселей.

## Расширение конвейера

В URP добавляют собственные проходы через Renderer Features.

## Кто тормозит

Процессор (много вызовов, скрипты) или видеокарта (пиксели, шейдеры): снизьте разрешение — если кадр ускорился, дело в пикселях.

## Справочник

| Понятие | Смысл |
|---|---|
| draw call | команда отрисовки |
| overdraw | пиксель рисуется несколько раз |
| mipmap | уменьшенные копии текстуры |
| LOD | упрощённые модели вдали |
| occlusion culling | не рисовать закрытое |

## Подвохи

### Подвох 1. `renderer.material` в `Update`

Копии материалов и потерянный batching.

### Подвох 2. Розовые материалы

Шейдер не подходит конвейеру.

### Подвох 3. Много прозрачности

Перерисовка убивает мобильные GPU.

## Чек-лист code review

- [ ] Конвейер выбран осознанно
- [ ] Нет случайных копий материалов
- [ ] Текстуры с mipmap и сжатием
- [ ] Свет запечён где можно
- [ ] LOD для дальних объектов
- [ ] Проверено на целевом устройстве

## Вопросы с собеседований

**1. URP против HDRP?**

<details><summary>Ответ</summary>

Охват платформ против качества.

</details>

**2. Что такое draw call?**

<details><summary>Ответ</summary>

Команда GPU нарисовать меш.

</details>

**3. Подвох: что делает `renderer.material`?**

<details><summary>Ответ</summary>

Создаёт копию материала.

</details>

**4. Что такое overdraw?**

<details><summary>Ответ</summary>

Повторное рисование пикселя.

</details>

**5. Зачем mipmap?**

<details><summary>Ответ</summary>

Меньше артефактов и памяти при выборке вдали.

</details>

**6. Чем дороги прозрачные?**

<details><summary>Ответ</summary>

Сортировка и перерисовка.

</details>

**7. Что такое occlusion culling?**

<details><summary>Ответ</summary>

Отсечение закрытых объектов.

</details>

**8. Запечённый против динамического света?**

<details><summary>Ответ</summary>

Дешёвый во время игры против гибкого.

</details>

**9. Как понять, CPU или GPU?**

<details><summary>Ответ</summary>

Profiler; снизить разрешение.

</details>

**10. Что такое instancing?**

<details><summary>Ответ</summary>

Много копий одним вызовом.

</details>

## Шпаргалка

```text
URP (broad) / HDRP (high end), not interchangeable
renderer.material clones; use MaterialPropertyBlock
cut draw calls and overdraw
bake lights where you can
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [Unity: Render pipelines](https://docs.unity.com/en-us/engine/current/manual)
- [Unity: What's new in 6.7](https://docs.unity.com/en-us/engine/6000.7/manual/whats-new/unity67)
