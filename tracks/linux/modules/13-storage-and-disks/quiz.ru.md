---
title: "Квиз: Диски и файловые системы"
lang: ru
track: linux
kind: module
doc: quiz
slug: 13-storage-and-disks
part: 2
tags: [linux,filesystem,mount,fstab,lvm,inode,ext4,disk-usage]
versions: "Ubuntu 26.04 LTS, e2fsprogs 1.47.2, util-linux 2.41.3, LVM 2.03.31"
status: draft
updated: 2026-12-03
---

# Квиз: Диски и файловые системы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Какая команда покажет, какие каталоги занимают больше всего места?

- A) `mount`
- B) `du -ah | sort -h`
- C) `df -h`
- D) `lsblk`

<details><summary>Ответ</summary>

**B.** `df` — по файловым системам, не по каталогам.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что делает `mkfs.ext4` с данными на устройстве?

- A) Переносит в `lost+found`
- B) Сжимает
- C) Уничтожает: создаёт новую ФС
- D) Сохраняет

<details><summary>Ответ</summary>

**C.** Поэтому сначала проверяют устройство `lsblk`/`blkid`.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 `umount` пишет `target is busy`. Вероятная причина?

- A) ФС повреждена
- B) Нет прав на чтение
- C) Диск полон
- D) Оболочка или процесс внутри точки монтирования

<details><summary>Ответ</summary>

**D.** На стенде хватило `cd /mnt/data`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что такое loop-устройство?

- A) Файл, представленный как блочное устройство
- B) Сетевой диск
- C) Раздел подкачки
- D) Копия раздела

<details><summary>Ответ</summary>

**A.** `losetup -f --show файл`.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟢 Почему на 100-мегабайтной ext4 `df` показывает Size 90M?

- A) Файл `lost+found`
- B) Часть места занимают метаданные ФС
- C) Ошибка `df`
- D) Сжатие

<details><summary>Ответ</summary>

**B.** Таблицы inode, журнал и т. п.
→ [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Зачем указывать `UUID=` в `fstab` вместо `/dev/sdb1`?

- A) Иначе нельзя `nofail`
- B) Для шифрования
- C) Имена устройств могут меняться между загрузками
- D) Так быстрее

<details><summary>Ответ</summary>

**C.** UUID хранится в самой ФС.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Как проверить `fstab` до перезагрузки? (несколько ответов)

- A) `e2fsck /etc/fstab`
- B) `df -i`
- C) Никак
- D) `findmnt --verify` и `mount -a`

<details><summary>Ответ</summary>

**D.** Оба вернули успех на стенде.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что делает `lvextend -r`?

- A) Расширяет LV и файловую систему
- B) Только LV
- C) Только ФС
- D) Удаляет снимки

<details><summary>Ответ</summary>

**A.** Без `-r` ФС осталась бы 100 МиБ.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Почему `Avail` меньше `Size − Used` на ext4?

- A) Удалённые файлы
- B) Резерв 5% для root
- C) Журнал заполнен
- D) Ошибка округления

<details><summary>Ответ</summary>

**B.** `Reserved block count: 1280` из 25600.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Когда запускать `e2fsck`?

- A) Каждую минуту из cron
- B) Только на tmpfs
- C) На отмонтированной ФС
- D) На смонтированной в rw

<details><summary>Ответ</summary>

**C.** Проверка смонтированной ФС может её повредить.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 Места 1%, но `touch` падает с `No space left on device`. Причина?

- A) Резерв root
- B) ФС только для чтения
- C) Нет прав
- D) Кончились inode

<details><summary>Ответ</summary>

**D.** `df -i` показал 52 свободных из 64, на 53-м файле — отказ.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Удалили 40-мегабайтный файл, а `df` не изменился. Почему?

- A) Процесс держит файл открытым
- B) Кэш `df`
- C) Файл в корзине
- D) Журнал ext4

<details><summary>Ответ</summary>

**A.** Место освободилось только после `kill`.
→ [Экспертная теория](expert.ru.md)

</details>

## 13. 🔴 Почему `du` показывает 0 для файла размером 200M после `truncate -s 200M`?

- A) Ошибка `truncate`
- B) Файл разреженный: блоки не выделены
- C) `du` не видит больших файлов
- D) Файл на tmpfs

<details><summary>Ответ</summary>

**B.** Блоки выделяются при записи.
→ [Экспертная теория](expert.ru.md)

</details>
