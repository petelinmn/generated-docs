---
title: "Квиз: change streams"
lang: ru
track: mongodb
kind: module
doc: quiz
slug: 11-change-streams
part: 2
tags: [mongodb, change-streams, resume-token, cdc, oplog]
status: draft
updated: 2026-12-16
---

# Квиз: change streams

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что получает подписчик?

- A) Только вставки
- B) Логи ОС
- C) События изменений
- D) Снимок всей коллекции всегда

<details><summary>Ответ</summary>

**C.** insert, update, delete и другие.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что такое resume token?

- A) Пароль
- B) Id транзакции пользователя
- C) Индекс
- D) Позиция в потоке

<details><summary>Ответ</summary>

**D.** Для продолжения.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что нужно для change streams?

- A) Replica set или шарды
- B) Одиночный узел всегда
- C) Atlas Search
- D) TTL

<details><summary>Ответ</summary>

**A.** Есть oplog.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что содержит событие update по умолчанию?

- A) SQL
- B) Изменённые поля
- C) Весь документ всегда
- D) Ничего

<details><summary>Ответ</summary>

**B.** `updateDescription`.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Когда сохранять token?

- A) Никогда
- B) Раз в день
- C) После обработки
- D) До обработки

<details><summary>Ответ</summary>

**C.** Иначе потеря.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Что даёт `updateLookup`?

- A) Документ до изменения
- B) Старую версию
- C) Удалённые
- D) Текущий документ при обработке

<details><summary>Ответ</summary>

**D.** Может быть новее события.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Что делать при `ChangeStreamHistoryLost`?

- A) Полная повторная синхронизация
- B) Игнорировать
- C) Перезапустить сервер
- D) Удалить oplog

<details><summary>Ответ</summary>

**A.** История вытеснена.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Как получить документ до изменения?

- A) `updateLookup`
- B) Включить pre-images
- C) Только из бэкапа
- D) Невозможно

<details><summary>Ответ</summary>

**B.** На коллекции.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Почему не приходят откатившиеся записи?

- A) Ограничение клиента
- B) Они зашифрованы
- C) Отдаются подтверждённые большинством
- D) Их не пишут

<details><summary>Ответ</summary>

**C.** Гарантия change streams.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Зачем идемпотентный обработчик?

- A) События теряются всегда
- B) Нет порядка
- C) Для индексов
- D) Возможна повторная доставка

<details><summary>Ответ</summary>

**D.** At-least-once на практике.
→ [Экспертная](expert.ru.md)

</details>
