---
title: "Квиз: Бэкапы через CronJob"
lang: ru
track: kubernetes
kind: recipe
doc: quiz
slug: cronjob-backup
part: 2
tags: [cronjob,job,backup,postgresql,pg-dump,persistent-volume]
versions: "Kubernetes 1.37, PostgreSQL 17"
status: draft
updated: 2026-12-07
---

# Квиз: Бэкапы через CronJob

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что создаёт CronJob по расписанию?

- A) PVC
- B) Job
- C) Deployment
- D) Service

<details><summary>Ответ</summary>

**B.** Job уже создаёт под.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Как запустить бэкап вручную?

- A) `kubectl exec cronjob`
- B) Нельзя
- C) `kubectl create job --from=cronjob/pg-backup x`
- D) `kubectl run cronjob`

<details><summary>Ответ</summary>

**C.** Берётся `jobTemplate`.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Где хранятся копии в рецепте?

- A) В поде базы
- B) В Secret
- C) В образе
- D) На отдельном PVC

<details><summary>Ответ</summary>

**D.** Под Job временный.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Каким инструментом восстанавливают дамп формата `-Fc`?

- A) `pg_restore`
- B) `psql`
- C) `pg_dump`
- D) `kubectl cp`

<details><summary>Ответ</summary>

**A.** `psql` читает только простой SQL.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что делает `concurrencyPolicy: Forbid`?

- A) Отключает расписание
- B) Пропускает запуск, пока прежний не завершён
- C) Убивает прежний
- D) Запускает параллельно

<details><summary>Ответ</summary>

**B.** Убивает прежний `Replace`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что произойдёт с файлом `.part`, если дамп упал?

- A) Удалится том
- B) CronJob удалится
- C) Он не будет переименован в `.dump`
- D) Станет рабочей копией

<details><summary>Ответ</summary>

**C.** `set -e` прерывает скрипт.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Какой `restartPolicy` запрещён для Job?

- A) `Never`
- B) `OnFailure`
- C) Все разрешены
- D) `Always`

<details><summary>Ответ</summary>

**D.** Job должен завершаться.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что нужно, чтобы узнать об упавшем бэкапе?

- A) Мониторинг Job и `lastSuccessfulTime`
- B) Ничего, CronJob пришлёт письмо
- C) Liveness probe
- D) PDB

<details><summary>Ответ</summary>

**A.** Уведомлений CronJob не шлёт.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Почему задача CronJob должна быть идемпотентной?

- A) Из-за DNS
- B) Запуск может повториться
- C) Так быстрее
- D) Это требует PVC

<details><summary>Ответ</summary>

**B.** Гарантии «ровно один раз» нет.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Что не входит в `pg_dump` одной базы?

- A) Индексы
- B) Данные
- C) Роли кластера
- D) Таблицы

<details><summary>Ответ</summary>

**C.** Для ролей есть `pg_dumpall`.
→ [Экспертная теория](expert.ru.md)

</details>
