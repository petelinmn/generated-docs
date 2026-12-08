---
title: "Квиз: многоядерность и модели памяти"
lang: ru
track: computer-architecture
kind: module
doc: quiz
slug: 08-multicore-and-memory-models
part: 3
tags: [computer-science, computer-architecture, multicore, cache-coherence, memory-model, atomics]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Квиз: многоядерность и модели памяти

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Почему `counter += 1` из двух потоков может дать 1?

- A) из-за переполнения
- B) оба читают старое значение
- C) из-за округления

<details><summary>Ответ</summary>

**B.** Чтение, сложение и запись чередуются. Переполнения и вещественных чисел здесь нет.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что делает запись в протоколе MESI?

- A) инвалидирует чужие копии
- B) обновляет все копии одновременно всегда
- C) очищает весь кеш

<details><summary>Ответ</summary>

**A.** Остальные копии становятся Invalid. MESI не рассылает новые значения и не трогает прочие линии.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что выведет код?

```python
import threading

lock = threading.Lock()
with lock:
    print(lock.locked())
print(lock.locked())
```

<details><summary>Ответ</summary>

```text
True
False
```

Блок `with` освобождает замок на выходе.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Какая атомарная инструкция лежит в основе lock-free структур?

<details><summary>Ответ</summary>

Compare-and-swap (или пара LL/SC).
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Возможен ли результат (0, 0) в тесте «запиши своё, прочитай чужое»?

<details><summary>Ответ</summary>

Да, без барьеров: чтение может обогнать запись.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Найди ошибку: поток A пишет данные и ставит обычный флаг, поток B крутится на флаге

<details><summary>Ответ</summary>

Нет гарантий видимости и порядка. Нужны событие, атомики с release/acquire или блокировка.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Как избежать взаимоблокировки двух замков?

<details><summary>Ответ</summary>

Захватывать всегда в одном порядке.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что такое ABA?

<details><summary>Ответ</summary>

Значение изменилось и вернулось, CAS этого не замечает.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Чем модель x86 строже ARM?

<details><summary>Ответ</summary>

x86 переставляет только чтение раньше предыдущей записи, ARM — гораздо больше пар.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Открытый вопрос

Сервис не ускоряется при добавлении ядер. Где искать?

<details><summary>Ключевые пункты ответа</summary>

- Конкуренция за блокировки.
- Общие счётчики и ложное разделение.
- Последовательные участки (закон Амдала).
- Ограничения памяти и ввода-вывода.
- Профиль ожиданий.

→ [Экспертная теория](expert.ru.md)

</details>
