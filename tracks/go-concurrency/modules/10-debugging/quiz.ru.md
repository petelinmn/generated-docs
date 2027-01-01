---
title: "Квиз: 10 · Отладка"
lang: ru
track: go-concurrency
kind: module
doc: quiz
slug: 10-debugging
part: 3
tags: [go, debugging, pprof, deadlock, execution-trace]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# Квиз: 10 · Отладка

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Сервис завис. Что сделать до перезапуска?

- A) очистить журнал
- B) снять стеки всех горутин
- C) увеличить память
- D) ничего

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Две горутины ждут мьютексы друг друга, остальные работают. Что сделает Go?

- A) напечатает `all goroutines are asleep`
- B) ничего
- C) освободит мьютекс
- D) вызовет панику

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Что находит профиль `goroutineleak`?

- A) медленные функции
- B) горутины, ожидающие то, до чего никто не доберётся
- C) гонки данных
- D) утечки файлов

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Где открывать `/debug/pprof`?

- A) на публичном адресе
- B) только локально или во внутренней сети
- C) нигде
- D) на порту 80

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Зачем два снимка стеков с интервалом?

<details>
<summary>Ответ</summary>


Видно, какие горутины не сдвинулись: занятые сменят место, застрявшие — нет. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Процессор простаивает, ответы медленные. Какой профиль?

- A) CPU
- B) `block` и `mutex`
- C) `heap`
- D) `allocs`

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 На кого указывает профиль `mutex`?

- A) на ждавшего
- B) на державшего блокировку
- C) на создавшего мьютекс
- D) на сборщик мусора

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Задержка случается раз в час. Чем записать её?

- A) непрерывной трассировкой
- B) `FlightRecorder`
- C) профилем памяти
- D) `println`

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🟡 Для чего метки `pprof.Do`?

<details>
<summary>Ответ</summary>


Связать горутины и расход процессора с запросом или клиентом. → [Продвинутая теория](advanced.ru.md)


</details>

## 10. 🔴 `[chan receive (nil chan)]` означает…

- A) канал закрыт
- B) ожидание навсегда
- C) канал пуст
- D) буфер полон

<details>
<summary>Ответ</summary>


**B.** → [Экспертная теория](expert.ru.md)


</details>

## 11. 🔴 Утечка есть, а `goroutineleak` пуст. Почему?

<details>
<summary>Ответ</summary>


Канал достижим, например из глобальной переменной, или горутина спит либо ждёт сеть. → [Экспертная теория](expert.ru.md)


</details>

## 12. 🔴 Можно ли по стекам узнать владельца мьютекса?

<details>
<summary>Ответ</summary>


Прямо — нет. Ищут горутину, чей стек проходит через код под этой блокировкой. → [Экспертная теория](expert.ru.md)


</details>
