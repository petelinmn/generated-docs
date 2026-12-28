---
title: "Упражнения: mVCC"
lang: ru
track: databases-internals
kind: module
doc: exercises
slug: 07-mvcc
part: 2
tags: [mvcc, row-versions, snapshot, vacuum, dead-tuples, hot-update, bloat, xid-wraparound, visibility]
status: draft
updated: 2026-12-28
---

# Упражнения: mVCC

🌐 **Русский** · [English](exercises.en.md)

Задачи на разбор и проверку в СУБД; ответы — под спойлерами.

## 1. Отменённая транзакция

Транзакция записала значение и отменилась. Почему по правилам видимости эту версию никто не увидит и когда её уберёт очистка?

<details><summary>Подсказка</summary>

Видимость создателя проверяется по множеству зафиксированных транзакций.

</details>

<details><summary>Решение</summary>

Отменённая транзакция никогда не попадает в множество зафиксированных, поэтому её нет ни в одном снимке и версия невидима. Такую версию очистка считает мёртвой сразу, не дожидаясь старых читателей.

</details>

## 2. Раздувание и размер

Создайте таблицу на 10 000 строк, обновите все строки дважды и сравните размер до и после `VACUUM` и `VACUUM FULL` (`pg_relation_size`).

<details><summary>Подсказка</summary>

Размер после `VACUUM` останется большим.

</details>

<details><summary>Решение</summary>

После `VACUUM` размер сохранится (место переиспользуется), после `VACUUM FULL` вернётся к исходному; число мёртвых версий покажет `pgstattuple`.

</details>

## 3. Горизонт очистки

Откройте в одном сеансе транзакцию `REPEATABLE READ`, в другом обновите таблицу и выполните `VACUUM`. Что с мёртвыми версиями? Что изменится после `COMMIT`?

<details><summary>Подсказка</summary>

Сколько мёртвых версий покажет `pgstattuple`?

</details>

<details><summary>Решение</summary>

Все мёртвые версии остаются, пока открыта транзакция; после `COMMIT` повторный `VACUUM` убирает их.

</details>

## 4. HOT или нет

Создайте две таблицы, в одной проиндексируйте обновляемый столбец. Сравните `n_tup_hot_upd` в `pg_stat_user_tables`. Как повлияет `fillfactor = 100`?

<details><summary>Подсказка</summary>

Для обновления статистики вызовите `pg_stat_force_next_flush()`.

</details>

<details><summary>Решение</summary>

Неиндексированный столбец даёт HOT, индексированный — нет; при `fillfactor = 100` на странице нет места, и HOT-обновлений станет меньше.

</details>
