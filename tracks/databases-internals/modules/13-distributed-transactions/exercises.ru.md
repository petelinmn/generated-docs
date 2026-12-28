---
title: "Упражнения: распределённые транзакции"
lang: ru
track: databases-internals
kind: module
doc: exercises
slug: 13-distributed-transactions
part: 3
tags: [distributed-transactions, two-phase-commit, saga, prepared-transactions, outbox-pattern, truetime, commit-wait, calvin, idempotency, atomic-commit]
status: draft
updated: 2026-12-28
---

# Упражнения: распределённые транзакции

🌐 **Русский** · [English](exercises.en.md)

Задачи на проектирование и проверку в СУБД; ответы — под спойлерами.

## 1. Голосование с отказом

В 2PC один участник не отвечает (таймаут). Какое решение принимает координатор и почему?

<details><summary>Подсказка</summary>

Неответ считается голосом «нет».

</details>

<details><summary>Решение</summary>

Координатор по истечении таймаута считает голос «нет»: решение `ABORT`, все участники откатываются. Это безопасно, потому что без единогласия никто не мог зафиксировать.

</details>

## 2. Восстановление координатора

У координатора есть журнал решения. Что он делает после перезапуска, если решение записано, и что — если нет?

<details><summary>Подсказка</summary>

Запишите решение до рассылки.

</details>

<details><summary>Решение</summary>

Нет записи → `ABORTED` разослать всем (presumed abort); запись есть → разослать записанное решение всем участникам в `PREPARED`.

</details>

## 3. Перевод через сагу

Спроектируйте перевод между счетами в двух шардах в виде саги: списание, зачисление, компенсации. Что видят другие между шагами?

<details><summary>Подсказка</summary>

Компенсация списания — зачисление обратно.

</details>

<details><summary>Решение</summary>

Между шагами деньги «в пути»: списаны, но не зачислены; нужен статус «в процессе» или проверка при чтении.

</details>

## 4. Свой `PREPARE`

Повторите эксперимент: подготовьте транзакцию в `psql`, найдите её в `pg_prepared_xacts`, завершите `ROLLBACK PREPARED`. Что нужно для запуска?

<details><summary>Подсказка</summary>

Параметр `max_prepared_transactions` и перезапуск сервера.

</details>

<details><summary>Решение</summary>

Установить `max_prepared_transactions` > 0 и перезапустить; затем `BEGIN; …; PREPARE TRANSACTION 'x'; SELECT * FROM pg_prepared_xacts; ROLLBACK PREPARED 'x';`.

</details>
