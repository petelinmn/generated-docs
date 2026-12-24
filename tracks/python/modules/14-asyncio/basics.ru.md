---
title: "Asyncio: базовая теория"
lang: ru
track: python
kind: module
doc: basics
slug: 14-asyncio
part: 2
tags: [asyncio,async-await,event-loop,coroutine,concurrency,structured-concurrency]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-24
---

# Asyncio: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [06 · Исключения и контекстные менеджеры](../06-exceptions-and-context-managers/basics.ru.md), [07 · Итераторы и генераторы](../07-iterators-and-generators/basics.ru.md) · **Время:** ~3 ч

## О чём этот модуль

Страница товара в магазине собирается из нескольких запросов: цена, остаток, отзывы. Если выполнять их по очереди, время страницы равно сумме ожиданий; если одновременно — самому медленному ответу. Почти всё время такая программа не вычисляет, а ждёт ответа сети. Модуль объясняет, как написать код, который во время ожидания одной операции занимается другими, и как при этом не потерять ошибки и не перегрузить внешний сервис.

К концу модуля читатель умеет:

- объяснить, что такое событийный цикл, корутина и `await`;
- запускать операции конкурентно через `asyncio.gather` и `TaskGroup`;
- ограничивать число одновременных операций (`Semaphore`) и время ожидания (`timeout`);
- обрабатывать ошибки в группе задач и не блокировать цикл синхронными вызовами.

## Как работает asyncio

Аналогия: один официант (поток) обслуживает несколько столиков. Он принял заказ у первого и, пока кухня готовит, не стоит у кухни, а идёт к второму столику. Когда блюдо готово, возвращается. Официант один, но столиков обслуживается много: ждать выгодно, пока заняты другие.

```mermaid
sequenceDiagram
    participant L as событийный цикл
    participant A as задача A
    participant B as задача B
    L->>A: выполнять до await
    A-->>L: await sleep (жду)
    L->>B: выполнять до await
    B-->>L: await sleep (жду)
    Note over L: ожидание завершено
    L->>A: продолжить
    L->>B: продолжить
```

Определения:

- **Событийный цикл (event loop)** — планировщик, который запускает корутины и возобновляет их, когда ожидаемое событие наступило.
- **Корутина (coroutine)** — функция `async def`; её вызов создаёт объект, который ещё не выполняется.
- **`await`** — точка, где корутина отдаёт управление циклу и ждёт результата.
- **Задача (Task)** — корутина, запущенная в цикле и выполняющаяся «в фоне».


## Конкурентность без потоков

```python
import asyncio
import time


async def fetch(name: str, delay: float) -> str:
    await asyncio.sleep(delay)          # a non-blocking wait: the loop runs others
    return f"{name} done"


async def main() -> None:
    start = time.perf_counter()
    results = await asyncio.gather(fetch("a", 0.3), fetch("b", 0.3), fetch("c", 0.3))
    print(results)
    print(f"elapsed ≈ {time.perf_counter() - start:.1f}s")   # ~0.3, not 0.9


asyncio.run(main())
```

```text
['a done', 'b done', 'c done']
elapsed ≈ 0.3s
```

Три «запроса» по 0.3 с заняли около 0.3 с: пока один ждёт, выполняются другие. Это **конкурентность** — задачи чередуются в одном потоке. **Параллелизм** — одновременное выполнение на разных ядрах — даёт модуль [15 · Потоки и процессы](../15-concurrency/overview.ru.md).

| | asyncio | Потоки | Процессы |
|---|---|---|---|
| Ускоряет | ввод-вывод | ввод-вывод | вычисления |
| Переключение | только на `await` | в любой момент | — |
| Цена задачи | очень дёшево (тысячи) | дороже (десятки–сотни) | дорого |

## Корутины

```python
import asyncio


async def greet() -> str:
    return "hello"


coro = greet()                  # calling does NOT run the body
print(type(coro).__name__)
print(asyncio.run(coro))        # the event loop runs it
```

```text
coroutine
hello
```

`async def` — корутинная функция; её вызов создаёт **корутину**, но не выполняет тело. Выполнить её можно:

- `await coro` — внутри другой корутины;
- `asyncio.run(coro)` — точка входа программы: создаёт цикл событий, выполняет корутину и закрывает цикл;
- `asyncio.create_task(coro)` — запланировать как задачу.

`await` можно писать только внутри `async def`.

## Последовательно и конкурентно

