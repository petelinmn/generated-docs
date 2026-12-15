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
updated: 2026-12-15
---

# Упражнения: транзакции и ACID

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Свой перекос записи

Опишите расписание перекоса записи для инварианта «хотя бы один дежурный врач». Проверьте функцией `check` из модуля.

<details><summary>Подсказка</summary>

Обе транзакции читают обоих врачей, затем каждая снимает дежурство со своего.

</details>

<details><summary>Решение</summary>

`[("T1","r","a"),("T1","r","b"),("T2","r","a"),("T2","r","b"),("T1","w","a"),("T2","w","b")]` → цикл: `T1` читает `b`, который пишет `T2` (`T1→T2`), и наоборот.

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

Допишите `run_in_tx` из модуля так, чтобы между попытками была экспоненциальная пауза со случайным разбросом, и объясните, зачем он нужен.

<details><summary>Подсказка</summary>

Задержка `base * 2**attempt` плюс случайная добавка.

</details>

<details><summary>Решение</summary>

Задержка с разбросом не даёт конфликтующим транзакциям повторяться синхронно и снова сталкиваться.

</details>
