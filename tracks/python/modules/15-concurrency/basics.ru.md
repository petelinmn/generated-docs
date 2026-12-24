---
title: "Потоки и процессы: базовая теория"
lang: ru
track: python
kind: module
doc: basics
slug: 15-concurrency
part: 2
tags: [threads,multiprocessing,gil,concurrency,parallelism,thread-safety]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-24
---

# Потоки и процессы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [14 · Asyncio](../14-asyncio/basics.ru.md#конкурентность-без-потоков), [10 · Декораторы и замыкания](../10-decorators-and-closures/overview.ru.md) · **Время:** ~3 ч

## О чём этот модуль

[Asyncio](../14-asyncio/basics.ru.md) справляется с ожиданием, но не ускоряет вычисления: пока одна корутина считает, остальные стоят. Когда нужно использовать несколько ядер процессора или вызвать синхронную библиотеку, не блокируя программу, применяют потоки и процессы. У них есть цена: общие данные становятся источником трудноуловимых ошибок. Модуль объясняет, чем потоки отличаются от процессов, что такое GIL и как безопасно работать с общим состоянием.

К концу модуля читатель умеет:

- объяснить GIL и выбрать между потоками, процессами и asyncio по характеру задачи;
- запускать пул потоков и процессов через `concurrent.futures`;
- воспроизвести и исправить гонку данных блокировкой;
- организовать передачу работы между потоками через очередь.

## Как устроены потоки и процессы

Аналогия: кухня ресторана. **Потоки** — несколько поваров на одной кухне с общим столом: они быстро передают друг другу продукты, но могут столкнуться у одной сковороды. **Процессы** — отдельные кухни: никто не мешает друг другу, но продукты приходится носить между ними. **GIL** — правило CPython «у плиты в каждый момент работает один повар»: ожидание (доставка продуктов) не мешает, а вот готовка на плите — по очереди.

```mermaid
flowchart TD
    T["задача"] --> Q{"чем занята?"}
    Q -->|"ждёт сеть, диск"| IO["потоки или asyncio"]
    Q -->|"считает на процессоре"| CPU["процессы"]
    IO --> G["GIL отпускается на время ожидания"]
    CPU --> P["у каждого процесса свой интерпретатор и свой GIL"]
```

Определения:

- **Поток (thread)** — независимая цепочка выполнения внутри процесса; потоки делят память.
- **Процесс (process)** — отдельная программа со своей памятью; процессы обмениваются данными через сериализацию.
- **GIL** — глобальная блокировка интерпретатора CPython: Python-код в одном процессе исполняет один поток одновременно.
- **Гонка данных (race condition)** — результат зависит от порядка выполнения потоков.


## GIL

CPython выполняет байт-код под **глобальной блокировкой интерпретатора** (GIL): в обычной сборке в каждый момент Python-код выполняет один поток. Поток отпускает GIL, когда ждёт ввода-вывода (`sleep`, сокеты, файлы) или работает в C-коде, который его освобождает (NumPy, `hashlib` на больших данных, сжатие).

```python
import time
from concurrent.futures import ThreadPoolExecutor


def download(n: int) -> int:
    time.sleep(0.3)                 # I/O wait: the GIL is released
    return n * 10


start = time.perf_counter()
with ThreadPoolExecutor(max_workers=5) as pool:
    results = list(pool.map(download, range(5)))
print(results, f"{time.perf_counter() - start:.1f}s")     # ~0.3, not 1.5
```

```text
[0, 10, 20, 30, 40] 0.3s
```

Пять «загрузок» по 0.3 с заняли около 0.3 с: пока потоки ждут, GIL свободен. С вычислениями иначе:

```python
import time
from concurrent.futures import ProcessPoolExecutor, ThreadPoolExecutor


def count_primes(limit: int) -> int:
    return sum(all(n % d for d in range(2, int(n ** 0.5) + 1)) for n in range(2, limit))


def timed(executor_cls) -> float:
    start = time.perf_counter()
    with executor_cls(max_workers=4) as pool:
        results = list(pool.map(count_primes, [300_000] * 4))
    assert len(set(results)) == 1
    return time.perf_counter() - start


if __name__ == "__main__":                       # required for processes on Windows/macOS
    start = time.perf_counter()
    for _ in range(4):
        count_primes(300_000)
    sequential = time.perf_counter() - start
    threads, processes = timed(ThreadPoolExecutor), timed(ProcessPoolExecutor)
    print("threads faster than sequential:", threads < sequential * 0.7)
    print("processes faster than sequential:", processes < sequential * 0.7)
```

