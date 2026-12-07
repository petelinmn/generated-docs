---
title: "Квиз: Закончилось место на диске"
lang: ru
track: linux
kind: recipe
doc: quiz
slug: disk-full-troubleshooting
part: 2
tags: [disk-space, inodes, troubleshooting, logrotate]
versions: "Ubuntu 26.04, coreutils, lsof, logrotate"
status: draft
updated: 2026-12-07
---

# Квиз: Закончилось место на диске

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что показывает `df`?

- A) Свободную память
- B) Заполнение файловых систем
- C) Размер каталогов
- D) Открытые файлы

<details><summary>Ответ</summary>

**B.** Для каталогов — `du`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Как найти крупнейшие подкаталоги?

- A) `ls -l`
- B) `free -h`
- C) `du -xh --max-depth=1 | sort -rh`
- D) `df -h | sort`

<details><summary>Ответ</summary>

**C.** `-h` у sort понимает суффиксы.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Какой командой увидеть удалённые открытые файлы?

- A) `find -deleted`
- B) `df -i`
- C) `du -a`
- D) `lsof +L1`

<details><summary>Ответ</summary>

**D.** Число ссылок меньше 1.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Как обнулить файл?

- A) `truncate -s 0 файл`
- B) `rm файл`
- C) `touch файл`
- D) `chmod 0 файл`

<details><summary>Ответ</summary>

**A.** `touch` не меняет содержимое.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 `df -h` 40%, но «No space left». Что проверить?

- A) `lsmod`
- B) `df -i`
- C) `free`
- D) `uptime`

<details><summary>Ответ</summary>

**B.** Inode.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `rotate 3` означает:

- A) Ротировать при 3 МБ
- B) Три попытки
- C) Хранить три старые копии
- D) Ротировать каждые 3 дня

<details><summary>Ответ</summary>

**C.** Размер задаёт `size`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Проверить конфиг logrotate без действий:

- A) `logrotate -f`
- B) `logrotate -v`
- C) `logrotate --test-run`
- D) `logrotate -d`

<details><summary>Ответ</summary>

**D.** `-f` принудительно ротирует.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Журнал systemd занял 4 ГБ. Что сделать?

- A) `journalctl --vacuum-size=500M` и задать `SystemMaxUse`
- B) `rm -rf /var/log`
- C) Отключить journald
- D) `df --clean`

<details><summary>Ответ</summary>

**A.** Лимит предотвратит повтор.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 `ls -l` показывает 1 ГБ, `du` — 0. Это:

- A) Симлинк
- B) Разреженный файл
- C) Повреждение
- D) Удалённый файл

<details><summary>Ответ</summary>

**B.** Блоки не выделены.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Обычный пользователь видит «нет места», а root пишет. Почему?

- A) Кеш
- B) SELinux
- C) Резерв блоков для root
- D) Квота root

<details><summary>Ответ</summary>

**C.** Резерв меняют `tune2fs -m`.
→ [Экспертная теория](expert.ru.md)

</details>
