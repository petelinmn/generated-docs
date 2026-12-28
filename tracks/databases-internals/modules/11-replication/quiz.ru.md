---
title: "Квиз: репликация"
lang: ru
track: databases-internals
kind: module
doc: quiz
slug: 11-replication
part: 3
tags: [replication, streaming-replication, logical-replication, replication-lag, failover, synchronous-replication, replication-slot, read-your-writes, wal-shipping, logical-decoding]
status: draft
updated: 2026-12-28
---

# Квиз: репликация

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что происходит при записи на реплику PostgreSQL?

- A) запись выполняется и реплицируется назад
- B) запись выполняется только локально
- C) ошибка `cannot execute INSERT in a read-only transaction`
- D) запись ставится в очередь

<details><summary>Ответ</summary>

**C.** Реплика применяет журнал и доступна только для чтения. См. [basics](basics.ru.md).
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Почему реплика показала 1 строку при паузе применения, когда на ведущем 2?

- A) журнал получен, но не применён
- B) запись потеряна
- C) реплика сломана
- D) ведущий не записал

<details><summary>Ответ</summary>

**A.** `replay_is_behind = t`. См. [basics](basics.ru.md).
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что сделал `INSERT` при `synchronous_commit = remote_apply` и паузе применения?

- A) вернулся сразу
- B) завершился ошибкой
- C) потерял запись
- D) ждал, пока реплика возобновит применение

<details><summary>Ответ</summary>

**D.** `P is waiting`, коммит подтверждён после возобновления. См. [basics](basics.ru.md).
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что показывает имя файла журнала `00000002…` после повышения?

- A) номер реплики
- B) вторую линию времени
- C) размер журнала
- D) версию сервера

<details><summary>Ответ</summary>

**B.** Повышение начинает новую линию времени. См. [basics](basics.ru.md).
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Сколько подтверждённых записей потеряно в разобранном примере при асинхронной репликации?

- A) 0
- B) 2
- C) 8
- D) 10

<details><summary>Ответ</summary>

**B.** 10 подтверждено, у нового ведущего 8. См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Чем платит синхронная репликация в разобранном примере?

- A) потерей данных
- B) ничем
- C) размером журнала
- D) задержкой подтверждения записи (2 такта)

<details><summary>Ответ</summary>

**D.** Подтверждение после получения репликой. См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Что получил подписчик логической репликации при создании подписки?

- A) начальную копию существующих строк
- B) ничего до первого изменения
- C) весь кластер
- D) только структуру

<details><summary>Ответ</summary>

**A.** Затем — `INSERT`/`UPDATE`/`DELETE`. См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что произойдёт с локальной строкой, добавленной на подписчике?

- A) будет удалена
- B) будет перезаписана
- C) останется: репликация не мешает писать в приёмник
- D) отправится на ведущий

<details><summary>Ответ</summary>

**C.** Конфликты по ключу остановят применение. См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Какая аномалия возникает при чтении с двух реплик с разным лагом?

- A) грязное чтение
- B) немонотонное чтение: время идёт назад
- C) фантом
- D) взаимная блокировка

<details><summary>Ответ</summary>

**B.** `v2`, затем `v1`. См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 10. 🔴 Что делает `hot_standby_feedback`?

- A) ускоряет репликацию
- B) отключает горячий резерв
- C) сжимает журнал
- D) сообщает ведущему, какие версии нужны реплике, чтобы `VACUUM` их не убрал

<details><summary>Ответ</summary>

**D.** Цена — раздувание на ведущем. ⚠️ по документации. См. [expert](expert.ru.md).
→ [Экспертная](expert.ru.md)

</details>

## 11. 🔴 Зачем нужен `pg_rewind`?

- A) вернуть старого ведущего в роль реплики без полной копии
- B) ускорить репликацию
- C) откатить транзакцию
- D) создать слот

<details><summary>Ответ</summary>

**A.** После повышения истории расходятся. ⚠️ по документации. См. [expert](expert.ru.md).
→ [Экспертная](expert.ru.md)

</details>

## 12. 🔴 Что не передаёт логическая репликация PostgreSQL?

- A) `INSERT`
- B) `DELETE`
- C) изменения структуры (DDL) и последовательности
- D) `UPDATE`

<details><summary>Ответ</summary>

**C.** Таблицы подписчика создают вручную. ⚠️ по документации. См. [expert](expert.ru.md).
→ [Экспертная](expert.ru.md)

</details>
