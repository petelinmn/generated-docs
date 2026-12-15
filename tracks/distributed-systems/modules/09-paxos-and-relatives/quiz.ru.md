---
title: "Квиз: paxos и родственные протоколы"
lang: ru
track: distributed-systems
kind: module
doc: quiz
slug: 09-paxos-and-relatives
part: 2
tags: [paxos, multi-paxos, viewstamped-replication, zab, consensus, proposer, acceptor, ballot, flexible-paxos, livelock]
status: draft
updated: 2026-12-15
---

# Квиз: paxos и родственные протоколы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что делает принимающий на `prepare(n)` с большим номером?

- A) принимает значение
- B) игнорирует
- C) обещает не принимать меньшие номера и возвращает принятое
- D) удаляет состояние

<details><summary>Ответ</summary>

**C.** См. [basics](basics.ru.md).
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Когда значение выбрано?

- A) когда его приняло большинство принимающих
- B) когда его предложил первый
- C) когда ответили все
- D) по таймауту

<details><summary>Ответ</summary>

**A.** См. [basics](basics.ru.md).
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что решил второй предлагающий, хотевший `B`?

- A) `B`
- B) `C`
- C) ничего
- D) `A`

<details><summary>Ответ</summary>

**D.** Принял выбранное. См. [basics](basics.ru.md).
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Решение при 2 живых принимающих из 5?

- A) принято
- B) нет
- C) принято позже
- D) зависит от значения

<details><summary>Ответ</summary>

**B.** Нет большинства. См. [basics](basics.ru.md).
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Сколько расписаний из 3000 нарушили безопасность настоящий Paxos?

- A) 3000
- B) 300
- C) 30
- D) 0

<details><summary>Ответ</summary>

**D.** См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Сколько нарушили сломанный Paxos без правила?

- A) 3000
- B) 0
- C) 1500
- D) 10

<details><summary>Ответ</summary>

**A.** См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Что мешает завершению Paxos?

- A) потери диска
- B) большие значения
- C) дуэль предлагающих
- D) ключи

<details><summary>Ответ</summary>

**C.** См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что делает Multi-Paxos экономнее?

- A) нет фаз
- B) лидер выполняет фазу 1 один раз
- C) меньше узлов
- D) без диска

<details><summary>Ответ</summary>

**B.** ⚠️ по литературе. См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Что общего у Paxos, VR, Zab и Raft?

- A) одно название
- B) один автор
- C) язык
- D) безопасность консенсуса при отказах меньшинства

<details><summary>Ответ</summary>

**D.** ⚠️ по литературе. См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 10. 🔴 Что обеспечивает инвариант P2c?

- A) скорость
- B) выбранное значение не меняется
- C) шифрование
- D) порядок сообщений

<details><summary>Ответ</summary>

**B.** ⚠️ по статье. См. [expert](expert.ru.md).
→ [Экспертная](expert.ru.md)

</details>

## 11. 🔴 Что достаточно по Flexible Paxos?

- A) большинство в обеих фазах
- B) все узлы
- C) пересечение кворумов фаз 1 и 2
- D) один узел

<details><summary>Ответ</summary>

**C.** ⚠️ по литературе. См. [expert](expert.ru.md).
→ [Экспертная](expert.ru.md)

</details>

## 12. 🔴 Что нужно сохранять принимающему до ответа?

- A) promised, accepted_n, accepted_v
- B) только значение
- C) ничего
- D) только номер

<details><summary>Ответ</summary>

**A.** ⚠️ по литературе. См. [expert](expert.ru.md).
→ [Экспертная](expert.ru.md)

</details>
