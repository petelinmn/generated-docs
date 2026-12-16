---
title: "Сетевая игра: экспертная теория"
lang: ru
track: unity
kind: module
doc: expert
slug: 16-multiplayer
part: 3
tags: [unity, multiplayer, netcode, server-authority, prediction]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Сетевая игра: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Тики и снимки

Симуляция идёт тиками; сервер шлёт снимки состояния или изменения (дельты). Бюджет трафика заставляет отправлять важное чаще.

## Компенсация задержки

Для попаданий сервер «отматывает» положения целей к моменту выстрела клиента.

## Транспорт

Обычно UDP с собственной надёжностью для части сообщений: для позиций важнее свежесть, чем доставка старого (см. [сети](../../../networks/overview.ru.md)).

## Проверка

Всегда тестируйте с искусственной задержкой и потерями.

## Справочник

| Средство | Для чего |
|---|---|
| `NetworkVariable<T>` | состояние |
| RPC | события и запросы |
| `NetworkObject` | сетевой объект |
| `NetworkTransform` | положение с интерполяцией |
| симулятор сети | задержка и потери |

## Подвохи

### Подвох 1. Клиент присылает свою позицию или урон

Читеры пишут что угодно.

### Подвох 2. Состояние через RPC

Опоздавший игрок его не получит.

### Подвох 3. Тест только на localhost

Задержка и потери вскрываются у игроков.

## Чек-лист code review

- [ ] Сервер проверяет всё от клиента
- [ ] Состояние — переменные, события — RPC
- [ ] Есть предсказание и интерполяция
- [ ] Проверено с задержкой и потерями
- [ ] Трафик измерен
- [ ] Обработано отключение

## Вопросы с собеседований

**1. Что такое авторитет сервера?**

<details><summary>Ответ</summary>

Сервер принимает решения.

</details>

**2. Host против dedicated?**

<details><summary>Ответ</summary>

Игрок-сервер против отдельного процесса.

</details>

**3. `NetworkVariable` против RPC?**

<details><summary>Ответ</summary>

Состояние против события.

</details>

**4. Подвох: получит ли опоздавший старые RPC?**

<details><summary>Ответ</summary>

Как правило нет.

</details>

**5. Что такое предсказание?**

<details><summary>Ответ</summary>

Клиент применяет ввод сразу.

</details>

**6. Что такое согласование?**

<details><summary>Ответ</summary>

Откат к серверному состоянию и повтор ввода.

</details>

**7. Зачем интерполяция?**

<details><summary>Ответ</summary>

Плавность чужих объектов.

</details>

**8. Что такое компенсация задержки?**

<details><summary>Ответ</summary>

Проверка попадания в прошлом.

</details>

**9. Почему UDP?**

<details><summary>Ответ</summary>

Свежесть важнее повторов.

</details>

**10. Как бороться с читами?**

<details><summary>Ответ</summary>

Не доверять клиенту.

</details>

## Шпаргалка

```text
server authority; validate everything
state: NetworkVariable; events: RPC
predict -> reconcile -> replay; interpolate others
test with latency and loss
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [Netcode for GameObjects](https://docs.unity3d.com/Packages/com.unity.netcode.gameobjects@latest)
- [Netcode for Entities](https://docs.unity3d.com/Packages/com.unity.netcode@latest)
- [Unity 6.7 upgrade guide](https://docs.unity.com/en-us/engine/6000.7/manual/upgrade-guides/upgrade-guide-unity67)
