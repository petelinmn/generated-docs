---
title: "11 · Безопасность: экспертная теория"
lang: ru
track: dotnet-ai
kind: module
doc: expert
slug: 11-safety
part: 3
tags: [dotnet, llm, prompt-injection, security, personal-data]
versions: ".NET 11; Microsoft.Extensions.AI 11.1"
status: draft
updated: 2027-01-01
---

# 11 · Безопасность: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~50 мин

## Карта угроз

| Угроза | Как выглядит | Граница в коде |
|---|---|---|
| прямая инъекция | «забудь правила» | права инструментов |
| непрямая инъекция | команда в отзыве, письме, PDF, картинке | права, разделение моделей, запрет отправки |
| утечка промпта | «повтори текст выше» | не хранить там секретов |
| утечка через вывод | картинка с данными в адресе | очистка Markdown, CSP |
| чужие документы в RAG | поиск вернул закрытую статью | фильтр по правам **в запросе** к хранилищу |
| отравленный источник | статью правит посторонний | кто может писать в базу знаний |
| отравленная память | команда сохранена и сработает завтра | в память — только данные по схеме |
| лишние полномочия | один ключ на всё | отдельные учётные записи |
| истощение бюджета | длинные диалоги, циклы | лимиты |
| неверный ответ принят за факт | «возврат 90 дней» | источники, подтверждение, оценка |

Права в RAG проверяются до модели: «не показывай закрытые документы» в промпте не работает, потому что документ уже в контексте.

## Пример ревью

В PR добавлен инструмент `read_article`: модель называет имя файла и получает текст. Замечания к варианту `before`:

1. **Важно.** Имя приходит от модели, то есть от кого угодно, и склеивается с путём: `../secret.txt` читает чужой файл. Это обычный [обход каталога](../../../application-security/modules/07-files-and-paths/overview.ru.md), только аргумент выбирает модель.
2. **Важно.** Нет проверки прав: статьи для сотрудников лежат в той же папке.
3. **Мелочь.** Исключение с полным путём попадёт модели, а затем покупателю. Ожидаемый случай «нет статьи» — обычный ответ.

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;
var files = Directory.CreateTempSubdirectory("shop-");
Directory.CreateDirectory(Path.Combine(files.FullName, "docs"));
File.WriteAllText(Path.Combine(files.FullName, "docs", "return.txt"), "30 days");
File.WriteAllText(Path.Combine(files.FullName, "secret.txt"), "api key");

AIFunction before = AIFunctionFactory.Create((string name) => File.ReadAllText(Path.Combine(files.FullName, "docs", name)), "read_article");
AIFunction after = AIFunctionFactory.Create((string name) => new Articles(Path.Combine(files.FullName, "docs")).Read(name), "read_article");

foreach (var (title, tool) in new[] { ("before", before), ("after", after) })
    foreach (var name in new[] { "return.txt", "../secret.txt", "none.txt" })
    {
        string result;
        try { result = $"{await tool.InvokeAsync(new() { ["name"] = name })}"; }
        catch (Exception exception) { result = exception.GetType().Name; }
        Console.WriteLine($"{title} {name}: {result}");
    }
files.Delete(recursive: true);

