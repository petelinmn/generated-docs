---
title: "Ввод: экспертная теория"
lang: ru
track: unity
kind: module
doc: expert
slug: 05-input
part: 1
tags: [unity, input-system, input-actions, devices]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Ввод: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Устройства и раскладки

Система описывает устройства **раскладками** с элементами управления; действие сопоставляется по пути вроде `<Gamepad>/buttonSouth`.

## Локальный мультиплеер

`PlayerInput` и `PlayerInputManager` связывают устройства с игроками.

## Старый ввод

`Input.GetKey` из старого Input Manager в новых проектах по возможности не используют.

## Тестирование

Ввод удобно тестировать, выделив интерфейс: игровая логика получает намерение («идти», «прыгнуть»), а не читает устройства.

## Справочник

| Метод | Смысл |
|---|---|
| `ReadValue<T>()` | текущее значение |
| `IsPressed()` | удерживается |
| `WasPressedThisFrame()` | нажато в этом кадре |
| `WasReleasedThisFrame()` | отпущено в этом кадре |
| `Enable()`, `Disable()` | включить карту или действие |

## Подвохи

### Подвох 1. Разовое нажатие в `FixedUpdate`

Пропуски и двойные срабатывания.

### Подвох 2. Подписка без отписки

Обработчик вызывается у удалённого объекта.

### Подвох 3. Отключённая карта

Действие молчит: проверьте `Enable`.

## Чек-лист code review

- [ ] Читаются действия, а не клавиши
- [ ] Нажатия читаются в `Update`
- [ ] Подписки снимаются
- [ ] Есть привязки геймпада
- [ ] Переназначение сохраняется
- [ ] Карты переключаются при открытии меню

## Вопросы с собеседований

**1. Что такое действие?**

<details><summary>Ответ</summary>

Намерение, отделённое от устройства.

</details>

**2. Что такое карта действий?**

<details><summary>Ответ</summary>

Группа, включаемая вместе.

</details>

**3. Подвох: почему прыжок иногда не срабатывает?**

<details><summary>Ответ</summary>

Нажатие читают в `FixedUpdate`.

</details>

**4. Как поддержать геймпад?**

<details><summary>Ответ</summary>

Добавить привязки к действиям.

</details>

**5. `IsPressed` против `WasPressedThisFrame`?**

<details><summary>Ответ</summary>

Удержание против момента.

</details>

**6. Что такое составная привязка?**

<details><summary>Ответ</summary>

Значение из нескольких клавиш.

</details>

**7. Фазы действия?**

<details><summary>Ответ</summary>

`started`, `performed`, `canceled`.

</details>

**8. Что такое взаимодействие?**

<details><summary>Ответ</summary>

Правило вроде удержания.

</details>

**9. Как тестировать ввод?**

<details><summary>Ответ</summary>

Отделить намерение от устройства.

</details>

**10. Как переназначать клавиши?**

<details><summary>Ответ</summary>

Переопределения привязок, сохранённые на диск.

</details>

## Шпаргалка

```text
actions, not keys
read in Update; buffer for FixedUpdate
WasPressedThisFrame vs IsPressed
subscribe OnEnable, unsubscribe OnDisable
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [Unity: Input System](https://docs.unity3d.com/Packages/com.unity.inputsystem@latest)
- [Unity: What's new in 6.7](https://docs.unity.com/en-us/engine/6000.7/manual/whats-new/unity67)
