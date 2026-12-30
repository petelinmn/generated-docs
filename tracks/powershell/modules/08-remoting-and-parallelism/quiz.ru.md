---
title: "Квиз: Удалённое управление и параллельность"
lang: ru
track: powershell
kind: module
doc: quiz
slug: 08-remoting-and-parallelism
part: 3
tags: [powershell, remoting, parallel, jobs, ssh]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Квиз: Удалённое управление и параллельность

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Сколько примерно заняли три паузы параллельно?

<details><summary>Ответ</summary>

1 с.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что вывелось без `$using:`?

<details><summary>Ответ</summary>

Пустые скобки.

</details>

## 3. 🟢 Чем получить результат задания?

<details><summary>Ответ</summary>

`Receive-Job`.

</details>

## 4. 🟢 Что такое splatting?

<details><summary>Ответ</summary>

Параметры таблицей.

</details>

## 5. 🟡 Сколько элементов в словаре?

<details><summary>Ответ</summary>

50.

</details>

## 6. 🟡 Почему результаты сортировали?

<details><summary>Ответ</summary>

Порядок не гарантирован.

</details>

## 7. 🟡 Какой коллекцией делиться?

<details><summary>Ответ</summary>

Потокобезопасной.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Найдите ошибку: `$result +=` внутри `-Parallel`

<details><summary>Ответ</summary>

Переменная другого runspace.

</details>

## 9. 🔴 Почему у удалённого объекта нет методов?

<details><summary>Ответ</summary>

Десериализация.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Спроектируйте опрос 200 серверов

<details><summary>Ответ</summary>

Ограничение, тайм-аут, ошибки объектами, отчёт.

</details>
