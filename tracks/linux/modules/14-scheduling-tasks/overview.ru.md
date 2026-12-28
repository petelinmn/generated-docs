---
title: "Планирование задач"
lang: ru
track: linux
kind: module
doc: overview
slug: 14-scheduling-tasks
part: 3
levels: [1, 2, 3, 4]
tags: [cron, systemd-timers, at, scheduling]
versions: "Ubuntu 26.04, systemd"
status: draft
updated: 2026-12-28
---

# Планирование задач

🌐 **Русский** · [English](overview.en.md)

> Модуль: запуск задач по расписанию и однократно — cron, `at` и таймеры systemd.

## Коротко

Для повторяющихся задач в Linux есть **cron**: демон читает таблицы расписаний (crontab) и запускает команды по минутам. Для разового отложенного запуска — **at**. В системах с systemd альтернатива — **таймеры** (`.timer`), которые запускают обычные сервисы: с логами в журнале, зависимостями и ограничениями. Главные ловушки cron — урезанное окружение, особый смысл символа `%` и тихая потеря вывода. Проверено в Ubuntu 26.04.

## Ключевые идеи

- Расписание cron — пять полей: минута, час, день месяца, месяц, день недели.
- `crontab -e/-l/-r` управляет таблицей пользователя; системные задачи — в `/etc/crontab` и `/etc/cron.d` (там есть поле пользователя).
- Окружение cron не равно окружению вашей оболочки; пишите полные пути.
- Таймер systemd = `.timer` + `.service`; `OnCalendar` для расписаний, `On*Sec` для интервалов.
- `Persistent=true` наверстывает пропущенный запуск таймера.
- Защита от наложения запусков — `flock`.

## Минимальный пример

```console
$ echo '* * * * * date +\%H:\%M >> /lab/tick.log' | crontab -
$ crontab -l
* * * * * date +\%H:\%M >> /lab/tick.log
$ sleep 125
$ wc -l < /lab/tick.log
2
```

## Когда использовать и когда нет

| Задача | Инструмент |
|---|---|
| Простое расписание на любом Unix | cron |
| Нужны логи, зависимости, лимиты ресурсов | systemd timer |
| Один раз «через час» | `at` |
| Расписание в Kubernetes | CronJob |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [Практикум](practice.ru.md) | все команды модуля подряд с комментариями: от пустого терминала до очистки |
| [1. Базовая теория](basics.ru.md) | cron и crontab, формат расписания, at |
| [2. Продвинутая теория](advanced.ru.md) | systemd timers, окружение cron, блокировки, пропущенные запуски |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn linux 14-scheduling-tasks level 5` |
| 6. Тесты | пока не создан — `/learn linux 14-scheduling-tasks level 6` |

## Связанные материалы

- [11 · systemd](../../modules/11-systemd/overview.ru.md)
- [09 · Скрипты Bash](../../modules/09-bash-scripting/overview.ru.md)
- [Kubernetes: бэкапы через CronJob](../../../kubernetes/recipes/cronjob-backup/overview.ru.md)
- [Рецепт: скрипт бэкапа](../../recipes/backup-script/overview.ru.md)
