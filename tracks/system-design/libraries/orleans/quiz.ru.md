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
updated: 2026-12-07
---

# Квиз: Orleans

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 `GetGrain` для ключа, которого ещё не было:

- A) Создаст запись в базе
- B) Вернёт ссылку; активация при вызове
- C) Бросит исключение
- D) Вернёт `null`

<details><summary>Ответ</summary>

**B.** Виртуальный актор существует всегда.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Вызывающий изменил переданный объект после вызова. Что в grain?

- A) `null`
- B) Исключение
- C) Прежнее значение: была копия
- D) Новое значение

<details><summary>Ответ</summary>

**C.** Аргументы копируются.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Обычное поле grain после деактивации:

- A) Сохраняется кластером
- B) Пишется в хранилище само
- C) Копируется на все silo
- D) Сбрасывается

<details><summary>Ответ</summary>

**D.** Долговечно только `WriteStateAsync`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Эффект `[Reentrant]`:

- A) Запросы чередуются на `await`
- B) Grain работает в нескольких потоках одновременно
- C) Несколько активаций на ключ
- D) Повторы вызовов

<details><summary>Ответ</summary>

**A.** Выполнение всё ещё однопоточное, но чередуется.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Два нереентерабельных grain вызывают друг друга по кругу:

- A) Деактивация обоих
- B) `TimeoutException`
- C) `StackOverflowException`
- D) Мгновенный результат

<details><summary>Ответ</summary>

**B.** Вызов ждёт занятый grain.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Нужно срабатывание раз в сутки даже для неактивного grain:

- A) `Task.Delay` в `OnActivateAsync`
- B) `[AlwaysInterleave]`
- C) Reminder
- D) Grain timer

<details><summary>Ответ</summary>

**C.** Напоминание долговечно.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 `[StatelessWorker]` нужен для:

- A) Сохранения состояния
- B) Гарантии одной активации
- C) Подписки на поток
- D) Параллельной обработки без состояния

<details><summary>Ответ</summary>

**D.** Активаций может быть несколько.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Silo с grain остановлен. Что дальше?

- A) Активация на другом silo без полей
- B) Ссылка больше не работает
- C) Поля перенесены
- D) Кластер останавливается

<details><summary>Ответ</summary>

**A.** Переносится идентичность, а не память.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Почему не стоит писать `ConfigureAwait(false)` в grain?

- A) Отключает напоминания
- B) Продолжение уходит с планировщика grain'а
- C) Это не компилируется
- D) Замедляет сериализацию

<details><summary>Ответ</summary>

**B.** Теряется однопоточность.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Вызов завершился таймаутом. Операция:

- A) Автоматически отменена
- B) Будет повторена Orleans
- C) Могла выполниться
- D) Точно не выполнилась

<details><summary>Ответ</summary>

**C.** Нужна идемпотентность.
→ [Экспертная теория](expert.ru.md)

</details>
