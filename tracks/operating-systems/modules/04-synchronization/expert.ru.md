---
title: "Синхронизация: экспертная теория"
lang: ru
track: operating-systems
kind: module
doc: expert
slug: 04-synchronization
part: 1
tags: [computer-science, operating-systems, mutex, semaphore, condition-variable, producer-consumer]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Синхронизация: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

**Futex.** В Linux захват свободного замка делается атомарной инструкцией без системного вызова; ядро нужно, только чтобы усыпить и разбудить ждущих.

**Спинлок или сон.** Если ожидание короче переключения контекста, выгоднее крутиться; ядра часто сочетают оба подхода.

**Алгоритм Петерсона** обеспечивает взаимное исключение двух потоков обычными переменными — но только при последовательной согласованности. Перебор всех состояний модели это подтверждает.

```python
def explore():
    start = (0, 0, False, False, 0)                 # pc0, pc1, flag0, flag1, turn
    seen, stack = {start}, [start]
    while stack:
        state = stack.pop()
        for i in (0, 1):
            pc = list(state[:2]); flag = list(state[2:4]); turn = state[4]
            if pc[i] == 0:   flag[i], pc[i] = True, 1
            elif pc[i] == 1: turn, pc[i] = 1 - i, 2
            elif pc[i] == 2:
                if flag[1 - i] and turn == 1 - i: continue     # keep waiting
                pc[i] = 3                                       # enter
            else:            flag[i], pc[i] = False, 0
            new = (*pc, *flag, turn)
            if new not in seen:
                seen.add(new); stack.append(new)
    return any(s[0] == 3 and s[1] == 3 for s in seen)

print("both in critical section:", explore())
```

```text
both in critical section: False
```

## Справочник

| Примитив | Кто может освободить | Типичное применение |
|---|---|---|
| `Lock` | любой поток (в Python) | критическая секция |
| `RLock` | только владелец | повторный вход |
| `Semaphore` | любой | ограничение числа |
| `Condition` | с замком | ожидание состояния |
| `Event` | любой | разовый сигнал |
| `Barrier` | — | фазы |
| `Queue` | — | передача данных |

| Задача синхронизации | Суть | Решение |
|---|---|---|
| производитель — потребитель | буфер ограничен | два условия или очередь |
| читатели — писатели | параллельное чтение | RW-lock |
| обедающие философы | циклическое ожидание | порядок захвата |

## Подвохи

### Обычный замок не реентерабелен

```python
import threading

plain, reentrant = threading.Lock(), threading.RLock()
plain.acquire()
print(plain.acquire(timeout=0.1))            # the same thread would wait for itself
plain.release()
with reentrant:
    with reentrant:
        print("nested acquire works")
```

```text
False
nested acquire works
```

### Сигнал до ожидания теряется

```python
import threading

cond = threading.Condition()

with cond:
    cond.notify()                     # nobody is waiting: the signal is lost
with cond:
    print(cond.wait(timeout=0.1))

done = threading.Event()
done.set()                            # an event remembers that it happened
print(done.wait(timeout=0.1))
```

```text
False
True
```

### Лишний `release` у семафора

```python
import threading

s = threading.Semaphore(1)
s.release()
print(s.acquire(blocking=False), s.acquire(blocking=False))     # capacity silently grew to 2

b = threading.BoundedSemaphore(1)
try:
    b.release()
except ValueError:
    print("BoundedSemaphore catches the bug")
```

```text
True True
BoundedSemaphore catches the bug
```

### Атомарность отдельных операций не защищает последовательность

`if key not in d: d[key] = ...` может выполниться двумя потоками одновременно, даже если каждая операция со словарём безопасна.

## Компромиссы и альтернативы

- **Один замок или много:** простота против параллелизма.
- **RW-lock:** выигрывает только при долгих и частых чтениях; иначе накладные расходы выше пользы.
- **Блокировки или неизменяемость:** копии вместо замков упрощают код.

## Вопросы с собеседований

**1. Мьютекс и бинарный семафор?**

<details><summary>Ответ</summary>

У мьютекса есть владелец; семафор может освободить другой поток.

</details>

**2. Почему `while` вокруг `wait`?**

<details><summary>Ответ</summary>

Ложные пробуждения и изменение условия до захвата замка.

</details>

**3. Что такое критическая секция?**

<details><summary>Ответ</summary>

Участок, работающий с общими данными, который нельзя выполнять параллельно.

</details>

**4. Свойства хорошего замка?**

<details><summary>Ответ</summary>

Взаимное исключение, прогресс, ограниченное ожидание.

</details>

**5. Что такое обратное давление?**

<details><summary>Ответ</summary>

Производитель замедляется, когда потребитель не успевает.

</details>

**6. Когда спинлок оправдан?**

<details><summary>Ответ</summary>

Очень короткое ожидание на многоядерной системе без вытеснения владельца.

</details>

**7. Что такое монитор?**

<details><summary>Ответ</summary>

Объект с замком и условными переменными, защищающими его состояние.

</details>

**8. Что такое livelock?**

<details><summary>Ответ</summary>

Потоки активно реагируют друг на друга и не продвигаются.

</details>

**9. Нужны ли замки в asyncio?**

<details><summary>Ответ</summary>

Да, если инвариант пересекает `await`.

</details>

**10. Как синхронизировать процессы?**

<details><summary>Ответ</summary>

Межпроцессными замками, файловыми блокировками или внешней системой (БД).

</details>

## Шпаргалка

| Нужно | Берите |
|---|---|
| защитить данные | `with lock` |
| не больше N | `BoundedSemaphore` |
| дождаться состояния | `Condition.wait_for` |
| сообщить о событии | `Event` |
| передать задания | `Queue(maxsize=…)` |

## Связанные материалы

- [asyncio](../../../python/modules/14-asyncio/overview.ru.md)
- [Квиз](quiz.ru.md) и [упражнения](exercises.ru.md)

## Источники

- [Linux man-pages: futex(2)](https://man7.org/linux/man-pages/man2/futex.2.html)
- [Python: threading — Semaphore objects](https://docs.python.org/3/library/threading.html#semaphore-objects)
- [Python: asyncio — Synchronization Primitives](https://docs.python.org/3/library/asyncio-sync.html)
