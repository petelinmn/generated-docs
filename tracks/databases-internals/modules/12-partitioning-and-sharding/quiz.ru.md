---
title: "Квиз: партиционирование и шардирование"
lang: ru
track: databases-internals
kind: module
doc: quiz
slug: 12-partitioning-and-sharding
part: 3
tags: [partitioning, sharding, partition-pruning, consistent-hashing, hash-partitioning, range-partitioning, shard-key, scatter-gather, postgres-fdw, hotspot]
status: draft
updated: 2026-12-15
---

# Квиз: партиционирование и шардирование

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Сколько партиций прочитал запрос `WHERE ts = '2024-02-10'`?

- A) все четыре
- B) одну
- C) две
- D) ни одной

<details><summary>Ответ</summary>

**B.** Отсечение партиций по ключу. См. [basics](basics.ru.md).
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Почему `PRIMARY KEY (id)` на таблице, разбитой по `ts`, отклонён?

- A) `id` слишком длинный
- B) партиций слишком много
- C) нужен индекс
- D) ключ обязан включать столбец разбиения

<details><summary>Ответ</summary>

**D.** Уникальность проверяется внутри партиции. См. [basics](basics.ru.md).
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Куда попала строка с датой 2030 года?

- A) в `events_default`
- B) потерялась
- C) в последнюю партицию
- D) в `events_2024_03`

<details><summary>Ответ</summary>

**A.** Партиция по умолчанию принимает строки вне диапазонов. См. [basics](basics.ru.md).
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Как равномерно хеш-партиционирование раскидало 40 000 строк по 4 партициям?

- A) все в одну
- B) 3:1
- C) от 9868 до 10067 строк на партицию
- D) строго по 10 000

<details><summary>Ответ</summary>

**C.** Хеш выравнивает нагрузку, но не идеально. См. [basics](basics.ru.md).
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Что произошло с 10 000 новых записей при диапазонном шардировании?

- A) разошлись поровну
- B) ушли в два шарда
- C) все попали в один шард
- D) потерялись

<details><summary>Ответ</summary>

**C.** Горячая точка. См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Сколько ключей переезжает при `mod N`, если узлов стало 5 вместо 4?

- A) ≈ 80%
- B) ≈ 20%
- C) ≈ 5%
- D) 0

<details><summary>Ответ</summary>

**A.** 79,7% против 19,4% у кольца. См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Зачем виртуальные узлы на кольце?

- A) ускорить сеть
- B) сжать данные
- C) шифровать ключи
- D) выровнять нагрузку между узлами

<details><summary>Ответ</summary>

**D.** Перекос падает с 4,40 до 1,05. См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Сколько шардов затронул запрос `WHERE name = 'user42'`, если ключ шардирования `id`?

- A) один
- B) все (`Append` по обоим)
- C) ни одного
- D) половину

<details><summary>Ответ</summary>

**B.** Без ключа шардирования — scatter–gather. См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Сколько строк получил координатор в scatter–gather топ‑5 из 10 000?

- A) 10 000
- B) 5
- C) 20
- D) 1000

<details><summary>Ответ</summary>

**C.** 4 шарда × 5 лучших. См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 10. 🔴 Что такое рандеву-хеширование?

- A) хеш с солью
- B) хеш для паролей
- C) хеш по времени
- D) ключ принадлежит узлу с наибольшим `hash(key, node)`

<details><summary>Ответ</summary>

**D.** Альтернатива кольцу. ⚠️ по литературе. См. [expert](expert.ru.md).
→ [Экспертная](expert.ru.md)

</details>

## 11. 🔴 Чем плох локальный вторичный индекс при шардировании?

- A) поиск по нему идёт по всем шардам
- B) его нельзя обновлять
- C) он занимает слишком много места
- D) он не поддерживает уникальность

<details><summary>Ответ</summary>

**A.** Это scatter–gather. См. [expert](expert.ru.md).
→ [Экспертная](expert.ru.md)

</details>

## 12. 🔴 Как справляются с горячим ключом при хешировании?

- A) ничего не делают
- B) увеличивают `N`
- C) соль в ключе, кеширование, разделение ключа
- D) отключают шардирование

<details><summary>Ответ</summary>

**C.** Хеш не спасает от одного популярного ключа. ⚠️ по литературе. См. [expert](expert.ru.md).
→ [Экспертная](expert.ru.md)

</details>
