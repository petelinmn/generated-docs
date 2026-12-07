---
title: "Квиз: Планирование задач"
lang: ru
track: linux
kind: module
doc: quiz
slug: 14-scheduling-tasks
part: 3
tags: [cron, systemd-timers, at, scheduling]
versions: "Ubuntu 26.04, systemd"
status: draft
updated: 2026-12-07
---

# Квиз: Планирование задач

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что значит `30 2 * * *`?

- A) Раз в 2 часа
- B) Ежедневно в 02:30
- C) Каждые 30 минут два раза
- D) 30-го февраля

<details><summary>Ответ</summary>

**B.** Первое поле — минуты, второе — часы.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какой командой посмотреть свой crontab?

- A) `cron list`
- B) `atq`
- C) `crontab -l`
- D) `crontab -r`

<details><summary>Ответ</summary>

**C.** `-r` удаляет, `atq` — очередь at.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Для разового запуска через час подходит:

- A) `crontab -e`
- B) `systemctl restart`
- C) `watch`
- D) `at`

<details><summary>Ответ</summary>

**D.** cron повторяет задачу.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что содержит `.timer`-юнит?

- A) Расписание запуска сервиса
- B) Команду приложения
- C) Логи
- D) Права доступа

<details><summary>Ответ</summary>

**A.** Команда — в `.service`.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Почему `date +%H` в crontab не работает?

- A) cron не знает форматы
- B) `%` обрывает команду
- C) Нет `date`
- D) Нужен root

<details><summary>Ответ</summary>

**B.** Экранируйте `\%`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Задача не находит программу из `/usr/local/bin`. Причина?

- A) Нет прав на cron
- B) Диск полон
- C) У cron другой `PATH`
- D) Программа удалена

<details><summary>Ответ</summary>

**C.** Пишите полный путь или задайте `PATH`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что делает `flock -n`?

- A) Блокирует файл навсегда
- B) Убивает процесс
- C) Запускает по расписанию
- D) Не ждёт занятую блокировку

<details><summary>Ответ</summary>

**D.** Так второй экземпляр выходит сразу.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Как проверить календарное выражение systemd?

- A) `systemd-analyze calendar`
- B) `crontab -t`
- C) `systemctl check`
- D) `at -c`

<details><summary>Ответ</summary>

**A.** Команда показывает нормализованную форму.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Машина была выключена в момент задачи cron. Что будет?

- A) cron пришлёт письмо
- B) Запуск пропущен
- C) Выполнится при включении
- D) Выполнится дважды

<details><summary>Ответ</summary>

**B.** Для догоняния — `Persistent=` или anacron.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Почему таймер с `OnUnitActiveSec=20s` может срабатывать неточно?

- A) Нужен cron
- B) Из-за журнала
- C) `AccuracySec` по умолчанию 1 минута
- D) systemd не умеет секунды

<details><summary>Ответ</summary>

**C.** Задайте `AccuracySec=1s`.
→ [Экспертная теория](expert.ru.md)

</details>