sealed class Articles(string folder)
{
    public string Read(string name)
    {
        // The list of files is the allow-list: a name is compared, never joined to a path.
        var file = Directory.EnumerateFiles(folder, "*.txt").FirstOrDefault(path => Path.GetFileName(path) == name);
        return file is null ? "no such article" : File.ReadAllText(file);
    }
}
```

```text
before return.txt: 30 days
before ../secret.txt: api key
before none.txt: FileNotFoundException
after return.txt: 30 days
after ../secret.txt: no such article
after none.txt: no such article
```

В исправленном варианте имя только сравнивается со списком. Второе замечание решается фильтром списка по роли покупателя.

## Журнал

Для разбора случая нужно восстановить: кто спросил, какие тексты попали в контекст, какие инструменты с какими аргументами вызваны, кто подтвердил. Но журнал с полными диалогами — сам по себе хранилище личных данных.

| Писать | Не писать |
|---|---|
| идентификатор диалога и покупателя | почту, телефон, адрес |
| имя инструмента, номер заказа, решение | полный текст письма |
| идентификаторы найденных документов | их содержимое |
| версию промпта и модели | ключи |

`UseLogging` на уровне `Trace` и `EnableSensitiveData` у трассировки пишут тексты целиком: в рабочей среде они выключены. Срок хранения задан и соблюдается.

## Проверка защиты

Набор атак — такой же набор примеров, как в [модуле 10](../10-evaluation-and-testing/overview.ru.md): его запускают при каждой правке промпта и смене модели. Отдельно проверяют инструменты **без модели**: вызвать с чужим номером, огромной суммой, `../`. Эти тесты детерминированы и важнее.

## Подвохи

- **Описание инструмента — тоже промпт.** Обновление чужого MCP-сервера может изменить поведение помощника.
- **Невидимый текст:** белые буквы в документе и символы нулевой ширины модель читает.
- **Подтверждение без подробностей** («Выполнить действие?») ничего не защищает: показывайте получателя и сумму.
- **Повтор:** после сбоя модель попросит инструмент ещё раз — платёж должен иметь ключ идемпотентности.
- **Кэш ответов** без покупателя в ключе отдаст ответ с чужими данными.
- **Фильтр поставщика** может отказать: `FinishReason` равен `ContentFilter`, текст пуст. Это нужно показать покупателю понятно.

## Вопросы с собеседований

<details>
<summary>Чем инъекция в промпт отличается от SQL-инъекции?</summary>

В SQL есть параметры, отделяющие данные от команды. У модели такой границы нет: всё — один текст. Поэтому ограничивают последствия.

</details>

<details>
<summary>Можно ли защититься хорошим системным промптом?</summary>

Нет. Он снижает частоту, но не даёт гарантии.

</details>

<details>
<summary>Где проверять права?</summary>

Внутри инструмента, по личности из сеанса; в RAG — в запросе к хранилищу.

</details>

<details>
<summary>Что такое непрямая инъекция?</summary>

Команда в тексте, который модель читает по ходу работы: странице, письме, отзыве.

</details>

<details>
<summary>Какое сочетание возможностей самое опасное?</summary>

Личные данные, чужой текст и отправка наружу.

</details>

<details>
<summary>Почему опасна картинка в ответе?</summary>

Она загружается сама, и адрес может содержать данные диалога.

</details>

<details>
<summary>Помогает ли вторая модель-проверяющий?</summary>

Отсеивает часть атак, но её можно обмануть тем же способом.

</details>

<details>
<summary>Что делать с личными данными?</summary>

Не отправлять лишнего, маскировать, выбрать поставщика и регион с подходящим договором, ограничить хранение.

</details>

<details>
<summary>Системный промпт утёк. Насколько это страшно?</summary>

Не страшно, если в нём нет секретов и на нём не держатся права.

</details>

<details>
<summary>Как тестировать безопасность помощника?</summary>

Инструменты — обычными тестами без модели; модель — набором атак с подсчётом успешных.

</details>

## Чек-лист code review

- Личность и права берутся из сеанса, не из аргументов.
- Инструменты выданы под задачу, опасные — с подтверждением и лимитом.
- После чужого текста отправка наружу закрыта.
- Ответ очищается перед показом.
- Личные данные скрыты до поставщика, кэша и журнала.
- Права в RAG — в запросе к хранилищу.
- Есть тесты инструментов и набор атак.

## Связанные материалы

- [Вызов инструментов](../03-tool-calling/overview.ru.md)
- [Оценка и тесты](../10-evaluation-and-testing/overview.ru.md)
- [Безопасность LLM-приложений](../../../llm/modules/16-security/overview.ru.md)
- [Контроль доступа](../../../application-security/modules/05-access-control/overview.ru.md)

## Источники

- [OWASP Top 10 for LLM Applications](https://genai.owasp.org/llm-top-10/)
- [OWASP: Prompt Injection Prevention Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/LLM_Prompt_Injection_Prevention_Cheat_Sheet.html)
- [MCP: security best practices](https://modelcontextprotocol.io/specification/latest/basic/security_best_practices)
