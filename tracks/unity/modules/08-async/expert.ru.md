---
title: "Асинхронность: экспертная теория"
lang: ru
track: unity
kind: module
doc: expert
slug: 08-async
part: 2
tags: [unity, coroutine, awaitable, async-await, cancellation]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Асинхронность: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Главный поток

Большинство API Unity вызывают только из главного потока. Тяжёлый расчёт выносят:

```csharp
await Awaitable.BackgroundThreadAsync();
var path = FindPath(grid);          // plain C#, no Unity API
await Awaitable.MainThreadAsync();
transform.position = path[0];
```

Обычные `Task` продолжаются в фазе `Update`.

## Корутины против Awaitable

Корутина привязана к объекту и останавливается при его выключении; `async`-метод сам не останавливается — нужен токен. Зато `async` возвращает значения и работает с `try/catch`.

## Job System

Для массовых параллельных вычислений есть [Job System](../14-dots/overview.ru.md).

## Справочник

| Действие | Корутина | async |
|---|---|---|
| кадр | `yield return null` | `await Awaitable.NextFrameAsync()` |
| секунды | `yield return new WaitForSeconds(t)` | `await Awaitable.WaitForSecondsAsync(t)` |
| физика | `yield return new WaitForFixedUpdate()` | `await Awaitable.FixedUpdateAsync()` |
| остановить | `StopCoroutine` | `CancellationToken` |

## Подвохи

### Подвох 1. `async void`

Исключения не поймать, дождаться нельзя.

### Подвох 2. Нет отмены

Метод продолжает работать после удаления объекта.

### Подвох 3. `Task.Delay` для игрового времени

Не учитывает паузу `timeScale`.

## Чек-лист code review

- [ ] Долгие ожидания отменяются
- [ ] Нет `async void` кроме обработчиков
- [ ] Unity API только в главном потоке
- [ ] Один `Awaitable` ждут один раз
- [ ] Исключения обрабатываются
- [ ] Нет блокирующих `.Result` и `Wait()`

## Вопросы с собеседований

**1. Что такое корутина?**

<details><summary>Ответ</summary>

Итератор, продолжаемый движком.

</details>

**2. Это поток?**

<details><summary>Ответ</summary>

Нет.

</details>

**3. Что такое `Awaitable`?**

<details><summary>Ответ</summary>

Тип ожидания Unity с пулом.

</details>

**4. Подвох: можно ли ждать `Awaitable` дважды?**

<details><summary>Ответ</summary>

Нет.

</details>

**5. Как отменить при удалении?**

<details><summary>Ответ</summary>

`destroyCancellationToken`.

</details>

**6. Где вызывать Unity API?**

<details><summary>Ответ</summary>

В главном потоке.

</details>

**7. Чем плох `.Result`?**

<details><summary>Ответ</summary>

Блокирует кадр и может привести к взаимной блокировке.

</details>

**8. Что происходит с корутиной при выключении объекта?**

<details><summary>Ответ</summary>

Останавливается.

</details>

**9. Как вынести расчёт из кадра?**

<details><summary>Ответ</summary>

Фоновый поток или jobs.

</details>

**10. Что с паузой?**

<details><summary>Ответ</summary>

`WaitForSeconds` следует `timeScale`.

</details>

## Шпаргалка

```text
coroutine = iterator resumed by the engine (main thread)
Awaitable: NextFrame/WaitForSeconds/BackgroundThread/MainThread
await once; pass destroyCancellationToken
no .Result, no async void
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [Unity: Awaitable](https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/awaitable)
- [Unity: destroyCancellationToken](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/monobehaviour/destroycancellationtoken)
- [Unity: Event function execution order](https://docs.unity.com/en-us/engine/6000.3/manual/scripting/managing-update-order/execution-order)
