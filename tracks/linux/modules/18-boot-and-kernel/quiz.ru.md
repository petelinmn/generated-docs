---
title: "Квиз: Загрузка и ядро"
lang: ru
track: linux
kind: module
doc: quiz
slug: 18-boot-and-kernel
part: 3
tags: [boot, grub, initramfs, kernel-modules, sysctl]
versions: "Ubuntu 26.04, systemd"
status: draft
updated: 2026-12-07
---

# Квиз: Загрузка и ядро

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Кто получает PID 1 после загрузки?

- A) bash
- B) systemd
- C) GRUB
- D) UEFI

<details><summary>Ответ</summary>

**B.** Это первый процесс пользовательского пространства.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Кто загружает ядро в память?

- A) udev
- B) cron
- C) Загрузчик (GRUB)
- D) systemd

<details><summary>Ответ</summary>

**C.** systemd стартует уже после ядра.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Файлы параметров ядра находятся в:

- A) `/etc/kernel`
- B) `/boot/sys`
- C) `/var/sys`
- D) `/proc/sys`

<details><summary>Ответ</summary>

**D.** Это псевдофайловая система.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Чем посмотреть загруженные модули?

- A) `lsmod`
- B) `lsblk`
- C) `lsof`
- D) `lscpu`

<details><summary>Ответ</summary>

**A.** Данные из `/proc/modules`.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что сделает `sysctl --system`?

- A) Сбросит к заводским
- B) Применит файлы из системных каталогов настроек
- C) Сохранит текущие значения
- D) Перезагрузит

<details><summary>Ответ</summary>

**B.** Включая `/etc/sysctl.d`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Почему не стоит править `grub.cfg`?

- A) Он на другом хосте
- B) Его не читает GRUB
- C) Он перегенерируется
- D) Он двоичный

<details><summary>Ответ</summary>

**C.** Меняйте `/etc/default/grub`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 initramfs по формату — это:

- A) Образ ext4
- B) Бинарный файл ядра
- C) Раздел диска
- D) Сжатый cpio-архив

<details><summary>Ответ</summary>

**D.** Ядро распаковывает его в память.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Где искать причину долгой загрузки?

- A) `systemd-analyze blame`
- B) `df -h`
- C) `modinfo`
- D) `uname -r`

<details><summary>Ответ</summary>

**A.** И `critical-chain`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 `blacklist foo` гарантирует, что модуль не загрузится?

- A) Только до перезагрузки
- B) Нет: возможна загрузка по зависимости или вручную
- C) Да, всегда
- D) Только на UEFI

<details><summary>Ответ</summary>

**B.** Blacklist отключает загрузку по псевдонимам.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 В контейнере `sysctl -w vm.swappiness=10` не работает, потому что:

- A) Значение неверно
- B) Нужен systemd
- C) Параметр общий для всего ядра, а `/proc/sys` только для чтения
- D) Нет пакета procps

<details><summary>Ответ</summary>

**C.** Меняют на хосте.
→ [Экспертная теория](expert.ru.md)

</details>
