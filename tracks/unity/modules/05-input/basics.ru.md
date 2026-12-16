---
title: "Ввод: базовая теория"
lang: ru
track: unity
kind: module
doc: basics
slug: 05-input
part: 1
tags: [unity, input-system, input-actions, devices]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Ввод: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Скрипты и жизненный цикл](../03-scripting-and-lifecycle/overview.ru.md) · **Время:** ~2 ч

Модуль о действиях, привязках и чтении ввода. 

> ⚠️ Проверить: фрагменты с API Unity сверены с документацией, но в редакторе Unity не запускались. Модели на чистом C# (файлы `*.cs` с выводом) запущены на .NET SDK 11; они показывают принцип, а не код движка.

## Действия

В актуальных версиях пакет входит в редактор (core package). Действия проекта описываются в редакторе и делятся на **карты** (`Player`, `UI`).

```csharp
using UnityEngine.InputSystem;

public class PlayerInputReader : MonoBehaviour
{
    private InputAction _move, _jump;

    void Awake()
    {
        _move = InputSystem.actions.FindAction("Move");
        _jump = InputSystem.actions.FindAction("Jump");
    }

    void Update()
    {
        Vector2 direction = _move.ReadValue<Vector2>();
        if (_jump.WasPressedThisFrame()) { /* jump */ }
    }
}
```

## Привязки

Одно действие имеет несколько привязок: `WASD` и левый стик. **Составная** привязка собирает вектор из четырёх клавиш.

## Что запомнить

- Действия отделены от устройств
- Привязки настраиваются
- Разовые нажатия принадлежат кадру
- Подписки симметричны
- Намерение удобно тестировать

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Unity: Input System](https://docs.unity3d.com/Packages/com.unity.inputsystem@latest)
- [Unity: What's new in 6.7](https://docs.unity.com/en-us/engine/6000.7/manual/whats-new/unity67)
