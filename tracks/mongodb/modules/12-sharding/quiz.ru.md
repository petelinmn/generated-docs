---
title: "Квиз: шардирование"
lang: ru
track: mongodb
kind: module
doc: quiz
slug: 12-sharding
part: 3
tags: [mongodb, sharding, shard-key, mongos, balancer]
status: draft
updated: 2026-12-16
---

# Квиз: шардирование

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Кто направляет запросы?

- A) Любой шард напрямую
- B) `mongos`
- C) Клиент сам
- D) Config server выполняет запрос

<details><summary>Ответ</summary>

**B.** Маршрутизатор.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что такое шард?

- A) Пользователь
- B) Копия всей базы
- C) Replica set с частью данных
- D) Индекс

<details><summary>Ответ</summary>

**C.** Горизонтальное деление.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что дал hashed-ключ?

- A) Один шард
- B) Шифрование
- C) Транзакции
- D) Равномерное распределение

<details><summary>Ответ</summary>

**D.** 48% и 52%.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Запрос без ключа идёт…

- A) На все шарды
- B) На один случайный
- C) Никуда
- D) В config server

<details><summary>Ответ</summary>

**A.** Scatter-gather.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Чем плох ключ-время?

- A) Ничем
- B) Горячий шард
- C) Всегда низкая кардинальность
- D) Нельзя индексировать

<details><summary>Ответ</summary>

**B.** Все вставки в конец.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Что делает балансировщик?

- A) Меняет primary
- B) Удаляет дубли
- C) Переносит диапазоны между шардами
- D) Балансирует соединения

<details><summary>Ответ</summary>

**C.** Выравнивает данные.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Почему уникальный индекс не создался?

- A) Нет прав
- B) Есть дубли
- C) Коллекция пуста
- D) Не начинается с ключа шардирования

<details><summary>Ответ</summary>

**D.** Уникальность нельзя проверить между шардами.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что хранит config server?

- A) Метаданные кластера
- B) Все документы
- C) Логи
- D) Индексы пользователей

<details><summary>Ответ</summary>

**A.** Карта диапазонов.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Чем грозит низкая кардинальность?

- A) Ничем
- B) Неделимые диапазоны
- C) Больше шардов
- D) Быстрые запросы

<details><summary>Ответ</summary>

**B.** Jumbo chunks.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Как изменить ключ?

- A) Перезапуск `mongos`
- B) `renameCollection`
- C) `reshardCollection`
- D) `dropIndex`

<details><summary>Ответ</summary>

**C.** Дорогая операция.
→ [Экспертная](expert.ru.md)

</details>
