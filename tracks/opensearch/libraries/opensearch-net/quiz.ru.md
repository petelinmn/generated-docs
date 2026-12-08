---
title: "Квиз: OpenSearch.Client для .NET"
lang: ru
track: opensearch
kind: library
doc: quiz
slug: opensearch-net
part: 2
tags: [opensearch, dotnet, csharp, opensearch-client, client-library]
versions: "OpenSearch 3.10.1; OpenSearch.Client 2.4.0; .NET 11"
status: draft
updated: 2026-12-08
---

# Квиз: OpenSearch.Client для .NET

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что проверить после запроса, если исключения не включены?

- A) Только `Documents`
- B) `IsValid`
- C) Ничего
- D) `GC.Collect`

<details><summary>Ответ</summary>

**B.** Ошибка не бросается.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Каким полем станет свойство `PublishedAt`?

- A) `published_at`
- B) `publishedat`
- C) `publishedAt`
- D) `PublishedAt`

<details><summary>Ответ</summary>

**C.** camelCase по умолчанию.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Сколько документов вернёт поиск без `Size`?

- A) Все
- B) 100
- C) 0
- D) До 10

<details><summary>Ответ</summary>

**D.** Умолчание сервера.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Какой тип поля нужен для агрегации по автору?

- A) `keyword`
- B) `text`
- C) `date`
- D) `binary`

<details><summary>Ответ</summary>

**A.** Нужны целые значения.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 `IsValid=false`, `Documents.Count=0`. Что это значит?

- A) Это норма
- B) Запрос не выполнен
- C) Ничего не найдено
- D) Индекс пуст

<details><summary>Ответ</summary>

**B.** Смотрите `ServerError`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Один документ из bulk неверен. Остальные?

- A) Записаны после отката
- B) Ждут повтора
- C) Записаны
- D) Отменены

<details><summary>Ответ</summary>

**C.** Bulk не транзакция.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что повторяет `BulkAll` с `BackOffRetries`?

- A) Ошибки отображения
- B) Все документы
- C) Ничего
- D) Отклонённые из-за перегрузки

<details><summary>Ответ</summary>

**D.** 429 временна.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Чем продолжают постраничное чтение?

- A) Значениями `Sorts` последнего хита
- B) Номером страницы без ограничений
- C) `Id` клиента
- D) Новым индексом

<details><summary>Ответ</summary>

**A.** `search_after`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Включён `ThrowExceptions`, поиск по несуществующему индексу. Что произойдёт?

- A) Индекс создастся
- B) Ответ с `IsValid=false` без исключения
- C) `OpenSearchClientException`
- D) `NullReferenceException`

<details><summary>Ответ</summary>

**B.** 404 считается успешным вызовом.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Чем платит `DisableDirectStreaming`?

- A) Отключение TLS
- B) Нет повторов
- C) Память на буферы
- D) Потеря данных

<details><summary>Ответ</summary>

**C.** Тела буферизуются.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Почему опасен callback, всегда возвращающий `true`?

- A) Замедляет запросы
- B) Ломает bulk
- C) Меняет отображение
- D) Отключает проверку сертификата

<details><summary>Ответ</summary>

**D.** Возможна подмена сервера.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Когда не нужен `SniffingConnectionPool`?

- A) За балансировщиком
- B) В многопоточном коде
- C) С bulk
- D) С async

<details><summary>Ответ</summary>

**A.** Адреса узлов недоступны клиенту.
→ [Экспертная теория](expert.ru.md)

</details>
