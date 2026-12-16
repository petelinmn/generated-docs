---
title: "Физика: экспертная теория"
lang: ru
track: unity
kind: module
doc: expert
slug: 04-physics
part: 1
tags: [unity, physics, rigidbody, collider, trigger, raycast]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Физика: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Шаг симуляции

Физика считается на фиксированном шаге: силы применяют в `FixedUpdate`, а отображение между шагами сглаживает **интерполяция** (по умолчанию выключена; включают у главного персонажа и того, за чем следит камера).

## Режимы обнаружения

`Discrete` (по умолчанию) проверяет положение на шаге. Непрерывные режимы учитывают путь и стоят дороже; `ContinuousSpeculative` дешевле и работает для кинематических тел.

## Перемещение

Установка `transform.position` телепортирует и не учитывает препятствия. Для тел используют силы, `linearVelocity` или `MovePosition` у кинематических.

## Детерминизм

Не рассчитывайте на одинаковый результат симуляции на разных платформах: это важно для сетевых игр.

## Справочник

| API | Назначение |
|---|---|
| `AddForce(v, ForceMode.Force)` | сила с учётом массы |
| `ForceMode.Impulse` | мгновенный импульс |
| `linearVelocity`, `angularVelocity` | скорости |
| `MovePosition`, `MoveRotation` | для кинематических |
| `Physics.OverlapSphere` | кто внутри сферы |
| `Physics2D` | отдельный 2D-движок |

## Подвохи

### Подвох 1. Двигают `transform` динамического тела

Физика и позиция спорят, тела проходят сквозь стены.

### Подвох 2. Ждут `OnTriggerEnter` между двумя статичными

Сообщений не будет: нужен `Rigidbody`.

### Подвох 3. `OnTriggerEnter` в 3D при 2D-физике

Для 2D методы с суффиксом `2D`.

## Чек-лист code review

- [ ] Силы в `FixedUpdate`
- [ ] У подвижных есть `Rigidbody`
- [ ] Быстрые объекты с непрерывным режимом или лучом
- [ ] Слои настроены
- [ ] Нет `transform.position` для динамики
- [ ] Сложные меш-коллайдеры заменены примитивами

## Вопросы с собеседований

**1. Коллайдер против Rigidbody?**

<details><summary>Ответ</summary>

Форма против подвижности.

</details>

**2. Триггер против столкновения?**

<details><summary>Ответ</summary>

Событие против физического отклика.

</details>

**3. Подвох: два статичных коллайдера пересеклись — будет сообщение?**

<details><summary>Ответ</summary>

Нет.

</details>

**4. Что такое кинематическое тело?**

<details><summary>Ответ</summary>

Управляется скриптом, силами не двигается.

</details>

**5. Что такое туннелирование?**

<details><summary>Ответ</summary>

Проскакивание препятствия между шагами.

</details>

**6. Как его избежать?**

<details><summary>Ответ</summary>

Непрерывное обнаружение или лучи.

</details>

**7. Зачем интерполяция?**

<details><summary>Ответ</summary>

Плавная картинка между шагами физики.

</details>

**8. Где применять силы?**

<details><summary>Ответ</summary>

В `FixedUpdate`.

</details>

**9. Зачем слои?**

<details><summary>Ответ</summary>

Отсекать пары и фильтровать запросы.

</details>

**10. `Impulse` против `Force`?**

<details><summary>Ответ</summary>

Разовое изменение против силы во времени.

</details>

## Шпаргалка

```text
static = collider only; dynamic = +Rigidbody; kinematic = script-driven
collision messages need a dynamic body
fast objects: Continuous* or raycast
forces in FixedUpdate; linearVelocity
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [Unity: Interaction between collider types](https://docs.unity.com/en-us/engine/6000.3/manual/physics-section/physics-overview/collision-section/collider-interactions/collider-types-interaction)
- [Unity: Rigidbody.collisionDetectionMode](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/rigidbody/collisiondetectionmode)
- [Unity: Rigidbody.interpolation](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/rigidbody/interpolation)
