---
title: "Синхронизация"
lang: ru
track: operating-systems
kind: module
doc: overview
slug: 04-synchronization
part: 1
levels: [1, 2, 3, 4]
tags: [computer-science, operating-systems, mutex, semaphore, condition-variable, producer-consumer]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Синхронизация

🌐 **Русский** · [English](overview.en.md)

## Коротко

Когда потоки работают с общими данными, их нужно согласовывать. Мьютекс пускает в критическую секцию одного, семафор ограничивает число участников, условная переменная позволяет ждать события, барьер — собрать всех. Правильная синхронизация защищает инварианты, а не отдельные строки.

## Ключевые идеи

- Критическая секция защищает инвариант целиком.
- Мьютекс — владение, семафор — счётчик разрешений.
- Условную переменную ждут в цикле `while`.
- Ограниченная очередь даёт обратное давление.
- Блокировки держат как можно меньше.
- Готовые структуры надёжнее самодельных.

## Минимальный пример

```python
import threading

class Account:
    def __init__(self):
        self.balance = 100
        self.lock = threading.Lock()

    def withdraw(self, amount):
        with self.lock:                      # check and update are one critical section
            if self.balance >= amount:
                self.balance -= amount
                return True
            return False

account = Account()
results = []
threads = [threading.Thread(target=lambda: results.append(account.withdraw(30))) for _ in range(10)]
for t in threads: t.start()
for t in threads: t.join()
print(results.count(True), account.balance)
```

```text
3 10
```

## Когда применять, а когда нет

- ✅ Общие изменяемые данные и ограниченные ресурсы.
- ✅ Передача работы между потоками.
- ❌ Если данные можно не разделять — не разделяйте.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | мьютекс и семафор |
| [2. Продвинутая теория](advanced.ru.md) | условные переменные, производитель — потребитель, барьер |
| [3. Экспертная теория](expert.ru.md) | устройство примитивов, подвохи, собеседования |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn operating-systems 04-synchronization level 5` |
| 6. Тесты | ещё не создан — `/learn operating-systems 04-synchronization level 6` |

## Связанные материалы

- Пререквизиты: [02 · Процессы и потоки](../02-processes-and-threads/overview.ru.md)
- Дальше: [05 · Взаимные блокировки](../05-deadlocks/overview.ru.md)
- Аппаратная основа: [модели памяти](../../../computer-architecture/modules/08-multicore-and-memory-models/overview.ru.md)
- Все механизмы синхронизации .NET и их устройство: [C#: справочник механизмов синхронизации](../../../csharp/modules/18b-synchronization-catalog/overview.ru.md)
- [09 · Lock-free структуры (Rust systems)](../../../rust-systems/modules/09-lock-free/overview.ru.md)