```python
import asyncio
import time


async def step(n: int) -> int:
    await asyncio.sleep(0.2)
    return n


async def sequential() -> list[int]:
    return [await step(1), await step(2), await step(3)]     # one after another


async def concurrent() -> list[int]:
    return list(await asyncio.gather(step(1), step(2), step(3)))


for fn in (sequential, concurrent):
    start = time.perf_counter()
    print(fn.__name__, asyncio.run(fn()), f"{time.perf_counter() - start:.1f}s")
```

```text
sequential [1, 2, 3] 0.6s
concurrent [1, 2, 3] 0.2s
```

`await` подряд — последовательно: каждый шаг ждёт предыдущий. `gather` запускает все корутины сразу и возвращает результаты в **порядке аргументов**.

## Задачи

```python
import asyncio


async def worker(name: str) -> str:
    print(f"  {name} started")
    await asyncio.sleep(0.1)
    print(f"  {name} finished")
    return name


async def main() -> None:
    task = asyncio.create_task(worker("background"))   # scheduled right away
    print("main keeps going")
    await asyncio.sleep(0)                              # give the loop a chance
    print("main does other work")
    print("result:", await task)


asyncio.run(main())
```

```text
main keeps going
  background started
main does other work
  background finished
result: background
```

`create_task` планирует корутину сразу, но она начнёт выполняться, когда текущая корутина отдаст управление (`await`). `await task` ждёт результат.

## Ошибки в gather

```python
import asyncio


async def ok() -> str:
    await asyncio.sleep(0.1)
    return "ok"


async def boom() -> str:
    raise ValueError("boom")


async def main() -> None:
    print(await asyncio.gather(ok(), boom(), return_exceptions=True))
    try:
        await asyncio.gather(ok(), boom())
    except ValueError as e:
        print("first error propagated:", e)


asyncio.run(main())
```

```text
['ok', ValueError('boom')]
first error propagated: boom
```

