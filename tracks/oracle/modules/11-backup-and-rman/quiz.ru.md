---
title: "Квиз: резервное копирование и RMAN"
lang: ru
track: oracle
kind: module
doc: quiz
slug: 11-backup-and-rman
part: 3
tags: [oracle, backup, rman, point-in-time-recovery, data-pump, flashback]
status: draft
updated: 2026-12-16
---

# Квиз: резервное копирование и RMAN

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что копирует RMAN?

- A) Только пользователей
- B) Настройки клиента
- C) Файлы базы и журналы
- D) Только тексты SQL

<details><summary>Ответ</summary>

**C.** Физическая копия.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что делает `RECOVER`?

- A) Копирует в облако
- B) Удаляет копии
- C) Сжимает
- D) Применяет изменения из журналов

<details><summary>Ответ</summary>

**D.** Докатывает.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Чем выгружают схему логически?

- A) `expdp`
- B) `rman`
- C) `sqlldr`
- D) `tkprof`

<details><summary>Ответ</summary>

**A.** Data Pump.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Как вернуть удалённую таблицу из корзины?

- A) `RECOVER TABLE`
- B) `FLASHBACK TABLE … TO BEFORE DROP`
- C) `ROLLBACK`
- D) `UNDROP`

<details><summary>Ответ</summary>

**B.** Recycle bin.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Почему восстановились строки, добавленные после копии?

- A) Они были в кэше
- B) Data Pump
- C) `RECOVER` применил журналы
- D) Копия обновляется сама

<details><summary>Ответ</summary>

**C.** Redo из архивных и текущих журналов.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Что нужно для горячей копии?

- A) Остановка базы
- B) RAC
- C) Data Guard
- D) `ARCHIVELOG`

<details><summary>Ответ</summary>

**D.** Журналы сохраняются.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Что делает `RESTORE … VALIDATE`?

- A) Проверяет копию без восстановления
- B) Восстанавливает базу
- C) Удаляет повреждённое
- D) Создаёт копию

<details><summary>Ответ</summary>

**A.** Чтение и проверка.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Где `expdp` создаёт файл?

- A) В redo
- B) В каталоге на сервере
- C) На клиенте
- D) В таблице

<details><summary>Ответ</summary>

**B.** Серверная утилита.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 После неполного восстановления базу открывают…

- A) в `NOARCHIVELOG`
- B) только `READ ONLY` навсегда
- C) с `RESETLOGS`
- D) обычным `OPEN`

<details><summary>Ответ</summary>

**C.** Новая ветка журналов.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Что не спасёт ежедневный экспорт?

- A) Удалённую вчера таблицу
- B) Перенос схемы
- C) Копию структуры
- D) Изменения после выгрузки

<details><summary>Ответ</summary>

**D.** Нет докатки.
→ [Экспертная](expert.ru.md)

</details>
