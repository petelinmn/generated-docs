---
title: "Квиз: движок хранения"
lang: ru
track: mongodb
kind: module
doc: quiz
slug: 13-storage-engine
part: 3
tags: [mongodb, wiredtiger, compression, cache, journal]
status: draft
updated: 2026-12-16
---

# Квиз: движок хранения

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Какой движок по умолчанию?

- A) WiredTiger
- B) InnoDB
- C) MyISAM
- D) RocksDB

<details><summary>Ответ</summary>

**A.** С версии 3.2.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что сжимает по умолчанию?

- A) zip
- B) snappy
- C) ничего
- D) gzip

<details><summary>Ответ</summary>

**B.** Баланс скорости и размера.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что даёт journal?

- A) Репликацию
- B) Шифрование
- C) Восстановление после сбоя
- D) Индексы

<details><summary>Ответ</summary>

**C.** Поверх контрольной точки.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что такое `storageSize`?

- A) Размер кэша
- B) Число документов
- C) RAM сервера
- D) Занятое на диске

<details><summary>Ответ</summary>

**D.** С учётом сжатия.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Как часто контрольные точки?

- A) Раз в 60 секунд
- B) После каждой записи
- C) Раз в сутки
- D) Никогда

<details><summary>Ответ</summary>

**A.** По умолчанию.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Размер кэша при 9 ГБ RAM?

- A) 256 МБ
- B) 4 ГБ
- C) 9 ГБ
- D) 1 ГБ

<details><summary>Ответ</summary>

**B.** Половина от 8.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Почему диск не уменьшился после удаления?

- A) Данные не удалены
- B) Нужен перезапуск всегда
- C) Блоки переиспользуются
- D) Ошибка

<details><summary>Ответ</summary>

**C.** Используйте compact при необходимости.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что означает «грязная» страница?

- A) Повреждена
- B) Зашифрована
- C) Удалена
- D) Изменена в кэше, ещё не записана

<details><summary>Ответ</summary>

**D.** Ждёт checkpoint.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Что происходит при 95% кэша?

- A) Потоки приложения участвуют в вытеснении
- B) Сервер падает
- C) Индексы удаляются
- D) Ничего

<details><summary>Ответ</summary>

**A.** Растут задержки.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Чем вредна долгая транзакция?

- A) Ничем
- B) Держит старые версии в кэше
- C) Увеличивает сжатие
- D) Отключает journal

<details><summary>Ответ</summary>

**B.** Давление на кэш.
→ [Экспертная](expert.ru.md)

</details>
