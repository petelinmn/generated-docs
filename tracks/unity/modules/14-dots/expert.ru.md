---
title: "DOTS: экспертная теория"
lang: ru
track: unity
kind: module
doc: expert
slug: 14-dots
part: 3
tags: [unity, dots, ecs, job-system, burst]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# DOTS: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Архетипы и чанки

Сущности с одинаковым набором компонентов образуют **архетип** и лежат блоками (чанками). Добавление или удаление компонента переносит сущность в другой архетип — это «структурное изменение», его откладывают через командный буфер.

## Ограничения Burst

Только неуправляемые типы: без классов, строк и виртуальных вызовов в job.

## Гибрид

Объекты сцены превращают в сущности запеканием (baking); UI и многое другое остаётся на GameObject.

## Справочник

| Тип | Назначение |
|---|---|
| `IJob`, `IJobParallelFor` | задачи |
| `NativeArray<T>` | неуправляемый массив |
| `JobHandle` | зависимости задач |
| `IComponentData` | данные сущности |
| `ISystem` | система |
| `EntityCommandBuffer` | отложенные изменения |

## Подвохи

### Подвох 1. `Complete()` сразу после `Schedule`

Главный поток ждёт, параллельности почти нет.

### Подвох 2. Нет `Dispose`

Утечка нативной памяти.

### Подвох 3. ECS ради ECS

Для сотни объектов сложность не окупается.

## Чек-лист code review

- [ ] Есть замер, где узкое место
- [ ] Job’ы без управляемых объектов
- [ ] `NativeArray` освобождается
- [ ] Зависимости заданы через `JobHandle`
- [ ] Структурные изменения отложены
- [ ] Burst включён

## Вопросы с собеседований

**1. Что такое DOTS?**

<details><summary>Ответ</summary>

ECS, Job System, Burst.

</details>

**2. Почему массивы быстрее объектов?**

<details><summary>Ответ</summary>

Локальность памяти.

</details>

**3. Что такое архетип?**

<details><summary>Ответ</summary>

Набор компонентов сущности.

</details>

**4. Подвох: нужен ли ECS для job?**

<details><summary>Ответ</summary>

Нет.

</details>

**5. Ограничения Burst?**

<details><summary>Ответ</summary>

Нет управляемых объектов.

</details>

**6. Зачем `ReadOnly`?**

<details><summary>Ответ</summary>

Разрешить параллельное чтение.

</details>

**7. Что такое структурное изменение?**

<details><summary>Ответ</summary>

Смена набора компонентов.

</details>

**8. Кто освобождает `NativeArray`?**

<details><summary>Ответ</summary>

Вы.

</details>

**9. Когда DOTS оправдан?**

<details><summary>Ответ</summary>

Тысячи однотипных объектов.

</details>

**10. Чем `IJobParallelFor` отличается?**

<details><summary>Ответ</summary>

Делит индексы между потоками.

</details>

## Шпаргалка

```text
contiguous data -> cache friendly
Job System + Burst, ECS optional
NativeArray: Dispose
schedule early, Complete late
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [Unity: Entities](https://docs.unity3d.com/Packages/com.unity.entities@latest)
- [Unity: Job system](https://docs.unity.com/en-us/engine/current/manual)
- [Unity: Burst](https://docs.unity3d.com/Packages/com.unity.burst@latest)
