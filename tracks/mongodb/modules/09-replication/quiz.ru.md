---
title: "Квиз: репликация"
lang: ru
track: mongodb
kind: module
doc: quiz
slug: 09-replication
part: 2
tags: [mongodb, replication, replica-set, elections, oplog, read-preference]
status: draft
updated: 2026-12-16
---

# Квиз: репликация

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Сколько primary в наборе?

- A) Один
- B) Все
- C) Два
- D) Ноль всегда

<details><summary>Ответ</summary>

**A.** Только он принимает записи.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что копируют secondary?

- A) Ничего
- B) Операции из oplog
- C) Дамп раз в сутки
- D) Только индексы

<details><summary>Ответ</summary>

**B.** Асинхронно и непрерывно.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что ответил secondary на запись?

- A) Тайм-аут навсегда
- B) Дубликат
- C) `NotWritablePrimary`
- D) Успех

<details><summary>Ответ</summary>

**C.** Записи только на primary.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что происходит при отказе primary из трёх?

- A) Всё останавливается навсегда
- B) Данные удаляются
- C) Ничего не меняется
- D) Выбирается новый

<details><summary>Ответ</summary>

**D.** Большинство сохранено.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Почему один из трёх не стал primary?

- A) Нет большинства
- B) У него нет данных
- C) Он арбитр
- D) Ошибка сети клиента

<details><summary>Ответ</summary>

**A.** Защита от двух primary.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Что означает `$inc` в oplog?

- A) Записывается весь документ всегда
- B) Записан результат, операция идемпотентна
- C) Записана команда `$inc`
- D) Не записывается

<details><summary>Ответ</summary>

**B.** Можно применить повторно.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Почему rs1 снова стал primary?

- A) Он был перезагружен
- B) Случайно
- C) У него выше priority
- D) Он первый по алфавиту всегда

<details><summary>Ответ</summary>

**C.** priority: 2.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Чем рискует чтение с secondary?

- A) Ошибкой записи
- B) Потерей индексов
- C) Ничем
- D) Устаревшими данными

<details><summary>Ответ</summary>

**D.** Репликация асинхронна.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Что происходит с неподтверждённой большинством записью старого primary?

- A) Может откатиться
- B) Всегда сохраняется
- C) Переносится на все
- D) Дублируется

<details><summary>Ответ</summary>

**A.** Rollback.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Что делать secondary, отставшему за пределы oplog?

- A) Увеличить priority
- B) Полная синхронизация
- C) Догонит сам
- D) Стать primary

<details><summary>Ответ</summary>

**B.** Записей уже нет.
→ [Экспертная](expert.ru.md)

</details>
