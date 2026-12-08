---
title: "Квиз: Orleans"
lang: ru
track: system-design
kind: library
doc: quiz
slug: orleans
part: 3
tags: [orleans, actor-model, virtual-actors, distributed-systems, concurrency]
versions: "Orleans 10.4.2, .NET 11"
status: draft
updated: 2026-12-08
---

# Квиз: Orleans

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Как получить grain?

- A) Через DI как singleton
- B) `GetGrain<T>(key)`
- C) `new Counter()`
- D) Через `CreateGrainAsync`

<details><summary>Ответ</summary>

**B.** Grain'ы не создают явно.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 `GetGrain` для ключа, которого ещё не было:

- A) Вернёт `null`
- B) Создаст запись в базе
- C) Вернёт ссылку; активация при вызове
- D) Бросит исключение

<details><summary>Ответ</summary>

**C.** Виртуальный актор существует всегда.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Вызывающий изменил переданный объект после вызова. Что в grain?

- A) Новое значение
- B) `null`
- C) Исключение
- D) Прежнее значение: была копия

<details><summary>Ответ</summary>

**D.** Аргументы копируются.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Обычное поле grain после деактивации:

- A) Сбрасывается
- B) Сохраняется кластером
- C) Пишется в хранилище само
- D) Копируется на все silo

<details><summary>Ответ</summary>

**A.** Долговечно только `WriteStateAsync`.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Эффект `[Reentrant]`:

- A) Повторы вызовов
- B) Запросы чередуются на `await`
- C) Grain работает в нескольких потоках одновременно
- D) Несколько активаций на ключ

<details><summary>Ответ</summary>

**B.** Выполнение всё ещё однопоточное, но чередуется.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Два нереентерабельных grain вызывают друг друга по кругу:

- A) Мгновенный результат
- B) Деактивация обоих
- C) `TimeoutException`
- D) `StackOverflowException`

<details><summary>Ответ</summary>

**C.** Вызов ждёт занятый grain.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Нужно срабатывание раз в сутки даже для неактивного grain:

- A) Grain timer
- B) `Task.Delay` в `OnActivateAsync`
- C) `[AlwaysInterleave]`
- D) Reminder

<details><summary>Ответ</summary>

**D.** Напоминание долговечно.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 `[StatelessWorker]` нужен для:

- A) Параллельной обработки без состояния
- B) Сохранения состояния
- C) Гарантии одной активации
- D) Подписки на поток

<details><summary>Ответ</summary>

**A.** Активаций может быть несколько.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Silo с grain остановлен. Что дальше?

- A) Кластер останавливается
- B) Активация на другом silo без полей
- C) Ссылка больше не работает
- D) Поля перенесены

<details><summary>Ответ</summary>

**B.** Переносится идентичность, а не память.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Почему не стоит писать `ConfigureAwait(false)` в grain?

- A) Замедляет сериализацию
- B) Отключает напоминания
- C) Продолжение уходит с планировщика grain'а
- D) Это не компилируется

<details><summary>Ответ</summary>

**C.** Теряется однопоточность.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Вызов завершился таймаутом. Операция:

- A) Точно не выполнилась
- B) Автоматически отменена
- C) Будет повторена Orleans
- D) Могла выполниться

<details><summary>Ответ</summary>

**D.** Нужна идемпотентность.
→ [Экспертная теория](expert.ru.md)

</details>
