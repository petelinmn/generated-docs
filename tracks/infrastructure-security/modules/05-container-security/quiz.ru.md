---
title: "Квиз: безопасность контейнеров"
lang: ru
track: infrastructure-security
kind: module
doc: quiz
slug: 05-container-security
part: 1
tags: [container-security, linux-capabilities, seccomp, namespaces, rootless, no-new-privs, dockerfile, image-scanning, non-root]
status: draft
updated: 2026-12-15
---

# Квиз: безопасность контейнеров

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что такое контейнер с точки зрения Linux?

- A) виртуальная машина
- B) процесс с изоляцией на общем ядре
- C) отдельное ядро
- D) файл

<details><summary>Ответ</summary>

**B.** Общее ядро.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Какой механизм ограничивает видимость PID и сети?

- A) cgroups
- B) seccomp
- C) capabilities
- D) namespaces

<details><summary>Ответ</summary>

**D.** Проверено `unshare`.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что делает `--cap-drop=ALL`?

- A) убирает все возможности
- B) удаляет образ
- C) закрывает сеть
- D) включает root

<details><summary>Ответ</summary>

**A.** Затем добавляют только нужные.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что должно быть в Dockerfile для безопасного запуска?

- A) `USER root`
- B) `ADD` по URL
- C) `USER` не root
- D) `ENV` с токеном

<details><summary>Ответ</summary>

**C.** Линтер ловит `runs as root`.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟢 Чем плох тег `latest`?

- A) слишком новый
- B) изменяемый, сборка невоспроизводима
- C) нельзя скачать
- D) шифруется

<details><summary>Ответ</summary>

**B.** Закрепляйте по digest.
→ [Базовая](basics.ru.md)

</details>

## 6. 🟡 Почему нельзя монтировать сокет Docker?

- A) он большой
- B) он медленный
- C) даёт управление демоном — root на хосте
- D) он шифруется

<details><summary>Ответ</summary>

**C.** Побег одной строкой.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Зачем многоэтапная сборка?

- A) инструменты не попадают в итоговый образ
- B) ускоряет сеть
- C) шифрует слои
- D) заменяет сканер

<details><summary>Ответ</summary>

**A.** Меньше поверхность атаки.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что даёт rootless-режим?

- A) быстрее образы
- B) шифрование
- C) меньше портов
- D) побег даёт права обычного пользователя

<details><summary>Ответ</summary>

**D.** Отображение UID.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Что делать для недоверенного кода?

- A) обычный контейнер
- B) песочница с отдельным ядром
- C) запуск от root
- D) отключить seccomp

<details><summary>Ответ</summary>

**B.** gVisor, Kata.
→ [Продвинутая](advanced.ru.md)

</details>

## 10. 🟡 Удалили секрет в следующем слое образа. Результат?

- A) исчез полностью
- B) остался в образе
- C) зашифровался
- D) перенёсся в ENV

<details><summary>Ответ</summary>

**C.** Слои неизменяемы.
→ [Продвинутая](advanced.ru.md)

</details>

## 11. 🔴 Что показывает `CapEff: 000001ffffffffff` в `unshare -U -r`?

- A) обычный пользователь
- B) пустой набор
- C) ошибку
- D) полный набор возможностей в пользовательском пространстве

<details><summary>Ответ</summary>

**D.** Действуют только над ресурсами пространства.
→ [Экспертная](expert.ru.md)

</details>

## 12. 🔴 Что делает флаг `no_new_privs`?

- A) запрещает `execve` повышать права через setuid
- B) отключает сеть
- C) скрывает процессы
- D) ограничивает память

<details><summary>Ответ</summary>

**A.** Наследуется потомками.
→ [Экспертная](expert.ru.md)

</details>
