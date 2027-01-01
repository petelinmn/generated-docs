---
title: "Квиз: 10 · Инструменты диагностики"
lang: ru
track: dotnet-internals
kind: module
doc: quiz
slug: 10-diagnostics-tools
part: 3
tags: [dotnet, clr, diagnostics, eventpipe, dotnet-trace, dotnet-counters, dotnet-dump]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# Квиз: 10 · Инструменты диагностики

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 С чего начать, если сервис стал медленным?

- A) с дампа
- B) со счётчиков
- C) с перезапуска
- D) с переписывания кода

<details>
<summary>Ответ</summary>


**B.** Они дешёвы и подсказывают следующий шаг. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Какой инструмент покажет, в каком методе процессор проводит время?

- A) `dotnet-gcdump`
- B) `dotnet-trace`
- C) `dotnet-dump`
- D) `dotnet build`

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 `cpu.time` = 2.0 на сервере с 8 ядрами. Сколько занято?

<details>
<summary>Ответ</summary>


Два ядра из восьми: счётчик показывает секунды процессора за секунду. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Какой инструмент останавливает процесс на секунды?

- A) `dotnet-counters`
- B) `dotnet-trace`
- C) `dotnet-dump`
- D) никакой

<details>
<summary>Ответ</summary>


**C.** → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Первая строка `topN` — `WaitHandle.WaitFor…`, 50%. Это виновник?

<details>
<summary>Ответ</summary>


Нет: это спящий поток. Ищут первый метод, который работает. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Потоков мало, процессор свободен, запросы не заканчиваются. Какая команда дампа поможет?

- A) `dumpheap -stat`
- B) `dumpasync`
- C) `eeheap`
- D) `pe`

<details>
<summary>Ответ</summary>


**B.** Ждущие async-методы потоков не занимают. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Что дороже, когда никто не слушает: `EventSource` или запись в журнал?

<details>
<summary>Ответ</summary>


Запись в журнал. Выключенный `EventSource` — одна проверка. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Почему номер покупателя нельзя делать меткой метрики?

<details>
<summary>Ответ</summary>


Для каждого значения хранится отдельный ряд; миллионы рядов перегрузят систему. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🟡 Что такое `GCAllocationTick`?

- A) каждое выделение
- B) образец примерно раз в 100 КБ
- C) начало сборки
- D) ошибка

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 10. 🔴 `dotnet-counters ps` на ноде не видит процесс в контейнере. Почему?

<details>
<summary>Ответ</summary>


Сокет диагностики лежит в `/tmp` контейнера, и пространство процессов другое. → [Экспертная теория](expert.ru.md)


</details>

## 11. 🔴 Зачем закрывать порт диагностики в чужой среде?

- A) ради скорости
- B) через него можно получить память процесса
- C) он занимает порт TCP
- D) он мешает сборщику

<details>
<summary>Ответ</summary>


**B.** → [Экспертная теория](expert.ru.md)


</details>

## 12. 🔴 Трасса показывает метод `Encrypt` из родной библиотеки как одну строку. Чем смотреть внутрь?

<details>
<summary>Ответ</summary>


`perf` или `dotnet-trace collect-linux` в Linux, PerfView или WPR в Windows. → [Экспертная теория](expert.ru.md)


</details>
