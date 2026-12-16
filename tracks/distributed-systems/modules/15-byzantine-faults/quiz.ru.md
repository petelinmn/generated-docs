---
title: "Квиз: византийские сбои"
lang: ru
track: distributed-systems
kind: module
doc: quiz
slug: 15-byzantine-faults
part: 3
tags: [byzantine-faults, bft, pbft, quorum, consensus, blockchain, proof-of-work, message-authentication]
status: draft
updated: 2026-12-16
---

# Квиз: византийские сбои

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Чем византийский узел отличается от упавшего?

- A) медленнее отвечает
- B) теряет диск
- C) может слать ложные и разные сообщения
- D) всегда молчит

<details><summary>Ответ</summary>

**C.** Молчание и потеря диска — частные случаи более слабых моделей.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Сколько узлов нужно для одного византийского?

- A) 3
- B) 2
- C) 5
- D) 4

<details><summary>Ответ</summary>

**D.** `3f+1`; с тремя честные расходятся.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что случилось с тремя генералами?

- A) честные приняли разные решения
- B) все приняли attack
- C) никто не ответил
- D) предатель был исключён

<details><summary>Ответ</summary>

**A.** Предатель сказал каждому своё.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что защищает от подделки чужих сообщений?

- A) случайный лидер
- B) подписи или MAC
- C) больший таймаут
- D) сортировка

<details><summary>Ответ</summary>

**B.** Нужна криптографическая аутентификация.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Назовите порядок фаз PBFT.

- A) vote, decide, ack
- B) commit, prepare, reply
- C) pre-prepare, prepare, commit
- D) prepare, accept, learn

<details><summary>Ответ</summary>

**C.** Второй вариант напоминает Paxos.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Что в модели сделал расколовший лидер?

- A) все приняли x
- B) все приняли разное
- C) сеть разорвалась
- D) никто не принял решение

<details><summary>Ответ</summary>

**D.** Безопасность сохранена ценой прогресса.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Что произошло при кворуме `f+1`?

- A) честные реплики решили разное
- B) ничего не изменилось
- C) прогресс остановился
- D) лидер сменился

<details><summary>Ответ</summary>

**A.** `x, x, y`.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Сложность обмена в классическом PBFT?

- A) `O(log n)`
- B) `O(n²)`
- C) `O(1)`
- D) `O(n)`

<details><summary>Ответ</summary>

**B.** Фазы «все всем».
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Зачем клиенту `f+1` одинаковых ответов?

- A) чтобы сменить лидера
- B) чтобы сжать данные
- C) хотя бы один из них от честного
- D) чтобы набрать кворум записи

<details><summary>Ответ</summary>

**C.** Из `f+1` ответов не все могут быть ложными.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Зачем в открытой сети proof of work или stake?

- A) чтобы шифровать блоки
- B) чтобы убрать репликацию
- C) чтобы синхронизировать часы
- D) чтобы нельзя было бесплатно наделать голосов

<details><summary>Ответ</summary>

**D.** Защита от Sybil-атаки.
→ [Экспертная](expert.ru.md)

</details>
