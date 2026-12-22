---
title: "Квиз: справочник механизмов синхронизации .NET"
lang: ru
track: csharp
kind: module
doc: quiz
slug: 18b-synchronization-catalog
part: 3
tags: [synchronization, lock, interlocked, semaphore, mutex, monitor, lazy-initialization]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# Квиз: справочник механизмов синхронизации .NET

🌐 **Русский** · [English](quiz.en.md)

> Отметка: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Нужно увеличивать общий счётчик запросов из многих потоков. Что выбрать?

- A. `volatile int` и `++`
- B. `Interlocked.Increment`
- C. `Mutex`
- D. `lock (this)`

<details><summary>Ответ</summary>

**B.** Одна атомарная инструкция, около 7 нс. `volatile` не делает `++` атомарным — обновления теряются. `Mutex` — объект ядра, в сто раз дороже. `lock (this)` работает, но медленнее и блокирует публичный объект, который может заблокировать чужой код. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 В методе есть `await`, и его нужно выполнять по одному. Что выбрать?

<details><summary>Ответ</summary>

`SemaphoreSlim(1, 1)`: `await semaphore.WaitAsync()` до `try`, `Release()` в `finally`. `lock` с `await` не компилируется (CS1996), а `Mutex`, `Monitor`, `Lock` привязаны к потоку и не переживают переход продолжения в другой поток. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Какие механизмы видны другим процессам? (несколько ответов)

- A. `Mutex` с именем
- B. `SemaphoreSlim`
- C. `Semaphore` с именем
- D. `Lock`
- E. `EventWaitHandle` с именем

<details><summary>Ответ</summary>

**A, C, E.** Именованные объекты ядра. `SemaphoreSlim` и `Lock` живут внутри процесса. На Linux и macOS имя, по документации, поддерживает только `Mutex`. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что выведет код?

```csharp
var signal = new AutoResetEvent(false);
signal.Set();
signal.Set();
Console.WriteLine($"{signal.WaitOne(0)} {signal.WaitOne(0)}");
```

<details><summary>Ответ</summary>

`True False`. Событие — флаг, а не счётчик: два `Set` подряд без ожидающих оставляют один сигнал, а первый `WaitOne` сбрасывает его. Для подсчёта сигналов — `SemaphoreSlim`. → [Базовая теория](basics.ru.md)

</details>

## 5. 🟢 Чем `ThreadLocal<T>` отличается от `AsyncLocal<T>`?

<details><summary>Ответ</summary>

`ThreadLocal` хранит значение на физический поток, `AsyncLocal` — на логический поток выполнения: значение переходит через `await` даже в другой поток. В асинхронном коде контекст запроса хранят в `AsyncLocal`. → [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Найди ошибку

```csharp
lock (_gate)
{
    if (!_ready) Monitor.Wait(_gate);
    Consume(_item);
}
```

<details><summary>Ответ</summary>

`if` вместо `while`. После пробуждения условие нужно проверить заново: `PulseAll` будит всех, и пока поток снова захватывал блокировку, другой мог уже забрать `_item`. Правильно: `while (!_ready) Monitor.Wait(_gate);`. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Поток держит обычную блокировку чтения `ReaderWriterLockSlim` и вызывает `EnterWriteLock`. Что будет?

- A. Блокировка повысится до записи
- B. Поток будет ждать, пока уйдут другие читатели
- C. `LockRecursionException`
- D. Взаимоблокировка

<details><summary>Ответ</summary>

**C.** Режим по умолчанию запрещает такой переход: два читателя, одновременно ждущие записи, заблокировали бы друг друга. Для «проверить и, может быть, записать» нужен `EnterUpgradeableReadLock`. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Фабрика `Lazy<T>` бросила исключение из-за временного сбоя сети. Что вернёт следующий `Value` в режиме по умолчанию?

<details><summary>Ответ</summary>

Бросит то же исключение: `ExecutionAndPublication` кеширует результат вместе с ошибкой, фабрика больше не вызывается. Чтобы повторять попытку, нужен `LazyThreadSafetyMode.PublicationOnly` или своя логика. → [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Почему `TaskCompletionSource` рекомендуют создавать с `RunContinuationsAsynchronously`?

<details><summary>Ответ</summary>

Без флага продолжения ожидающего кода выполняются синхронно в потоке, который вызвал `SetResult`. Если этот поток держит блокировку, а продолжение пытается её взять, — взаимоблокировка; кроме того, поток надолго застревает в чужом коде. → [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Поток завершился, не вызвав `ReleaseMutex`. Что получит следующий поток, вызвавший `WaitOne`?

<details><summary>Ответ</summary>

Мьютекс вместе с `AbandonedMutexException`. Поток уже владеет мьютексом (и должен его освободить), а исключение предупреждает: защищённые данные могли остаться в несогласованном состоянии. → [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 Что произойдёт?

```csharp
static readonly SpinLock s_lock = new(enableThreadOwnerTracking: true);

var taken = false;
s_lock.Enter(ref taken);
s_lock.Exit();
```

<details><summary>Ответ</summary>

`SynchronizationLockException: The calling thread does not hold the lock.` `SpinLock` — изменяемая структура, а у `readonly`-поля каждый вызов работает с защитной копией: захвачена одна копия, освобождается другая. → [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Почему `ManualResetEvent` примерно в 20 раз дороже `ManualResetEventSlim` без конкуренции?

<details><summary>Ответ</summary>

`ManualResetEvent` — объект ядра: каждая операция — системный вызов (около 580 нс на `Set` + `WaitOne` в замере). `ManualResetEventSlim` хранит состояние в одном `int`, меняет его атомарными операциями в пространстве пользователя (около 27 нс на `Set` + `Reset`), сначала крутится 35 итераций и только потом блокируется; объект ядра создаёт, лишь если запросили `WaitHandle`. → [Экспертная теория](expert.ru.md)

</details>

## 13. 🔴 Что выведет код и почему?

```csharp
Lock gate = new();
object o = gate;
lock (o) { Console.WriteLine(gate.IsHeldByCurrentThread); }
```

<details><summary>Ответ</summary>

`False` и предупреждение компилятора CS9216. `lock` по переменной типа `object` использует `Monitor` на этом объекте, а не `Lock.Enter`: с точки зрения `Lock` блокировка не захвачена. Два способа блокировки одного объекта друг друга не исключают. → [Экспертная теория](expert.ru.md)

</details>
