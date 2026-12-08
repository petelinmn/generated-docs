---
title: "Виртуальная память и ввод-вывод: экспертная теория"
lang: ru
track: computer-architecture
kind: module
doc: expert
slug: 07-virtual-memory
part: 2
tags: [computer-science, computer-architecture, virtual-memory, page-table, tlb, interrupts, dma]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Виртуальная память и ввод-вывод: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

**Прерывания.** Устройство сигнализирует, процессор между инструкциями сохраняет состояние и вызывает обработчик из таблицы векторов. Таймерное прерывание позволяет ОС отбирать процессор.

```python
pending, log = [], []

def device_finishes(name):
    pending.append(name)                    # raises an interrupt line

def cpu_step(instruction):
    log.append(instruction)
    while pending:                          # checked between instructions
        log.append(f"irq:{pending.pop(0)}")

cpu_step("a")
device_finishes("disk")
cpu_step("b")
cpu_step("c")
print(log)
```

```text
['a', 'b', 'irq:disk', 'c']
```

**DMA.** Контроллер переносит блоки между устройством и памятью сам; IOMMU переводит адреса устройств и ограничивает их доступ.

**Copy-on-write.** При `fork` копируются только таблицы, физические страницы общие до первой записи.

```python
class Space:
    def __init__(self, pages):
        self.pages = pages                       # page -> [content, reference count]

    def fork(self):
        for frame in self.pages.values():
            frame[1] += 1
        return Space(dict(self.pages))            # share frames, copy only the table

    def write(self, n, value):
        frame = self.pages[n]
        if frame[1] > 1:                          # copy on first write
            frame[1] -= 1
            frame = self.pages[n] = [frame[0], 1]
        frame[0] = value

parent = Space({0: ["A", 1], 1: ["B", 1]})
child = parent.fork()
child.write(0, "Z")
print(parent.pages[0][0], child.pages[0][0], parent.pages[1] is child.pages[1])
```

```text
A Z True
```

## Справочник

| Бит записи таблицы страниц | Смысл |
|---|---|
| present | страница в памяти |
| writable | разрешена запись |
| user | доступна из режима пользователя |
| accessed | к странице обращались |
| dirty | страницу изменяли |
| no-execute | запрещено исполнение |

| Способ ввода-вывода | Кто переносит данные | Как узнают о готовности |
|---|---|---|
| опрос | процессор | проверяет в цикле |
| прерывания | процессор | устройство сообщает |
| DMA | контроллер | прерывание по окончании |

Страницы x86-64: 4 КиБ, 2 МиБ, 1 ГиБ. 5-уровневые таблицы расширяют виртуальный адрес до 57 бит. На части ARM64-систем базовая страница 16 или 64 КиБ.

## Подвохи

### Устаревшая запись TLB

```python
page_table, tlb = {1: 10}, {}

def lookup(page):
    if page not in tlb:
        tlb[page] = page_table[page]
    return tlb[page]

print(lookup(1))
page_table[1] = 99
print(lookup(1))                 # still the old frame
tlb.pop(1)                        # TLB invalidation
print(lookup(1))
```

```text
10
10
99
```

ОС обязана инвалидировать TLB, в том числе на других ядрах (TLB shootdown), и это дорого.

### Выделено — ещё не занято

```python
import mmap

big = mmap.mmap(-1, 64 * 1024 * 1024)      # reserve 64 MiB of anonymous memory
big[0] = 1                                 # only touched pages need physical frames
print(len(big), big[0], big[10_000_000])
big.close()
```

```text
67108864 1 0
```

### Опрос не всегда плох

```python
def polling(ready_after):
    checks = 0
    while checks < ready_after:          # the CPU does nothing else meanwhile
        checks += 1
    return checks

print(polling(1_000_000))
```

```text
1000000
```

Для очень быстрых устройств опрос дешевле прерываний — так делают высокопроизводительные сетевые стеки.

### `fork` и сборщик мусора

Любая запись в заголовки объектов (счётчики ссылок, пометки GC) копирует страницу, и «общая» память быстро перестаёт быть общей.

## Компромиссы и альтернативы

- **Размер страницы:** большие снижают промахи TLB, но увеличивают потери и время обнуления.
- **Прерывания или опрос:** первые экономят CPU, второй — задержку.
- **Swap:** спасает от нехватки памяти ценой непредсказуемых задержек.

## Вопросы с собеседований

**1. Что делает MMU?**

<details><summary>Ответ</summary>

Переводит виртуальные адреса и проверяет права.

</details>

**2. Почему таблицы многоуровневые?**

<details><summary>Ответ</summary>

Плоская таблица для всего пространства была бы огромной.

</details>

**3. Что такое TLB?**

<details><summary>Ответ</summary>

Кеш переводов адресов.

</details>

**4. Виды page fault?**

<details><summary>Ответ</summary>

Мелкий (страница уже в памяти или новая), крупный (нужно чтение с диска), недопустимый доступ.

</details>

**5. Что такое segmentation fault?**

<details><summary>Ответ</summary>

Обращение к адресу без отображения или с нарушением прав.

</details>

**6. Как работает copy-on-write?**

<details><summary>Ответ</summary>

Страницы общие и защищены от записи; запись вызывает копию.

</details>

**7. Зачем DMA?**

<details><summary>Ответ</summary>

Освободить процессор от копирования.

</details>

**8. Что такое thrashing?**

<details><summary>Ответ</summary>

Система тратит время на подкачку вместо работы.

</details>

**9. Что делает таймерное прерывание?**

<details><summary>Ответ</summary>

Возвращает управление ОС для планирования.

</details>

**10. Почему переключение процессов дороже переключения потоков?**

<details><summary>Ответ</summary>

Меняется адресное пространство, и страдают TLB и кеши.

</details>

## Шпаргалка

| Понятие | Кратко |
|---|---|
| page / frame | виртуальная / физическая |
| PTE | запись таблицы страниц |
| TLB | кеш PTE |
| IRQ | запрос прерывания |
| DMA | перенос без CPU |

## Связанные материалы

- [Асинхронный ввод-вывод в Python](../../../python/modules/14-asyncio/overview.ru.md)
- [Конвейер](../06-pipelining/overview.ru.md)
- [Квиз](quiz.ru.md) и [упражнения](exercises.ru.md)

## Источники

- [Linux kernel: Memory management concepts](https://docs.kernel.org/admin-guide/mm/concepts.html)
- [Linux kernel: Dynamic DMA mapping Guide](https://docs.kernel.org/core-api/dma-api-howto.html)
- [Linux man-pages: fork(2)](https://man7.org/linux/man-pages/man2/fork.2.html)
