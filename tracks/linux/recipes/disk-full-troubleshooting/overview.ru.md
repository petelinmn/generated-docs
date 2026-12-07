---
title: "Закончилось место на диске"
lang: ru
track: linux
kind: recipe
doc: overview
slug: disk-full-troubleshooting
part: 2
levels: [1, 2, 3, 4]
tags: [disk-space, inodes, troubleshooting, logrotate]
versions: "Ubuntu 26.04, coreutils, lsof, logrotate"
status: draft
updated: 2026-12-07
---

# Закончилось место на диске

🌐 **Русский** · [English](overview.en.md)

> Рецепт: что делать, когда «No space left on device», — найти причину, безопасно освободить место и не допустить повторения.

## Коротко

Порядок: `df -h` (какая файловая система заполнена) → `df -i` (не кончились ли inode) → `du` (какой каталог) → `lsof +L1` (удалённые, но открытые файлы). Освобождать начинайте с заведомо безопасного: кеши, старые логи, сжатые архивы. Работающий лог **обнуляют**, а не удаляют. После пожара настройте ротацию и оповещения по заполнению.

## Ключевые идеи

- `df` считает файловую систему, `du` — файлы; расхождение — улика.
- Место удалённого файла освобождается после закрытия всеми процессами.
- «Нет места» бывает и при свободных гигабайтах: inode.
- Не удаляйте то, назначение чего не понимаете (особенно в каталогах БД).
- Ротация и лимиты предотвращают повторение.

## Минимальный пример

```console
$ du -xh --max-depth=1 /mnt/data | sort -rh
43M	/mnt/data
30M	/mnt/data/logs
12M	/mnt/data/cache
1.0M	/mnt/data/app
$ find /mnt/data -xdev -type f -size +5M -printf '%s %p\n' | sort -rn
31457280 /mnt/data/logs/app.log
12582912 /mnt/data/cache/blob.bin
```

## Когда использовать и когда нет

| Ситуация | Первое действие |
|---|---|
| Растёт лог | обнулить и настроить ротацию |
| Кеш пакетов, образов | `apt-get clean`, `docker system df` |
| Журнал systemd большой | `journalctl --vacuum-size=500M` |
| Данные действительно выросли | расширить том |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | найти, что заняло место, и освободить |
| [2. Продвинутая теория](advanced.ru.md) | inode, удалённые открытые файлы, ротация, предотвращение |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn linux disk-full-troubleshooting level 5` |
| 6. Тесты | пока не создан — `/learn linux disk-full-troubleshooting level 6` |

## Связанные материалы

- [13 · Диски и хранение](../../modules/13-storage-and-disks/overview.ru.md)
- [15 · Производительность и диагностика](../../modules/15-performance-troubleshooting/overview.ru.md)
- [Анализ логов](../../recipes/log-analysis/overview.ru.md)