```text
threads faster than sequential: False
processes faster than sequential: True
```

Потоки не ускорили подсчёт простых чисел, процессы — ускорили: у каждого процесса свой интерпретатор и свой GIL.

## Потоки

```python
import threading
import time


def worker(name: str, delay: float) -> None:
    time.sleep(delay)
    print(f"{name} finished in thread {threading.current_thread().name}")


threads = [threading.Thread(target=worker, args=(f"job{i}", 0.1 * (3 - i)), name=f"T{i}") for i in range(3)]
for t in threads:
    t.start()
for t in threads:
    t.join()                        # wait for all
print("all done, active threads:", threading.active_count())
```

```text
job2 finished in thread T2
job1 finished in thread T1
job0 finished in thread T0
all done, active threads: 1
```

`Thread(target=f, args=...)`, `start()` — запустить, `join()` — дождаться. Обычно вместо ручного управления используют пул.

## concurrent.futures

```python
import time
from concurrent.futures import ThreadPoolExecutor, as_completed


DELAYS = {"a.com": 0.2, "bad.org": 0.1, "xyz.io": 0.0}


def fetch(url: str) -> str:
    time.sleep(DELAYS[url])
    if "bad" in url:
        raise ConnectionError(url)
    return url.upper()


urls = ["a.com", "bad.org", "xyz.io"]
with ThreadPoolExecutor() as pool:
    futures = {pool.submit(fetch, u): u for u in urls}     # submit returns a Future
    for fut in as_completed(futures):                        # in completion order
        url = futures[fut]
        try:
            print(url, "->", fut.result())
        except ConnectionError as e:
            print(url, "-> failed:", e)
```

```text
xyz.io -> XYZ.IO
bad.org -> failed: bad.org
a.com -> A.COM
```

| Метод | Что делает |
|---|---|
| `pool.submit(f, *args)` | запланировать вызов, вернуть `Future` |
| `pool.map(f, iterable)` | результаты в порядке входа |
| `future.result(timeout=)` | дождаться результата или исключения |
| `as_completed(futures)` | `Future` в порядке завершения |
| `with Executor() as pool` | при выходе дождаться всех задач |

Исключение из задачи поднимается при вызове `result()`.

## Процессы

```python
from concurrent.futures import ProcessPoolExecutor


def square(x: int) -> int:
    return x * x


if __name__ == "__main__":
    with ProcessPoolExecutor() as pool:
        print(list(pool.map(square, range(6))))
```

```text
[0, 1, 4, 9, 16, 25]
```

`ProcessPoolExecutor` запускает отдельные процессы. На Windows и macOS они стартуют методом `spawn`: новый интерпретатор импортирует ваш модуль заново. Поэтому код запуска пула должен быть под `if __name__ == "__main__":`, а функции — на уровне модуля.

## Что выбрать

| | Потоки | Процессы | asyncio |
|---|---|---|---|
| Ускоряют | ввод-вывод | вычисления | ввод-вывод |
| Память | общая | раздельная | общая (один поток) |
| Стоимость | средняя | высокая (запуск, сериализация) | низкая |
| Синхронизация | `Lock`, `Queue` | `Queue`, `Manager`, общая память | `asyncio.Lock` |
| Подходит для | блокирующих библиотек | CPU-задач на чистом Python | тысяч соединений |

## Сценарий: два покупателя одновременно

Остаток товара — общая переменная. Четыре потока «продают» по 20 штук из 100; в конце должно остаться 20. Между чтением остатка и записью нового значения может произойти переключение на другой поток.

