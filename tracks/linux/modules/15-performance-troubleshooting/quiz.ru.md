---
title: "Квиз: Производительность и диагностика"
lang: ru
track: linux
kind: module
doc: quiz
slug: 15-performance-troubleshooting
part: 3
tags: [performance, load-average, strace, lsof, troubleshooting]
versions: "Ubuntu 26.04, procps, sysstat"
status: draft
updated: 2026-12-07
---

# Квиз: Производительность и диагностика

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Load average 6 на 2 ядрах означает:

- A) Работает 6 пользователей
- B) Есть очередь задач
- C) Занято 6% CPU
- D) Всё в норме

<details><summary>Ответ</summary>

**B.** Нагрузка втрое выше числа ядер.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какая колонка `free` отвечает на «сколько памяти доступно»?

- A) `shared`
- B) `used`
- C) `available`
- D) `free`

<details><summary>Ответ</summary>

**C.** Она учитывает освобождаемый кеш.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Как проверить inode?

- A) `du -sh`
- B) `free -h`
- C) `ls -l`
- D) `df -i`

<details><summary>Ответ</summary>

**D.** `-i` показывает inode.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что показывает `lsof`?

- A) Открытые файлы и сокеты
- B) Системные вызовы
- C) Нагрузку CPU
- D) Размеры каталогов

<details><summary>Ответ</summary>

**A.** Для вызовов — strace.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Первую строку `vmstat 1` следует:

- A) Удвоить
- B) Пропустить: это среднее с загрузки
- C) Считать самой точной
- D) Считать пиком

<details><summary>Ответ</summary>

**B.** Следующие строки — интервальные.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Программа молча падает. Что поможет увидеть отсутствующий файл?

- A) `iostat -x`
- B) `uptime`
- C) `strace -f -e trace=%file`
- D) `free -h`

<details><summary>Ответ</summary>

**C.** Ищите `ENOENT`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Как освободить место, занятое удалённым открытым файлом?

- A) Повторить `rm`
- B) `df -i`
- C) Перемонтировать `/proc`
- D) Перезапустить или заставить процесс переоткрыть файл

<details><summary>Ответ</summary>

**D.** Место освободится после закрытия дескриптора.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что делает `pidstat`?

- A) Статистика по процессам во времени
- B) Убивает процессы
- C) Показывает PID 1
- D) Меняет приоритет

<details><summary>Ответ</summary>

**A.** Входит в sysstat.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Почему `kill -9` не убивает зомби?

- A) Сигнал заблокирован им
- B) Он уже завершён
- C) Нужен root
- D) Он в ядре

<details><summary>Ответ</summary>

**B.** Остаётся только запись в таблице процессов.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Контейнер с лимитом 1 CPU показывает в `nproc` все ядра хоста. Это:

- A) Лимит не работает
- B) Признак root
- C) Ожидаемо: квота CPU не скрывает ядра
- D) Ошибка Docker

<details><summary>Ответ</summary>

**C.** Лимит задаётся в cgroup.
→ [Экспертная теория](expert.ru.md)

</details>
