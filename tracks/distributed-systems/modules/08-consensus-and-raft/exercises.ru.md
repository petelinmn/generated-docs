---
title: "Упражнения: консенсус и Raft"
lang: ru
track: distributed-systems
kind: module
doc: exercises
slug: 08-consensus-and-raft
part: 2
tags: [consensus, raft, leader-election, log-replication, flp-impossibility, quorum, term, replicated-state-machine, split-vote]
status: draft
updated: 2026-12-28
---

# Упражнения: консенсус и Raft

🌐 **Русский** · [English](exercises.en.md)

Задачи на проектирование и разбор; ответы — под спойлерами.

## 1. Безопасность голосования

Покажите на трассе, что узел с отставшим журналом не побеждает в выборах: два узла остановлены, лидер записал новые записи, отставший вернулся.

<details><summary>Подсказка</summary>

Сравните `(last_term, last_index)`.

</details>

<details><summary>Решение</summary>

Отставший не получает голосов большинства, пока не догонит журнал; лидером становится узел с полным журналом.

</details>

## 2. Снимки

Спроектируйте снимки: когда журнал длиннее 100, префикс до `commit` заменяется состоянием автомата. Что изменится в `AppendEntries`?

<details><summary>Подсказка</summary>

Ведомый может отстать до начала журнала.

</details>

<details><summary>Решение</summary>

Нужна отдельная передача снимка (`InstallSnapshot`), если `next_index` указывает в отброшенную часть.

</details>

## 3. Чтение через журнал

Объясните, почему чтение линеаризуемо, если лидер дописывает пустую запись и отвечает после её фиксации.

<details><summary>Подсказка</summary>

Низложенный лидер не получит большинства.

</details>

<details><summary>Решение</summary>

Если лидер низложен, запись не зафиксируется — чтение откажет вместо устаревшего ответа.

</details>

## 4. Размер кластера

Сколько узлов нужно, чтобы пережить 3 отказа? Что изменится в задержке записи?

<details><summary>Подсказка</summary>

`2f + 1`.

</details>

<details><summary>Решение</summary>

7 узлов; запись ждёт 4-го по скорости ответа вместо 3-го: задержка растёт с размером большинства.

</details>