По умолчанию первое исключение пробрасывается из `gather`, но остальные корутины продолжают работать. `return_exceptions=True` возвращает исключения в списке результатов. Для надёжной обработки ошибок есть `TaskGroup` ([продвинутая теория](advanced.ru.md#taskgroup)).

## Блокирующие вызовы

```python
import asyncio
import time


async def bad(n: int) -> None:
    time.sleep(0.2)             # blocks the whole event loop


async def good(n: int) -> None:
    await asyncio.sleep(0.2)


async def run_three(fn) -> None:
    await asyncio.gather(*(fn(i) for i in range(3)))


for fn in (bad, good):
    start = time.perf_counter()
    asyncio.run(run_three(fn))
    print(f"{fn.__name__}: {time.perf_counter() - start:.1f}s")
```

```text
bad: 0.6s
good: 0.2s
```

`time.sleep` блокирует поток, и цикл событий стоит: три задачи выполнились последовательно. Та же проблема с `requests`, синхронными драйверами БД, тяжёлыми вычислениями. Решения: асинхронные библиотеки (`httpx.AsyncClient`, `asyncpg`) или `asyncio.to_thread` ([продвинутая теория](advanced.ru.md#to_thread)).

## Сценарий: загрузка цен для страницы товара

Нужно получить цены четырёх товаров. Каждый запрос занимает 0.2 с (имитация сети через `asyncio.sleep`). Сравним последовательный запуск и `TaskGroup`.

```python
import asyncio
import time

PRICES = {"mouse": 12.5, "cable": 3.0, "monitor": 150.0, "lamp": 30.0}


async def fetch_price(sku: str, delay: float) -> float:
    await asyncio.sleep(delay)
    if sku not in PRICES:
        raise KeyError(sku)
    return PRICES[sku]


async def sequential() -> float:
    start = time.perf_counter()
    total = 0.0
    for sku in ("mouse", "cable", "monitor", "lamp"):
        total += await fetch_price(sku, 0.2)
    print(f"sequential: {total} in {time.perf_counter() - start:.1f}s")
    return total


async def with_taskgroup() -> float:
    start = time.perf_counter()
    async with asyncio.TaskGroup() as tg:
        tasks = [tg.create_task(fetch_price(s, 0.2)) for s in ("mouse", "cable", "monitor", "lamp")]
    total = sum(t.result() for t in tasks)
    print(f"taskgroup: {total} in {time.perf_counter() - start:.1f}s")
    return total
```

```text
sequential: 195.5 in 0.8s
taskgroup: 195.5 in 0.2s
```

### Разбор

- Последовательный вариант ждёт каждый ответ перед следующим: 4 × 0.2 = 0.8 с. `TaskGroup` запускает все четыре сразу, и общее время — около 0.2 с, то есть самого медленного запроса.
- `async with asyncio.TaskGroup()` не выходит из блока, пока не завершатся все созданные в нём задачи. После выхода у каждой задачи уже есть результат, поэтому `t.result()` безопасен.
- Результат тот же (`195.5`): конкурентность ускоряет ожидание, а не меняет смысл программы.

## Ограничения: число запросов и время ожидания

Запустить тысячу запросов сразу — значит перегрузить сервис. Семафор пропускает одновременно не больше N задач, а `timeout` обрывает слишком долгое ожидание:

```python
active = 0
peak = 0


async def limited(sem: asyncio.Semaphore, sku: str) -> float:
    global active, peak
    async with sem:
        active += 1
        peak = max(peak, active)
        try:
            return await fetch_price(sku, 0.1)
        finally:
            active -= 1


async def with_limit() -> None:
    sem = asyncio.Semaphore(2)
    results = await asyncio.gather(*(limited(sem, s) for s in PRICES))
    print("limited:", results, "peak concurrency:", peak)


async def with_timeout() -> None:
    try:
        async with asyncio.timeout(0.1):
            await fetch_price("mouse", 1.0)
    except TimeoutError:
        print("timeout: price service too slow")
```

```text
limited: [12.5, 3.0, 150.0, 30.0] peak concurrency: 2
timeout: price service too slow
```

- Четыре задачи запущены разом, но `async with sem` пускает внутрь только две: `peak concurrency: 2`. Остальные ждут освобождения.
- `gather(*(...))` возвращает результаты в порядке передачи, независимо от того, какая закончилась первой.
- `asyncio.timeout(0.1)` отменяет вложенную операцию через 0.1 с и поднимает `TimeoutError`; запрос, который занял бы секунду, не блокирует страницу.

## Ошибки в группе задач

```python
async def failing() -> None:
    try:
        async with asyncio.TaskGroup() as tg:
            tg.create_task(fetch_price("mouse", 0.3))
            tg.create_task(fetch_price("ghost", 0.1))
    except* KeyError as eg:
        print("failed:", [repr(e) for e in eg.exceptions])


async def gather_errors() -> None:
    res = await asyncio.gather(
        fetch_price("mouse", 0.05), fetch_price("ghost", 0.05), return_exceptions=True
    )
    print("gather:", res)
```

```text
failed: ["KeyError('ghost')"]
gather: [12.5, KeyError('ghost')]
```

- В `TaskGroup` ошибка одной задачи **отменяет остальные** (долгая `mouse` не дождалась) и выходит наружу как группа исключений; её ловят через `except*`.
- `gather(..., return_exceptions=True)` не отменяет соседей: ошибки возвращаются в списке рядом с результатами, и их нужно проверять вручную.
- Выбор: `TaskGroup`, если неудача одной части делает бессмысленным всё остальное; `gather` с `return_exceptions`, если результаты независимы и нужно собрать всё, что получилось.

## Блокирующие вызовы

Синхронная функция, которая долго выполняется (чтение большого файла, `time.sleep`, тяжёлый расчёт), останавливает **весь** цикл: пока она работает, ни одна другая задача не продвигается. Такие вызовы выносят в поток:

```python
def blocking_report() -> str:
    time.sleep(0.2)
    return "report ready"


async def offload() -> None:
    start = time.perf_counter()
    r, _ = await asyncio.gather(asyncio.to_thread(blocking_report), asyncio.sleep(0.2))
    print(r, f"{time.perf_counter() - start:.1f}s")
```

```text
report ready 0.2s
```

Блокирующий отчёт и ожидание шли одновременно (0.2 с, а не 0.4): `asyncio.to_thread` выполнил функцию в отдельном потоке, освободив цикл. Для вычислений на процессоре потоки не помогут из-за GIL — для них нужны процессы ([модуль 15](../15-concurrency/basics.ru.md)).

## Как рассуждать об асинхронном коде

Для начинающего самое трудное в `asyncio` — не синтаксис, а модель, в которой код «останавливается» и «продолжается». Помогают три правила.

**Переключение происходит только на `await`.** Между двумя `await` задача выполняется без перерыва, и другая задача не может вклиниться. Поэтому внутри такого участка не нужны блокировки для общих переменных: например, увеличение счётчика без `await` посередине безопасно. Но как только между чтением и записью появляется `await`, другая задача может изменить значение — это источник гонок в асинхронном коде.

**`await` — это ожидание, а не вызов.** Строка `await fetch(...)` означает «подожди, пока операция завершится; пока ждёшь, цикл может запускать других». Чем короче участки между `await`, тем отзывчивее программа. Длинная работа без `await` (цикл по миллиону элементов) держит цикл занятым: все остальные ждут.

**Запущенная корутина — не то же, что созданная.** `coro = fetch(...)` ничего не делает; результат появляется только после `await coro` или после `create_task`. Забытый `await` — частая ошибка: Python выдаёт предупреждение `coroutine ... was never awaited`, а нужная работа не выполняется.

С этими правилами проще решить, нужен ли асинхронный код вообще. Он оправдан, когда программа большую часть времени ждёт ввода-вывода и обслуживает много соединений. Если запрос один или вся работа — вычисления, обычный синхронный код проще и не уступает в скорости.

## Когда что использовать

| Ситуация | Выбор | Почему |
|---|---|---|
| много сетевых запросов, баз, очередей | asyncio | ожидание не занимает поток |
| вычисления на процессоре | процессы | asyncio их не ускоряет |
| существующая синхронная библиотека | `asyncio.to_thread` или потоки | не блокирует цикл |
| группа связанных задач | `TaskGroup` | ошибка отменяет остальное |
| независимые запросы, нужны все результаты | `gather(return_exceptions=True)` | собирает и ошибки |
| не перегрузить сервис | `Semaphore` | ограничивает параллельность |
| не ждать вечно | `asyncio.timeout` | отмена по времени |
| простой скрипт с одним запросом | обычный синхронный код | async добавляет сложность |

Сравнение с другими языками: `async/await` Python по смыслу близок к C# ([async/await](../../../csharp/modules/10-async-await/overview.ru.md)) и JavaScript, но корутина в Python не стартует, пока её не запустят явно (`await` или задача); в JavaScript `Promise` начинает работу сразу при создании. Кроме того, весь вызывающий код должен быть асинхронным: из обычной функции нельзя написать `await`.

## Попробуйте сами

1. Что напечатает `sequential()`, если заменить `asyncio.sleep(delay)` на `time.sleep(delay)` в `fetch_price` и запустить `with_taskgroup()`? Почему?
2. Что произойдёт, если в `limited` убрать `finally`, а `fetch_price` выбросит ошибку?
3. Как изменить `with_limit`, чтобы одновременно шла только одна задача?
4. Что вернёт `asyncio.gather` без `return_exceptions`, если одна из задач упала?

<details>
<summary>Ответы</summary>

1. Около `0.8s`: `time.sleep` блокирует цикл, поэтому задачи выполняются по очереди, хотя код выглядит конкурентным. Для ожидания в `async` нужно `await asyncio.sleep`.
2. Счётчик `active` не уменьшится после ошибки, и `peak`/`active` станут неверными; `finally` гарантирует откат при любом исходе (аналог `with`).
3. `asyncio.Semaphore(1)` — пропускает по одной задаче.
4. Первое возникшее исключение поднимается из `await gather(...)`; остальные задачи не отменяются автоматически и продолжают работать, а их результаты теряются. Поэтому для групп лучше `TaskGroup`.

</details>

## Частые ошибки

- Забытый `await`: корутина не выполняется (Python предупреждает `RuntimeWarning: coroutine ... was never awaited`).
- Блокирующие вызовы внутри `async def`.
- `asyncio.run` внутри уже работающего цикла (например, в Jupyter) — `RuntimeError`.
- Ожидание, что asyncio ускорит вычисления.
- `await` в цикле там, где нужен `gather`.

## Итоги

- asyncio конкурентно выполняет операции ввода-вывода в одном потоке: пока одна ждёт, цикл занимается другими.
- Корутина `async def` не выполняется при вызове; её запускают через `await`, `asyncio.run` или задачу.
- `TaskGroup` запускает группу задач и отменяет остальные при ошибке; `gather(return_exceptions=True)` собирает всё, включая ошибки.
- `Semaphore` ограничивает параллельность, `asyncio.timeout` — время ожидания.
- Блокирующие вызовы останавливают цикл: их выносят через `asyncio.to_thread`; вычисления требуют процессов.

**Дальше:** `asyncio.to_thread` использует потоки, а вычисления на процессоре потоки не ускоряют. [Следующий модуль](../15-concurrency/basics.ru.md) объясняет потоки, процессы и GIL и когда что применять.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md): TaskGroup, тайм-ауты, отмена, очереди
- [C#: async/await](../../../csharp/modules/10-async-await/basics.ru.md) — похожий синтаксис, но задачи `Task` запускаются сразу и есть пул потоков

## Источники

- [asyncio — Asynchronous I/O](https://docs.python.org/3/library/asyncio.html)
- [Coroutines and Tasks](https://docs.python.org/3/library/asyncio-task.html)
- [asyncio.run](https://docs.python.org/3/library/asyncio-runner.html#asyncio.run)
- [asyncio.gather](https://docs.python.org/3/library/asyncio-task.html#asyncio.gather)
- [Developing with asyncio](https://docs.python.org/3/library/asyncio-dev.html)
