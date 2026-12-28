---
title: "Упражнения: транзакции и ACID"
lang: ru
track: databases-internals
kind: module
doc: exercises
slug: 06-transactions-and-acid
part: 2
tags: [transactions, acid, atomicity, isolation, serializability, snapshot-isolation, write-skew, savepoint, isolation-levels]
status: draft
updated: 2026-12-28
---

# Упражнения: транзакции и ACID

🌐 **Русский** · [English](exercises.en.md)

Задачи на разбор и проверку в СУБД; ответы — под спойлерами.

## 1. Свой перекос записи

Опишите расписание перекоса записи для инварианта «хотя бы один дежурный врач». Докажите по графу предшествования, что оно не сериализуемо.

<details><summary>Подсказка</summary>

Обе транзакции читают обоих врачей, затем каждая снимает дежурство со своего.

</details>

<details><summary>Решение</summary>

Расписание `r1(a) r1(b) r2(a) r2(b) w1(a) w2(b)` даёт цикл: `T1` читает `b`, который пишет `T2` (`T1→T2`), и наоборот.

</details>

## 2. Откат части работы

Напишите транзакцию, которая вставляет три строки, причём вставка второй должна быть откатываема без потери первой и третьей.

<details><summary>Подсказка</summary>

Нужны `SAVEPOINT` и `ROLLBACK TO`.

</details>

<details><summary>Решение</summary>

`BEGIN; INSERT …1; SAVEPOINT s; INSERT …2; ROLLBACK TO s; INSERT …3; COMMIT;` — после `ROLLBACK TO` транзакция продолжается.

</details>

## 3. Неповторяемое чтение

Воспроизведите в двух сеансах PostgreSQL неповторяемое чтение на `READ COMMITTED` и покажите, что на `REPEATABLE READ` его нет.

<details><summary>Подсказка</summary>

S1 дважды читает строку; между чтениями S2 обновляет и фиксирует.

</details>

<details><summary>Решение</summary>

На `READ COMMITTED` второе чтение S1 покажет новое значение (новый снимок на каждую команду), на `REPEATABLE READ` — старое (один снимок).

</details>

## 4. Повтор транзакции

Спроектируйте паузу между попытками повтора транзакции: экспоненциальную, со случайным разбросом. Объясните, зачем нужен разброс.

<details><summary>Подсказка</summary>

Задержка `base · 2^attempt` плюс случайная добавка.

</details>

<details><summary>Решение</summary>

Задержка с разбросом не даёт конфликтующим транзакциям повторяться синхронно и снова сталкиваться.

</details>
