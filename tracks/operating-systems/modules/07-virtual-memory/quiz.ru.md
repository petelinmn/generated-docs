---
title: "Квиз: виртуальная память"
lang: ru
track: operating-systems
kind: module
doc: quiz
slug: 07-virtual-memory
part: 2
tags: [computer-science, operating-systems, virtual-memory, page-replacement, thrashing, copy-on-write, mmap]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Квиз: виртуальная память

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Какая политика даёт минимум промахов?

- A) FIFO
- B) LRU
- C) optimal

<details><summary>Ответ</summary>

**C.** Она знает будущее. LRU и FIFO судят по прошлому.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что такое thrashing?

- A) частое переключение потоков
- B) постоянная подкачка из-за нехватки фреймов
- C) фрагментация диска

<details><summary>Ответ</summary>

**B.** Рабочие наборы не помещаются. A и C — другие явления.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что выведет код?

```python
print(len(set([1, 2, 1, 3][-3:])))
```

<details><summary>Ответ</summary>

```text
3
```

В окне из трёх обращений три разные страницы.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что делает бит обращения в алгоритме clock?

<details><summary>Ответ</summary>

Даёт странице второй шанс.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Зачем различать грязные страницы?

<details><summary>Ответ</summary>

Только их нужно записать перед повторным использованием фрейма.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Найди ошибку: «свободной памяти мало, значит проблема»

<details><summary>Ответ</summary>

Linux отдаёт свободную память под кеш; смотреть на доступную и на давление.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что произойдёт с записью в приватное отображение файла?

<details><summary>Ответ</summary>

Изменится копия страницы в процессе, файл не изменится.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Почему большое сканирование вредит LRU-кешу?

<details><summary>Ответ</summary>

Разовые страницы вытесняют часто используемые.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Чем minor fault отличается от major?

<details><summary>Ответ</summary>

Не требует чтения с накопителя.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Открытый вопрос

Нужно обработать файл 50 ГБ на машине с 8 ГБ ОЗУ. Как?

<details><summary>Ключевые пункты ответа</summary>

- Читать потоково блоками.
- Или `mmap` с последовательным доступом.
- Внешняя сортировка при необходимости.
- Не накапливать результаты в памяти.
- Измерять faults и RSS.

→ [Экспертная теория](expert.ru.md)

</details>
