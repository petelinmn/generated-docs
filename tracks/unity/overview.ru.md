---
title: "Unity"
lang: ru
track: unity
kind: track
doc: overview
slug: unity
tags: [unity, game-development, csharp]
versions: "Unity 6.7 LTS"
default_level: 4
status: draft
updated: 2026-12-14
---

# Unity

🌐 **Русский** · [English](overview.en.md)

## Коротко

Unity — движок и редактор для разработки игр и интерактивных 2D и 3D приложений. Игра складывается из сцен, объекты на сцене (GameObject) получают поведение через компоненты, а свою логику пишут скриптами на C#. Проект собирается под настольные системы, мобильные устройства, консоли и веб. Unity 6.7 LTS — последняя версия линейки Unity 6; следующая, Unity 7, переходит на CoreCLR.

## Окружение

| Что | Инструмент |
|---|---|
| Редактор | Unity Hub и Unity 6.7 LTS |
| Редактор кода | Visual Studio, Rider или VS Code |
| Тесты | Unity Test Framework (на основе NUnit) |
| Код модуля | уровни 1–4 без `code/`; примеры внутри документов |

## Дорожная карта

Прогресс изучения — в [PROGRESS.md](../../PROGRESS.md). Уровень детализации модулей по умолчанию — **4** (теория и самопроверка, без кода), см. [уровни детализации](../../README.ru.md#уровни-детализации).

### Часть 1. Основы

- [01 · Редактор и проект](modules/01-editor-and-project/overview.ru.md) — сцены, окна редактора, структура проекта, Git для Unity
- [02 · GameObject и компоненты](modules/02-gameobjects-and-components/overview.ru.md) — Transform, композиция, префабы
- [03 · Скрипты и жизненный цикл](modules/03-scripting-and-lifecycle/overview.ru.md) — MonoBehaviour, `Awake`, `Start`, `Update`, сериализация
- [04 · Физика](modules/04-physics/overview.ru.md) — Rigidbody, коллайдеры, столкновения и триггеры
- [05 · Ввод](modules/05-input/overview.ru.md) — Input System: действия, устройства
- [06 · Интерфейс](modules/06-ui/overview.ru.md) — uGUI и UI Toolkit

### Часть 2. Продвинутые темы

- [07 · Данные и архитектура](modules/07-data-and-architecture/overview.ru.md) — ScriptableObject, события, зависимости
- [08 · Асинхронность](modules/08-async/overview.ru.md) — корутины, `Awaitable`, потоки
- [09 · Анимация и звук](modules/09-animation-and-audio/overview.ru.md) — Animator, Timeline, микшер
- [10 · Рендеринг](modules/10-rendering/overview.ru.md) — URP и HDRP, материалы, свет, камеры
- [11 · Ассеты и Addressables](modules/11-assets-and-addressables/overview.ru.md) — импорт, загрузка по запросу
- [12 · Тестирование](modules/12-testing/overview.ru.md) — EditMode и PlayMode тесты

### Часть 3. Темы для опытных

- [13 · Производительность](modules/13-performance/overview.ru.md) — Profiler, память, сборщик мусора, пулы объектов
- [14 · DOTS](modules/14-dots/overview.ru.md) — ECS, Job System, Burst
- [15 · Шейдеры](modules/15-shaders/overview.ru.md) — Shader Graph и HLSL
- [16 · Сетевая игра](modules/16-multiplayer/overview.ru.md) — Netcode, авторитет сервера, задержки
- [17 · Сборка и CI](modules/17-build-and-ci/overview.ru.md) — платформы, IL2CPP, пакетный режим
- [18 · Переход на CoreCLR](modules/18-coreclr-migration/overview.ru.md) — что меняется в Unity 7

## Связанные треки

- [C# / .NET](../csharp/overview.ru.md) — язык скриптов Unity
- [Git](../git/overview.ru.md) — контроль версий проекта
- [Словарь](glossary.ru.md) — краткие объяснения понятий трека

## Источники

- [Unity Manual](https://docs.unity.com/en-us/engine/current/manual)
- [Unity 6.7 LTS](https://unity.com/blog/unity-6.7-lts-is-now-available)