```python
import queue
import threading
import time

stock = {"mouse": 100}


def sell_unsafe(n):
    for _ in range(n):
        current = stock["mouse"]
        time.sleep(0)            # a switch point between read and write
        stock["mouse"] = current - 1


def run(target, args_n, workers=4):
    threads = [threading.Thread(target=target, args=(args_n,)) for _ in range(workers)]
    for t in threads:
        t.start()
    for t in threads:
        t.join()


stock["mouse"] = 100
run(sell_unsafe, 20)
print("unsafe: expected 20, got", stock["mouse"])

lock = threading.Lock()


def sell_safe(n):
    for _ in range(n):
        with lock:
            current = stock["mouse"]
            time.sleep(0)
            stock["mouse"] = current - 1


stock["mouse"] = 100
run(sell_safe, 20)
print("safe: expected 20, got", stock["mouse"])
```

```text
unsafe: expected 20, got 33
safe: expected 20, got 20
```

### Разбор

- В небезопасной версии несколько потоков прочитали одно и то же значение остатка, каждый вычел единицу и записал результат: часть продаж «потерялась». Число в выводе (`33`) меняется от запуска к запуску (в другом прогоне получилось `22`) — именно такая нестабильность и отличает гонки данных: ошибка проявляется не всегда, и на тестовом стенде её можно не заметить.
- `time.sleep(0)` лишь делает переключение вероятным; без него гонка тоже возможна (просто реже), потому что операция «прочитать — вычесть — записать» не атомарна.
- `threading.Lock` в `with lock:` допускает в защищённый блок только один поток: остальные ждут. Результат стабилен: ровно `20`.
- Цена блокировки — ожидание: чем шире защищённый блок, тем меньше пользы от потоков. Защищают минимальный участок — «прочитать и записать».
- Если нужны блокировки в нескольких местах, есть риск **взаимной блокировки** (deadlock): два потока держат по одной блокировке и ждут чужую. Защита: всегда брать блокировки в одном порядке и держать их недолго.

## Передача работы через очередь

Надёжнее, чем делить данные, — передавать их. Один поток кладёт задания в очередь, другие их забирают; сама очередь потокобезопасна.

```python
q = queue.Queue()
done = object()
processed = []


def worker():
    while True:
        item = q.get()
        if item is done:
            q.task_done()
            return
        processed.append(item * 2)
        q.task_done()


ths = [threading.Thread(target=worker) for _ in range(3)]
for t in ths:
    t.start()
for i in range(6):
    q.put(i)
for _ in ths:
    q.put(done)
q.join()
for t in ths:
    t.join()
print(sorted(processed))
```

```text
[0, 2, 4, 6, 8, 10]
```

- Каждое задание достаётся ровно одному из трёх потоков; `Queue` сама следит за блокировками.
- Объект-«стоп» (`done`) по одному на каждого работника завершает потоки; без него они ждали бы вечно.
- `q.join()` возвращается, когда на каждое `put` вызвано `task_done`.
- Список `processed` растёт из нескольких потоков: добавление в список в CPython выполняется атомарно, но на порядок элементов рассчитывать нельзя — поэтому результат отсортирован.

## Как выбрать модель параллелизма

Выбор строится на ответе на два вопроса: «на что тратится время?» и «нужно ли делить данные между исполнителями?».

**Время уходит на ожидание** (сеть, диск, база). Процессор простаивает, поэтому нужно лишь не ждать по очереди. Если ожидающих операций сотни и тысячи, подходит asyncio: корутина стоит дешевле потока. Если операции выполняет синхронная библиотека, которую нельзя переписать, подойдёт пул потоков. GIL здесь не мешает: во время ожидания он освобождается.

**Время уходит на вычисления** (обработка изображений, парсинг больших файлов, расчёты). Здесь ограничивает процессор, и потоки с GIL ускорения не дадут — несколько потоков по очереди выполняют Python-код. Нужны процессы: каждый со своим интерпретатором и своим GIL работает на своём ядре. Цена — копирование данных между процессами (аргументы и результаты сериализуются) и более долгий запуск. Если задача мелкая, накладные расходы могут превысить выигрыш.

**Нужно делить состояние.** Чем меньше общих изменяемых данных, тем меньше шансов на гонку. Предпочитайте передачу значений (очереди, результаты `Future`) защите общих переменных блокировками. Если общее состояние неизбежно — один владелец, который его меняет, или блокировка вокруг минимального участка.

