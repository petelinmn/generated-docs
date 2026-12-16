---
title: "Сетевая игра: базовая теория"
lang: ru
track: unity
kind: module
doc: basics
slug: 16-multiplayer
part: 3
tags: [unity, multiplayer, netcode, server-authority, prediction]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Сетевая игра: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Скрипты и жизненный цикл](../03-scripting-and-lifecycle/overview.ru.md), [Компьютерные сети](../../../networks/overview.ru.md) · **Время:** ~4 ч

Модуль об авторитете сервера, синхронизации и задержке. 

> ⚠️ Проверить: фрагменты с API Unity сверены с документацией, но в редакторе Unity не запускались. Модели на чистом C# (файлы `*.cs` с выводом) запущены на .NET SDK 11; они показывают принцип, а не код движка.

## Роли

| Топология | Кто главный |
|---|---|
| выделенный сервер | отдельный процесс |
| host | один из игроков сервер и клиент |
| распределённый авторитет | владельцы объектов |

## Netcode for GameObjects

```csharp
using Unity.Netcode;

public class PlayerHealth : NetworkBehaviour
{
    public NetworkVariable<int> Health = new(100);

    [Rpc(SendTo.Server)]
    public void RequestDamageRpc(int amount)
    {
        Health.Value = Mathf.Max(Health.Value - Mathf.Clamp(amount, 0, 50), 0);
    }
}
```

`NetworkVariable` синхронизирует состояние, **RPC** передаёт события. Сервер проверяет значения от клиента.

В Unity 6.7 версии пакетов меняются: Netcode for GameObjects 3.0 требует 6.7 и зависит от Netcode for Entities 7.0.

## Что запомнить

- Сервер авторитетен
- Состояние и события различны
- Предсказывайте и согласуйте
- Клиенту не доверяют
- Тестируйте с плохой сетью

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Netcode for GameObjects](https://docs.unity3d.com/Packages/com.unity.netcode.gameobjects@latest)
- [Netcode for Entities](https://docs.unity3d.com/Packages/com.unity.netcode@latest)
- [Unity 6.7 upgrade guide](https://docs.unity.com/en-us/engine/6000.7/manual/upgrade-guides/upgrade-guide-unity67)
