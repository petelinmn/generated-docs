---
title: "Квиз: multitenant и обновления"
lang: ru
track: oracle
kind: module
doc: quiz
slug: 15-multitenant-and-upgrades
part: 3
tags: [oracle, multitenant, cdb, pdb, upgrade, patching, release-update]
status: draft
updated: 2026-12-16
---

# Квиз: multitenant и обновления

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Где живёт приложение?

- A) В redo
- B) В listener
- C) В PDB
- D) В `PDB$SEED`

<details><summary>Ответ</summary>

**C.** Подключаемая база.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что такое `PDB$SEED`?

- A) Рабочая база
- B) Журнал
- C) Пользователь
- D) Шаблон

<details><summary>Ответ</summary>

**D.** Только чтение.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Как сменить контейнер?

- A) `ALTER SESSION SET CONTAINER`
- B) `USE`
- C) `CONNECT CONTAINER`
- D) `SET SCHEMA`

<details><summary>Ответ</summary>

**A.** Для привилегированных.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что делает клонирование?

- A) Обновляет версию
- B) Копирует PDB с данными
- C) Копирует только пользователей
- D) Создаёт индекс

<details><summary>Ответ</summary>

**B.** Полная копия.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Видны ли пользователи одной PDB в другой?

- A) Только чтение
- B) Только `SYS`-объекты приложения
- C) Нет
- D) Да

<details><summary>Ответ</summary>

**C.** Изоляция.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Префикс общего пользователя?

- A) `g##`
- B) `sys_`
- C) `pdb_`
- D) `c##`

<details><summary>Ответ</summary>

**D.** По умолчанию.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Что остаётся после `UNPLUG` и `DROP … KEEP DATAFILES`?

- A) Файлы данных и XML
- B) Ничего
- C) Только XML
- D) Только redo

<details><summary>Ответ</summary>

**A.** Можно подключить снова.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Зачем `SAVE STATE`?

- A) Шифровать
- B) Открывать PDB после перезапуска
- C) Делать копию
- D) Сжимать

<details><summary>Ответ</summary>

**B.** Иначе закрыта.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Можно ли понизить `COMPATIBLE`?

- A) Только в PDB
- B) Без перезапуска
- C) Нет
- D) Да всегда

<details><summary>Ответ</summary>

**C.** Необратимо.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Что общее у всех PDB?

- A) Пользователи
- B) Таблицы приложения
- C) Сервисы приложения
- D) Redo и фоновые процессы

<details><summary>Ответ</summary>

**D.** Уровень CDB.
→ [Экспертная](expert.ru.md)

</details>