Отдельно стоит отметить, что в сборках Python без GIL (free-threaded, экспериментальные в 3.13 и далее) потоки смогут исполнять Python-код параллельно; эта возможность подробнее разбирается в [продвинутом](advanced.ru.md) и [экспертном](expert.ru.md) материале. Для практики базовые правила остаются теми же: потоки — для ожидания, процессы — для вычислений, а общие данные нужно защищать.

## Когда что использовать

| Задача | Выбор | Почему |
|---|---|---|
| сотни сетевых запросов | asyncio | дешевле потоков |
| вызов синхронной библиотеки с ожиданием | потоки (`ThreadPoolExecutor`) | GIL отпускается при ожидании |
| вычисления на процессоре | процессы (`ProcessPoolExecutor`) | свой GIL у каждого процесса |
| несколько потоков меняют общие данные | `Lock` или очередь | без этого гонка |
| поток-производитель и потоки-потребители | `queue.Queue` | потокобезопасно, без ручных блокировок |
| данные тяжело сериализовать | потоки или общая память | процессы копируют данные |
| простая программа | один поток | параллелизм добавляет ошибки |

Сравнение с другими языками: в C# потоки выполняют код по-настоящему параллельно на нескольких ядрах, а `lock` и `Task` служат для защиты данных ([C#: потоки и параллелизм](../../../csharp/modules/18-concurrency/overview.ru.md)); в Python из-за GIL параллелизм вычислений достигается процессами. В Go горутины и каналы выполняют ту же роль, что очереди.

## Попробуйте сами

1. Увеличьте `workers` до 8 в `run(sell_unsafe, 20)`. Как изменится потеря обновлений?
2. Что произойдёт, если взять `lock` повторно внутри `with lock:` в том же потоке?
3. Почему `sorted(processed)` нужен при выводе?
4. Почему для `ProcessPoolExecutor` код запуска обязательно помещают под `if __name__ == "__main__":` на Windows и macOS?

<details>
<summary>Ответы</summary>

1. Потерь будет больше: при ожидаемом остатке `100 − 8·20 < 0` результат ещё сильнее отличается от правильного, а разброс между запусками растёт. Число меняется от прогона к прогону.
2. Поток заблокирует сам себя навсегда: `threading.Lock` не реентерабелен. Для повторного захвата одним потоком нужен `threading.RLock`.
3. Потоки завершают задания в произвольном порядке, и порядок добавления в `processed` не совпадает с порядком `put`.
4. Дочерний процесс импортирует главный модуль заново; без защиты он снова запустил бы создание пула, что приводит к рекурсивному порождению процессов.

</details>

## Частые ошибки

- Потоки для вычислений на чистом Python — ускорения нет.
- `ProcessPoolExecutor` без `if __name__ == "__main__":`.
- `lambda` или локальная функция в пуле процессов — не сериализуется.
- Общие изменяемые данные между потоками без блокировки.
- Процессы для мелких задач — накладные расходы больше выигрыша.

## Итоги

- GIL позволяет одному потоку исполнять Python-код в процессе: потоки полезны при ожидании ввода-вывода, процессы — для вычислений.
- `concurrent.futures` даёт пулы потоков и процессов с общим интерфейсом.
- Общие изменяемые данные в потоках приводят к гонкам; `Lock` защищает минимальный участок, но создаёт ожидание и риск взаимной блокировки.
- Очередь (`queue.Queue`) безопаснее общих переменных: данные передаются, а не делятся.
- Для сетевого ожидания обычно лучше asyncio; потоки и процессы выбирают по характеру задачи.

**Дальше:** все примеры до сих пор были скриптами. Чтобы поделиться кодом с другими, его нужно оформить как пакет. [Следующий модуль](../16-packaging/basics.ru.md) объясняет сборку, зависимости и публикацию.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md): блокировки, очереди, обмен данными
- [C#: многопоточность](../../../csharp/modules/18-concurrency/basics.ru.md)

## Источники

- [threading](https://docs.python.org/3/library/threading.html)
- [concurrent.futures](https://docs.python.org/3/library/concurrent.futures.html)
- [multiprocessing](https://docs.python.org/3/library/multiprocessing.html)
- [Glossary: global interpreter lock](https://docs.python.org/3/glossary.html#term-global-interpreter-lock)
- [multiprocessing: The spawn and forkserver start methods](https://docs.python.org/3/library/multiprocessing.html#the-spawn-and-forkserver-start-methods)
