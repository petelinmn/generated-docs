---
title: "Упражнения: 08 · Устройство async"
lang: ru
track: dotnet-internals
kind: module
doc: exercises
slug: 08-async-internals
part: 2
tags: [dotnet, clr, async-await, task, value-task, execution-context]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# Упражнения: 08 · Устройство async

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Ошибка сейчас или потом

**Задача:** сделайте так, чтобы неверный номер заказа давал исключение при вызове, а ошибка сети — на `await`.

<details>
<summary>Подсказка</summary>


Разделите метод на обычный и `async`.


</details>

<details>
<summary>Решение</summary>


`app.cs`:

```csharp
Task<int> lazy = Fail();
Console.WriteLine($"the call did not throw, status {lazy.Status}");
try { await lazy; } catch (InvalidOperationException error) { Console.WriteLine($"await: {error.Message}"); }
try { _ = FailAtOnce(0); } catch (ArgumentOutOfRangeException) { Console.WriteLine("the check ran at the call"); }

static async Task<int> Fail() { await Task.CompletedTask; throw new InvalidOperationException("no price"); }

static Task<int> FailAtOnce(int id)
{
    ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
    return Core(id);
    static async Task<int> Core(int id) { await Task.Delay(1); return id; }
}
```

```text
the call did not throw, status Faulted
await: no price
the check ran at the call
```

Внешний метод без `async` проверяет аргументы сразу, внутренний возвращает задачу. Если весь метод `async`, проверка тоже попала бы в задачу.


</details>

## 2. Второе ожидание в автомате

**Задача:** дополните автомат из [базовой части](basics.ru.md) вторым шагом: после паузы ждать `Task<int>` с ценой и вернуть `Order + цена`. Опишите поля и ветки `MoveNext`.

<details>
<summary>Подсказка</summary>


Каждая остановка — новый номер шага и своё поле для ожидающего.


</details>

<details>
<summary>Решение</summary>

Поля: `_step`, `_awaiter` (`TaskAwaiter`), `_price` (`TaskAwaiter<int>`).

1. Шаг 0: запустить паузу, `_step = 1`, если не готова — подписаться и выйти.
2. Шаг 1: `_awaiter.GetResult()`; получить `_price`, `_step = 2`, если не готова — подписаться и выйти.
3. Шаг 2: `Builder.SetResult(Order + _price.GetResult())`.

Ветки должны «проваливаться» из шага в шаг, когда ждать не нужно. Компилятор строит ровно это.

</details>

## 3. Кэш без выделений

**Задача:** `Task<Price> GetAsync(int id)` отвечает из кэша в 98% случаев и вызывается 50 000 раз в секунду. Сколько памяти в секунду уходит на задачи? Предложите два способа убрать её и назовите ограничения.

<details>
<summary>Подсказка</summary>


В примере задача занимала 72 байта.


</details>

<details>
<summary>Решение</summary>

50 000 × 72 ≈ 3,6 МБ/с: немного, но это лишняя работа для поколения 0.

1. `ValueTask<Price>`: ноль при попадании. Вызывающие должны ждать один раз; для `WhenAll` — `AsTask()`.
2. Хранить в кэше саму `Task<Price>`: одна задача на ключ, отдаётся всем. Заодно два одновременных промаха ждут одну загрузку. Упавшую задачу из кэша нужно удалить.

Второй способ часто лучше: он убирает и выделения, и повторные запросы.

</details>
