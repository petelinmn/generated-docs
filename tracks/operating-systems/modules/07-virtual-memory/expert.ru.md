---
title: "Виртуальная память: экспертная теория"
lang: ru
track: operating-systems
kind: module
doc: expert
slug: 07-virtual-memory
part: 2
tags: [computer-science, operating-systems, virtual-memory, page-replacement, thrashing, copy-on-write, mmap]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Виртуальная память: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

**Linux** держит анонимные и файловые страницы, вытесняя их приближениями LRU (в новых ядрах — многопоколенный LRU). Чистые файловые страницы можно просто выбросить, анонимные — только в swap.

**`mmap`** отображает файл или анонимную память: общие отображения видны всем, приватные копируются при записи.

```python
import mmap, os, tempfile

fd, path = tempfile.mkstemp()
os.write(fd, b"abcdef")
shared = mmap.mmap(fd, 0, access=mmap.ACCESS_WRITE)
private = mmap.mmap(fd, 0, access=mmap.ACCESS_COPY)      # copy-on-write view
private[0:1] = b"Z"
shared[1:2] = b"Y"
shared.flush()
print(private[:2], shared[:2])
shared.close(); private.close(); os.close(fd)
with open(path, "rb") as f:
    print(f.read())
os.remove(path)
```

```text
b'Zb' b'aY'
b'aYcdef'
```

**OOM killer** выбирает жертву по оценке, учитывающей занимаемую память и настройку `oom_score_adj`.

## Справочник

| Политика | Идея | Особенность |
|---|---|---|
| оптимальная | самая дальняя в будущем | недостижима, эталон |
| FIFO | самая старая | аномалия Белади |
| LRU | давно не используемая | дорога точная реализация |
| clock | бит обращения | приближение LRU |
| aging | сдвиговые счётчики | приближение с историей |
| LFU | реже всего | «залипание» старых популярных |

| Вид page fault | Что нужно |
|---|---|
| minor | только настроить отображение |
| major | читать с накопителя |
| invalid | сигнал процессу |

## Подвохи

### Сканирование вымывает кеш

```python
def hits(refs, frames):
    memory, count = [], 0
    for p in refs:
        if p in memory:
            count += 1
            memory.remove(p)
        elif len(memory) == frames:
            memory.pop(0)
        memory.append(p)
    return count

hot = [1, 2, 3] * 5
scan = list(range(100, 110))
print(hits(hot + hot, 4), hits(hot + scan + hot, 4))
```

```text
27 24
```

Один большой проход вытесняет горячие страницы — поэтому реальные системы отличают однократные обращения от повторных.

### Первое касание стоит промаха

```python
def first_touch_faults(size_pages, stride):
    return len({i for i in range(0, size_pages, stride)})

print(first_touch_faults(1000, 1), first_touch_faults(1000, 10))
```

```text
1000 100
```

В задержко-чувствительных программах память прогревают заранее.

### Ошибка ввода-вывода через `mmap`

Ошибка чтения отображённого файла приходит не исключением из `read`, а сигналом (SIGBUS) в момент обращения к памяти.

### Лимит cgroup и кеш страниц

Файловый кеш контейнера учитывается в его памяти; метрики «использовано» могут пугать, хотя часть легко освобождается.

## Компромиссы и альтернативы

- **Swap включён или нет:** запас против непредсказуемых задержек.
- **`mmap` или `read`:** меньше копирований против менее явных ошибок и промахов.
- **Overcommit:** экономит память, но откладывает отказ до худшего момента.

## Вопросы с собеседований

**1. Что такое demand paging?**

<details><summary>Ответ</summary>

Загрузка страницы при первом обращении.

</details>

**2. Почему оптимальная политика недостижима?**

<details><summary>Ответ</summary>

Нужно знать будущее.

</details>

**3. Как работает clock?**

<details><summary>Ответ</summary>

Стрелка сбрасывает бит обращения и выбирает страницу с нулевым.

</details>

**4. Что такое рабочий набор?**

<details><summary>Ответ</summary>

Страницы, использованные за недавнее окно.

</details>

**5. Как лечить thrashing?**

<details><summary>Ответ</summary>

Меньше одновременных процессов или больше памяти.

</details>

**6. Что такое аномалия Белади?**

<details><summary>Ответ</summary>

Рост промахов при увеличении памяти у FIFO.

</details>

**7. Какие страницы можно выбросить без записи?**

<details><summary>Ответ</summary>

Чистые, копия которых есть в файле.

</details>

**8. Что даёт copy-on-write?**

<details><summary>Ответ</summary>

Быстрый `fork` и экономию памяти.

</details>

**9. Что такое OOM killer?**

<details><summary>Ответ</summary>

Принудительное завершение процесса при исчерпании памяти.

</details>

**10. Как увидеть давление на память в Linux?**

<details><summary>Ответ</summary>

PSI в `/proc/pressure/memory`, `vmstat`.

</details>

## Шпаргалка

| Признак | Вывод |
|---|---|
| растут major faults | не хватает памяти |
| высокий swap in/out | thrashing близко |
| процесс исчез | проверить OOM в `dmesg` |

## Связанные материалы

- [Лимиты памяти в Kubernetes](../../../kubernetes/overview.ru.md)
- [Квиз](quiz.ru.md) и [упражнения](exercises.ru.md)

## Источники

- [Linux man-pages: mmap(2)](https://man7.org/linux/man-pages/man2/mmap.2.html)
- [Linux man-pages: proc_pid_oom_score_adj(5)](https://man7.org/linux/man-pages/man5/proc_pid_oom_score_adj.5.html)
- [Python: mmap](https://docs.python.org/3/library/mmap.html)
