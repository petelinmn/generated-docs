---
title: "Планирование задач: экспертная теория"
lang: ru
track: linux
kind: module
doc: expert
slug: 14-scheduling-tasks
part: 3
tags: [cron, systemd-timers, at, scheduling]
versions: "Ubuntu 26.04, systemd"
status: draft
updated: 2026-12-07
---

# Планирование задач: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Справочник cron

| Элемент | Назначение |
|---|---|
| `*`, `a-b`, `a,b`, `*/n` | любое, диапазон, список, шаг |
| `jan`–`dec`, `mon`–`sun` | имена месяцев и дней |
| `@reboot`, `@yearly`, `@monthly`, `@weekly`, `@daily`, `@hourly` | сокращения |
| `MAILTO`, `SHELL`, `PATH`, `CRON_TZ` | переменные в crontab |
| `/var/spool/cron/crontabs/` | таблицы пользователей (Debian/Ubuntu) |
| `/etc/cron.allow`, `/etc/cron.deny` | кто может использовать crontab |
| `anacron` | запуск ежедневных задач на машинах, которые не всегда включены |

## Справочник таймеров

| Директива `[Timer]` | Значение |
|---|---|
| `OnCalendar=` | календарное расписание |
| `OnBootSec=`, `OnStartupSec=` | после загрузки, после старта менеджера |
| `OnActiveSec=`, `OnUnitActiveSec=`, `OnUnitInactiveSec=` | относительно активации таймера и сервиса |
| `AccuracySec=` | допуск объединения пробуждений (по умолчанию 1 мин) |
| `RandomizedDelaySec=` | случайный сдвиг |
| `Persistent=` | выполнить пропущенный `OnCalendar` после включения |
| `Unit=` | какой юнит запускать (по умолчанию одноимённый `.service`) |

> ⚠️ Проверить: `Persistent=`, `RandomizedDelaySec=`, `anacron` и файлы allow/deny описаны по man-страницам и здесь не запускались.

## Внутреннее устройство

Демон cron раз в минуту просматривает таблицы и запускает подходящие строки через `/bin/sh` от имени владельца. Он не хранит историю запусков, поэтому не знает о пропущенных. Таймер systemd — это юнит, который вычисляет следующий момент срабатывания и активирует целевой юнит; всё остальное (окружение, cgroup, лимиты, логи) даёт сервис.

## Подвохи

- **День месяца и день недели объединяются по «ИЛИ».** `0 0 13 * 5` — каждое 13-е **и** каждая пятница.
- **`*/40` в минутах** — это 0 и 40, а не «каждые 40 минут».
- **Переход на летнее время** может пропустить или повторить запуск.
- **`crontab -r` рядом с `-e` на клавиатуре.**
- **`AccuracySec` по умолчанию** может сдвинуть частый таймер почти на минуту.

> ⚠️ Проверить: поведение при переходе на летнее время зависит от реализации cron; не проверялось.

## Компромиссы

- **cron:** одна строка, есть везде; но нет логов, зависимостей и наверстывания.
- **systemd timers:** больше файлов, зато журнал, `systemctl status`, лимиты и `Persistent`.
- **Планировщики приложений и оркестраторы** (Kubernetes CronJob, Airflow): распределённость и повторы, но сложнее.

## Вопросы с собеседований

<details><summary>1. Из чего состоит расписание cron?</summary>

Минута, час, день месяца, месяц, день недели.

→ [основы](basics.ru.md#формат-расписания)

</details>

<details><summary>2. Когда сработает `0 0 13 * 5`?</summary>

Каждое 13-е число и каждую пятницу: поля дня объединяются по «ИЛИ».

→ [основы](basics.ru.md#формат-расписания)

</details>

<details><summary>3. Чем `/etc/crontab` отличается от пользовательской таблицы?</summary>

В нём есть поле пользователя.

→ [основы](basics.ru.md#системные-задачи)

</details>

<details><summary>4. Как запустить команду один раз позже?</summary>

`at now + 1 hour`.

→ [основы](basics.ru.md#разовый-запуск-at)

</details>

<details><summary>5. Почему скрипт работает в терминале, но не в cron?</summary>

Другое окружение (профили не читаются, `PATH` может быть другим) и другой каталог.

→ [продвинутая](advanced.ru.md#окружение-cron)

</details>

<details><summary>6. Что делает `%` в строке crontab?</summary>

Обрывает команду; остаток идёт на stdin. Экранируется `\%`.

→ [продвинутая](advanced.ru.md#символ-процента)

</details>

<details><summary>7. Из чего состоит таймер systemd?</summary>

Из `.timer` и запускаемого им `.service`.

→ [продвинутая](advanced.ru.md#таймеры-systemd)

</details>

<details><summary>8. Как не дать задаче запуститься повторно?</summary>

`flock -n`; таймер systemd активный сервис не перезапускает.

→ [продвинутая](advanced.ru.md#защита-от-наложения)

</details>

<details><summary>9. Что делает `Persistent=true`?</summary>

Запускает пропущенное по календарю задание после включения машины.

→ [эксперт](expert.ru.md#справочник-таймеров)

</details>

<details><summary>10. Догоняет ли cron пропущенные запуски?</summary>

Нет: истории он не хранит.

→ [эксперт](expert.ru.md#внутреннее-устройство)

</details>

<details><summary>11. Что значит `*/40` в поле минут?</summary>

Минуты 0 и 40 каждого часа.

→ [эксперт](expert.ru.md#подвохи)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [11 · systemd](../../modules/11-systemd/overview.ru.md)
- [09 · Скрипты Bash](../../modules/09-bash-scripting/overview.ru.md)
- [Kubernetes: бэкапы через CronJob](../../../kubernetes/recipes/cronjob-backup/overview.ru.md)

## Источники

- [crontab(5)](https://man7.org/linux/man-pages/man5/crontab.5.html)
- [crontab(1)](https://man7.org/linux/man-pages/man1/crontab.1.html)
- [at(1)](https://man7.org/linux/man-pages/man1/at.1p.html)
- [systemd.timer(5)](https://www.freedesktop.org/software/systemd/man/latest/systemd.timer.html)
- [systemd.time(7)](https://www.freedesktop.org/software/systemd/man/latest/systemd.time.html)
- [flock(1)](https://man7.org/linux/man-pages/man1/flock.1.html)
