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
updated: 2026-12-15
---

# Упражнения: распределённые транзакции

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Голосование с отказом

Добавьте в модель 2PC участника, который не отвечает (таймаут), и покажите, что решение — «отменить».

<details><summary>Подсказка</summary>

Неответ считается голосом «нет».

</details>

<details><summary>Решение</summary>

`prepare()` у такого участника бросает `TimeoutError`; координатор перехватывает исключение и считает голос «нет» — решение `ABORTED`, все участники откатываются.

</details>

## 2. Восстановление координатора

Добавьте координатору журнал решения. Покажите, как после перезапуска он завершает транзакцию, если решение записано, и отменяет, если нет.

<details><summary>Подсказка</summary>

Запишите решение до рассылки.

</details>

<details><summary>Решение</summary>

Нет записи → `ABORTED` разослать всем (presumed abort); запись есть → разослать записанное решение всем участникам в `PREPARED`.

</details>

## 3. Перевод через сагу

Реализуйте перевод между счетами в двух шардах в виде саги: списание, зачисление, компенсации. Что видят другие между шагами?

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
