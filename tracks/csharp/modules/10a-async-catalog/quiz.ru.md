---
title: "Квиз: справочник асинхронности .NET"
lang: ru
track: csharp
kind: module
doc: quiz
slug: 10a-async-catalog
part: 2
tags: [async-await, task, valuetask, task-combinators, configureawait, timers, periodic-timer, async-streams]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# Квиз: справочник асинхронности .NET

🌐 **Русский** · [English](quiz.en.md)

> Отметка: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Нужно загрузить три независимых ресурса как можно быстрее. Что выбрать?

- A. три `await` подряд
- B. запустить три задачи и `await Task.WhenAll(...)`
- C. `Task.WaitAll(...)`
- D. `Parallel.For` с `.Result` внутри

<details><summary>Ответ</summary>

**B.** Три операции идут одновременно, общее время — время самой долгой. A выполняет их по очереди, C и D блокируют потоки. → [Базовая теория](basics.ru.md#ожидание-нескольких-задач)

</details>

## 2. 🟢 Какой таймер выбрать, чтобы раз в минуту выполнять async-метод очистки?

- A. `System.Threading.Timer` с async-лямбдой
- B. `System.Timers.Timer`
- C. `PeriodicTimer` в цикле с `await timer.WaitForNextTickAsync(ct)`
- D. `while (true) { Thread.Sleep(60000); Cleanup().Wait(); }`

<details><summary>Ответ</summary>

**C.** Тело выполняется в обычном async-цикле: не перекрывается само с собой, исключения видны, остановка — отменой токена. A — это `async void` с перекрытием вызовов, B глотает исключения, D блокирует поток. → [Базовая теория](basics.ru.md#таймеры)

</details>

## 3. 🟢 Что выведет код?

```csharp
static async IAsyncEnumerable<int> Pages()
{
    for (int i = 1; i <= 100; i++) { Console.Write($"fetch{i} "); await Task.Yield(); yield return i; }
}
await foreach (int p in Pages()) if (p == 2) break;
```

<details><summary>Ответ</summary>

**`fetch1 fetch2 `.** Асинхронный поток ленив: следующий элемент вычисляется, только когда его запросили. `break` останавливает перебор и освобождает перечислитель, третья страница не загружается. → [Базовая теория](basics.ru.md#асинхронные-потоки)

</details>

## 4. 🟢 Найдите ошибку

```csharp
public async void SaveAsync(Order order)
{
    await _db.SaveAsync(order);
}
```

<details><summary>Ответ</summary>

`async void`: вызывающий код не может дождаться завершения и не может поймать исключение. Ошибка сохранения бросится в пул потоков и завершит процесс. Нужно `async Task SaveAsync(...)`, а вызывающий код должен делать `await`. `async void` допустим только для обработчиков событий. → [Базовая теория](basics.ru.md#ошибки-новичка)

</details>

## 5. 🟢 Нужно обработать 10 000 URL, но не больше 8 запросов одновременно. Что выбрать?

- A. `Task.WhenAll(urls.Select(FetchAsync))`
- B. `Parallel.ForEachAsync(urls, new ParallelOptions { MaxDegreeOfParallelism = 8 }, …)`
- C. `foreach` с `await` по одному
- D. `Parallel.ForEach` с `.Result`

<details><summary>Ответ</summary>

**B.** Восемь рабочих задач по очереди берут URL из коллекции. A запускает все 10 000 запросов сразу, C — по одному, D блокирует потоки пула. → [Базовая теория](basics.ru.md#ограничение-параллелизма)

</details>

## 6. 🟡 Что не так с этим кодом?

```csharp
await Task.Factory.StartNew(async () =>
{
    await Task.Delay(1000);
    Console.WriteLine("done");
});
Console.WriteLine("after");
```

<details><summary>Ответ</summary>

`StartNew` с async-лямбдой возвращает `Task<Task>`. Внешняя задача завершается на первом `await` внутри лямбды, поэтому `"after"` выводится сразу, а `"done"` — через секунду, если процесс ещё работает (в консольной программе, где это последняя строка, `"done"` не выводится: процесс завершается раньше). Нужен `Task.Run(async () => …)` или `.Unwrap()`. → [Продвинутая теория](advanced.ru.md#taskfactorystartnew-и-longrunning)

</details>

## 7. 🟡 Какие утверждения о `ValueTask` верны? (несколько ответов)

- A. её можно ждать сколько угодно раз
- B. при синхронном завершении она не выделяет память
- C. `GetAwaiter().GetResult()` до завершения может бросить `InvalidOperationException`
- D. она всегда быстрее `Task`

<details><summary>Ответ</summary>

**B, C.** При попадании в кеш `ValueTask` выделила 0 байт, а `Task.FromResult` — 72. Пуловая `ValueTask` бросает `InvalidOperationException` и при втором `await`, и при блокирующем ожидании до завершения — поэтому A неверно. D неверно: на асинхронном пути выигрыша нет, а правила строже. → [Продвинутая теория](advanced.ru.md#valuetask-когда-и-по-каким-правилам)

</details>

## 8. 🟡 Метод библиотеки вызывают из WPF через `.Result`. Почему с `ConfigureAwait(false)` внутри библиотеки взаимоблокировки нет?

<details><summary>Ответ</summary>

`.Result` блокирует единственный поток UI. Без `ConfigureAwait(false)` продолжение библиотеки должно выполниться в контексте UI, то есть в заблокированном потоке, — оба ждут друг друга. С `ConfigureAwait(false)` продолжение идёт в пул, задача завершается, и `.Result` возвращается. Правильное решение всё равно — `await` вместо `.Result`. → [Продвинутая теория](advanced.ru.md#взаимоблокировка-sync-over-async)

</details>

## 9. 🟡 Что вернёт `await work.WaitAsync(TimeSpan.FromSeconds(1))`, если `work` длится 10 секунд, и что будет с `work`?

<details><summary>Ответ</summary>

Через секунду `WaitAsync` бросит `TimeoutException`, а `work` **продолжит работать** до конца: `WaitAsync` прекращает только ожидание. Чтобы остановить саму операцию, нужен токен с таймаутом, переданный в неё. → [Продвинутая теория](advanced.ru.md#waitasync-ограничить-ожидание)

</details>

## 10. 🟡 Как проверить в тесте, что код повторяет запрос через 1, 2 и 4 секунды, не ожидая 7 секунд?

<details><summary>Ответ</summary>

Передавать в код `TimeProvider` и использовать `Task.Delay(delay, time)`. В тесте — `FakeTimeProvider`: `Advance` двигает время и запускает таймеры. Тест модуля `Retry_backs_off_exponentially` проверяет моменты попыток `0, 1, 3` секунды за миллисекунды. → [Продвинутая теория](advanced.ru.md#таймеры-и-timeprovider)

</details>

## 11. 🔴 Что выведет код в сборке Release?

```csharp
int ticks = 0;
void Start() { new Timer(_ => Interlocked.Increment(ref ticks), null, 0, 10); }
Start();
await Task.Delay(100);
int before = ticks;
GC.Collect(); GC.WaitForPendingFinalizers(); GC.Collect();
await Task.Delay(300);
Console.WriteLine(ticks - before);
```

<details><summary>Ответ</summary>

**`0`.** На таймер нет ссылок, сборщик мусора собирает его, финализатор останавливает внутренний таймер. Таймер нужно хранить в поле. → [Экспертная теория](expert.ru.md#таймер-без-ссылки-останавливается)

</details>

## 12. 🔴 Сколько объектов выделяет async-метод с тремя `await`, если все три операции завершились асинхронно?

- A. ни одного
- B. один — коробку машины состояний, она же возвращаемая задача
- C. три — по одному на каждый `await`
- D. четыре — машину состояний и три задачи

<details><summary>Ответ</summary>

**B.** На первом настоящем ожидании builder упаковывает структуру машины состояний в `AsyncStateMachineBox`, который и есть `Task`, и дальше использует его для всех `await`. Для `TwoAwaits` в замере — 96 байт на вызов. Сами ожидаемые операции могут выделять свои объекты. → [Экспертная теория](expert.ru.md#builder-и-коробка)

</details>

## 13. 🔴 Что нужно, чтобы можно было написать `await TimeSpan.FromSeconds(1)`?

<details><summary>Ответ</summary>

Метод расширения `GetAwaiter(this TimeSpan)`, возвращающий awaiter с `IsCompleted`, `GetResult()` и `OnCompleted` — например `Task.Delay(delay).GetAwaiter()`. `await` компилируется по шаблону, а не по интерфейсу. → [Экспертная теория](expert.ru.md#шаблон-awaiter)

</details>
