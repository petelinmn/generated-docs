---
title: "Интерфейс: экспертная теория"
lang: ru
track: unity
kind: module
doc: expert
slug: 06-ui
part: 1
tags: [unity, ui, ugui, ui-toolkit, canvas]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Интерфейс: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Canvas

Изменение одного элемента может заставить пересобирать геометрию всего `Canvas`. Часто меняющиеся элементы выносят в отдельный Canvas. У неинтерактивной графики отключают Raycast Target.

## Масштаб

`Canvas Scaler` в режиме Scale With Screen Size масштабирует под эталонное разрешение. Учитывайте безопасную область (`Screen.safeArea`) на телефонах.

## Привязка данных

UI Toolkit поддерживает runtime-привязку; в любом случае держите состояние игры отдельно от представления.

## Справочник

| Что | uGUI | UI Toolkit |
|---|---|---|
| корень | `Canvas` | `UIDocument` |
| кнопка | `Button.onClick` | `Button.clicked` |
| текст | `TMP_Text` | `Label` |
| поиск | ссылка в инспекторе | `root.Q<T>(name)` |
| список | `ScrollRect` | `ListView` (переиспользует элементы) |

## Подвохи

### Подвох 1. Обновляют текст каждый кадр

Лишние пересборки и мусор.

### Подвох 2. Позиция вместо якорей

Ломается на других экранах.

### Подвох 3. Нет EventSystem

Кнопки не нажимаются в uGUI.

## Чек-лист code review

- [ ] Якоря соответствуют краям
- [ ] Обновление по событию
- [ ] Подписки снимаются
- [ ] Проверены разные разрешения и safe area
- [ ] Raycast Target выключен где не нужен
- [ ] Навигация с геймпада работает

## Вопросы с собеседований

**1. Две системы UI?**

<details><summary>Ответ</summary>

uGUI и UI Toolkit.

</details>

**2. Что такое якоря?**

<details><summary>Ответ</summary>

Точки привязки к родителю.

</details>

**3. Что такое UXML и USS?**

<details><summary>Ответ</summary>

Разметка и стили UI Toolkit.

</details>

**4. Подвох: почему не жмётся кнопка?**

<details><summary>Ответ</summary>

Нет EventSystem или сверху элемент с Raycast Target.

</details>

**5. Чем дорог Canvas?**

<details><summary>Ответ</summary>

Пересборкой при изменениях.

</details>

**6. Как обновлять счёт?**

<details><summary>Ответ</summary>

По событию изменения.

</details>

**7. Что такое safe area?**

<details><summary>Ответ</summary>

Область без вырезов и системных панелей.

</details>

**8. Как сделать длинный список?**

<details><summary>Ответ</summary>

Переиспользовать элементы.

</details>

**9. Как отделить логику от UI?**

<details><summary>Ответ</summary>

UI подписывается на состояние.

</details>

**10. Где используется UI Toolkit в редакторе?**

<details><summary>Ответ</summary>

В окнах и инспекторах.

</details>

## Шпаргалка

```text
uGUI: Canvas + RectTransform; UI Toolkit: UXML + USS + C#
anchor to the edge you care about
update on change, not every frame
split busy elements into another Canvas
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [Unity: UI systems](https://docs.unity.com/en-us/engine/current/manual)
- [Unity: UI Toolkit](https://docs.unity.com/en-us/engine/current/manual)
