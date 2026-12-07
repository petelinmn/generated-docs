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
updated: 2026-12-07
---

# Квиз: OpenSearch.Client для .NET

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Каким полем станет свойство `PublishedAt`?

- A) `publishedat`
- B) `publishedAt`
- C) `PublishedAt`
- D) `published_at`

<details><summary>Ответ</summary>

**B.** camelCase по умолчанию.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Сколько документов вернёт поиск без `Size`?

- A) 100
- B) 0
- C) До 10
- D) Все

<details><summary>Ответ</summary>

**C.** Умолчание сервера.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Какой тип поля нужен для агрегации по автору?

- A) `text`
- B) `date`
- C) `binary`
- D) `keyword`

<details><summary>Ответ</summary>

**D.** Нужны целые значения.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 `IsValid=false`, `Documents.Count=0`. Что это значит?

- A) Запрос не выполнен
- B) Ничего не найдено
- C) Индекс пуст
- D) Это норма

<details><summary>Ответ</summary>

**A.** Смотрите `ServerError`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Один документ из bulk неверен. Остальные?

- A) Ждут повтора
- B) Записаны
- C) Отменены
- D) Записаны после отката

<details><summary>Ответ</summary>

**B.** Bulk не транзакция.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что повторяет `BulkAll` с `BackOffRetries`?

- A) Все документы
- B) Ничего
- C) Отклонённые из-за перегрузки
- D) Ошибки отображения

<details><summary>Ответ</summary>

**C.** 429 временна.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Чем продолжают постраничное чтение?

- A) Номером страницы без ограничений
- B) `Id` клиента
- C) Новым индексом
- D) Значениями `Sorts` последнего хита

<details><summary>Ответ</summary>

**D.** `search_after`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Включён `ThrowExceptions`, поиск по несуществующему индексу. Что произойдёт?

- A) Ответ с `IsValid=false` без исключения
- B) `OpenSearchClientException`
- C) `NullReferenceException`
- D) Индекс создастся

<details><summary>Ответ</summary>

**A.** 404 считается успешным вызовом.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Чем платит `DisableDirectStreaming`?

- A) Нет повторов
- B) Память на буферы
- C) Потеря данных
- D) Отключение TLS

<details><summary>Ответ</summary>

**B.** Тела буферизуются.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Почему опасен callback, всегда возвращающий `true`?

- A) Ломает bulk
- B) Меняет отображение
- C) Отключает проверку сертификата
- D) Замедляет запросы

<details><summary>Ответ</summary>

**C.** Возможна подмена сервера.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Когда не нужен `SniffingConnectionPool`?

- A) В многопоточном коде
- B) С bulk
- C) С async
- D) За балансировщиком

<details><summary>Ответ</summary>

**D.** Адреса узлов недоступны клиенту.
→ [Экспертная теория](expert.ru.md)

</details>
