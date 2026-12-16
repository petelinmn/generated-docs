---
title: "Скрипты и жизненный цикл: экспертная теория"
lang: ru
track: unity
kind: module
doc: expert
slug: 03-scripting-and-lifecycle
part: 1
tags: [unity, monobehaviour, lifecycle, update, serialization]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Скрипты и жизненный цикл: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Порядок между объектами

Порядок вызова одного и того же метода у разных объектов не гарантирован. Поэтому себя настраивают в `Awake`, а к другим обращаются в `Start`; при необходимости задают Script Execution Order.

## Статические поля и Fast Enter Play Mode

Без перезагрузки домена статические поля и подписки на статические события сохраняются между запусками Play. Сбрасывайте их явно или атрибутом `[AutoStaticsCleanup]`; `[NoAutoStaticsCleanup]` помечает намеренно сохраняемые.

```csharp
public static event Action Scored;

[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
static void ResetStatics() => Scored = null;
```

## Что можно сериализовать

Примитивы, строки, перечисления, `Vector3` и подобные, ссылки на объекты Unity, `[Serializable]`-классы, массивы и `List<T>`. Свойства не сериализуются (кроме полей автосвойства с `[field: SerializeField]`).

## Справочник

| API | Значение |
|---|---|
| `Time.deltaTime` | длительность кадра |
| `Time.fixedDeltaTime` | шаг физики |
| `Time.timeScale` | масштаб времени, 0 — пауза |
| `Time.unscaledDeltaTime` | без учёта масштаба |
| `Time.maximumDeltaTime` | верхняя граница кадра |

## Подвохи

### Подвох 1. Конструктор вместо `Awake`

Объектами управляет движок: конструкторы для инициализации не используют.

### Подвох 2. Поменяли значение по умолчанию в коде

В сцене остаётся старое сериализованное.

### Подвох 3. Пустые `Update`

Тысячи пустых вызовов всё равно стоят времени.

## Чек-лист code review

- [ ] Движение умножено на `deltaTime`
- [ ] Физика в `FixedUpdate`
- [ ] Ввод читается в `Update`
- [ ] Подписки в `OnEnable` и отписки в `OnDisable`
- [ ] Статические поля сбрасываются
- [ ] Нет пустых `Update`

## Вопросы с собеседований

**1. `Awake` против `Start`?**

<details><summary>Ответ</summary>

Сразу при создании против перед первым кадром компонента.

</details>

**2. `Update` против `FixedUpdate`?**

<details><summary>Ответ</summary>

Раз в кадр против фиксированного шага.

</details>

**3. Подвох: может ли `FixedUpdate` пропустить кадр?**

<details><summary>Ответ</summary>

Да, и выполняться несколько раз.

</details>

**4. Зачем `deltaTime`?**

<details><summary>Ответ</summary>

Независимость от частоты кадров.

</details>

**5. Что сериализуется?**

<details><summary>Ответ</summary>

Публичные и `[SerializeField]` поля поддерживаемых типов.

</details>

**6. Где подписываться на события?**

<details><summary>Ответ</summary>

`OnEnable` и `OnDisable`.

</details>

**7. Гарантирован ли порядок `Start` между объектами?**

<details><summary>Ответ</summary>

Нет.

</details>

**8. Что ломает Fast Enter Play Mode?**

<details><summary>Ответ</summary>

Расчёт на сброс статики.

</details>

**9. Что делает `timeScale = 0`?**

<details><summary>Ответ</summary>

Останавливает игровое время и `FixedUpdate`.

</details>

**10. Зачем `LateUpdate`?**

<details><summary>Ответ</summary>

Действия после всех перемещений.

</details>

## Шпаргалка

```text
Awake -> OnEnable -> Start -> (FixedUpdate* -> Update -> LateUpdate)* -> OnDisable -> OnDestroy
speed * Time.deltaTime
physics in FixedUpdate, input in Update
reset statics yourself
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [Unity: Event function execution order](https://docs.unity.com/en-us/engine/6000.3/manual/scripting/managing-update-order/execution-order)
- [Unity: Fixed updates](https://docs.unity.com/en-us/engine/6000.3/manual/scripting/managing-time-and-frame-rate/fixed-updates)
- [Unity: Time.maximumDeltaTime](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/time/maximumdeltatime)
