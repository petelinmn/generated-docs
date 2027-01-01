---
title: "06 · Ответы по своим данным (RAG): экспертная теория"
lang: ru
track: dotnet-ai
kind: module
doc: expert
slug: 06-rag
part: 2
tags: [dotnet, llm, rag, vector-search, chunking, citations]
versions: ".NET 11; Microsoft.Extensions.AI 11.1; CommunityToolkit.VectorData.InMemory 1.0; Microsoft.ML.Tokenizers 3.0"
status: draft
updated: 2027-01-01
---

# 06 · Ответы по своим данным (RAG): экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

Файлы `FakeChatClient.cs`, `MeaningGenerator.cs` и `Knowledge.cs` — из раздела [«Подготовка»](basics.ru.md#подготовка).

## Справочник: ручки настройки

| Этап | Что настраивают | Признак проблемы |
|---|---|---|
| чтение | PDF, таблицы, картинки | в кусках мусор |
| разбиение | размер, перекрытие, заголовок | найден соседний кусок |
| вектор | модель, что входит в текст | синонимы не находятся |
| поиск | `top`, порог, фильтр, гибрид | нужного нет в первых k |
| переранжирование | модель-судья, сколько оставить | нужное есть, но далеко |
| запрос | порядок кусков, правила | источник есть, ответ неверен |
| ответ | цитаты, отказ | выдумки |

Библиотека Microsoft.Extensions.DataIngestion собирает первые три этапа в конвейер: чтение Markdown и PDF, разбиение по заголовкам, обогащение, запись в хранилище.

> ⚠️ Проверить: пакеты DataIngestion выходят только предварительными версиями, здесь они не запускались; их API может измениться.

## Токены

```csharp
#:package Microsoft.ML.Tokenizers@3.0.0
#:package Microsoft.ML.Tokenizers.Data.O200kBase@3.0.0
using Microsoft.ML.Tokenizers;

Tokenizer tokenizer = TiktokenTokenizer.CreateForEncoding("o200k_base");
foreach (var text in new[] { "Return tea within 30 days", "Верните чай в течение 30 дней", "SN-200-PU-17" })
    Console.WriteLine($"{text.Length,2} characters, {tokenizer.CountTokens(text),2} tokens: {text}");

var longText = string.Join(' ', Enumerable.Repeat("Tea is good.", 100));
var end = tokenizer.GetIndexByTokenCount(longText, 50, out _, out var used);
Console.WriteLine($"the first {used} tokens are {end} characters of {longText.Length}");
```

```text
25 characters,  6 tokens: Return tea within 30 days
29 characters,  8 tokens: Верните чай в течение 30 дней
12 characters,  7 tokens: SN-200-PU-17
the first 50 tokens are 162 characters of 1299
```

Размер куска и место в запросе считают в токенах, а не в символах: русский текст и артикулы делятся мельче английских слов. Словари свои у каждого семейства моделей: `o200k_base` верен для моделей OpenAI, для других это приближение. `GetIndexByTokenCount` находит, где обрезать.

## Переранжирование

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:package CommunityToolkit.VectorData.InMemory@1.0.2
#:property PublishAot=false
#:include FakeChatClient.cs
#:include MeaningGenerator.cs
#:include Knowledge.cs
using Microsoft.Extensions.AI;
using IChatClient judge = new FakeChatClient((messages, _) =>
    new(ChatRole.Assistant, messages[^1].Text.Contains("open pack") ? """{"data":3}""" : """{"data":1}"""));
using Knowledge knowledge = new();
await knowledge.AddAsync("refund.md",
    "Return tea and get your money back within 30 days.", "You cannot return an open pack of tea.");

var question = "May I return tea if I have already opened it?";
var found = await knowledge.FindAsync(question, top: 2, threshold: 0);
List<(int Score, Chunk Chunk)> scored = [];
foreach (var chunk in found)
    scored.Add(((await judge.GetResponseAsync<int>(
        $"How well does the text answer the question, from 0 to 3?\nQuestion: {question}\nText: {chunk.Text}")).Result, chunk));
foreach (var (score, chunk) in scored.OrderByDescending(s => s.Score))
    Console.WriteLine($"{score} {chunk.Text}");
```

```text
3 You cannot return an open pack of tea.
1 Return tea and get your money back within 30 days.
```

Вектор сравнивает вопрос и текст по отдельности. **Переранжирование** (reranking) читает их вместе и оценивает, отвечает ли текст на вопрос: кусок об открытой пачке поднялся наверх. Поэтому берут 30–50 кандидатов поиском, а модели отдают 3–5 лучших. Судьёй бывает языковая модель или специальная модель-ранжировщик, она дешевле и быстрее.

## Оценка поиска

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:package CommunityToolkit.VectorData.InMemory@1.0.2
#:property PublishAot=false
#:include MeaningGenerator.cs
#:include Knowledge.cs
using Knowledge knowledge = new();
await knowledge.AddAsync("refund.md", "Return tea and get your money back.");
await knowledge.AddAsync("delivery.md", "The courier delivers a parcel in two days.");
await knowledge.AddAsync("payment.md", "Pay by card or by invoice.");

(string Question, string Expected)[] examples =
[
    ("When will the parcel arrive?", "delivery.md"),
    ("I want a refund", "refund.md"),
    ("Is there an invoice for the courier delivery by parcel?", "payment.md"),
    ("The card does not work", "payment.md"),
];
foreach (var k in new[] { 1, 2 })
{
    var hits = 0;
    foreach (var (question, expected) in examples)
        if ((await knowledge.FindAsync(question, k, 0)).Any(c => c.Source == expected))
            hits++;
    Console.WriteLine($"recall@{k} = {(double)hits / examples.Length:0.00}");
}
```

```text
recall@1 = 0.75
recall@2 = 1.00
```

**Полнота в первых k** (recall@k) — доля вопросов, у которых нужный документ попал в первые k. Это потолок всей системы: чего нет среди найденного, модель не расскажет. Вопросы берут из настоящих писем. Здесь составной вопрос о доставке и счёте попал в цель лишь со второго места.

## Подвохи

- Модель лучше замечает начало и конец длинного контекста: важные куски ставят ближе к вопросу.
- Одинаковые фразы в подвале каждой страницы захламляют поиск: их убирают до разбиения.
- «Не отвечай вне источников» не мешает модели неверно пересказать источник.
- Перекрытие кусков даёт почти одинаковые результаты: повторы убирают.
- Дата документа важна: без неё модель не поймёт, какое правило новее.
- Кэш ответов живёт дольше документа: в ключ включают версию базы знаний.

## Вопросы с собеседований

<details>
<summary>Чем RAG отличается от дообучения?</summary>


RAG даёт факты в запросе: обновляется сразу, виден источник. Дообучение меняет поведение и стиль, факты из него не проверить.


</details>

<details>
<summary>Ответ неверен. С чего начать?</summary>


Посмотреть найденные куски. Нет нужного — чинить поиск, есть — запрос или модель.


</details>

<details>
<summary>Как выбрать размер куска?</summary>


Минимальный, который понятен без соседей. Проверить несколько размеров на recall@k.


</details>

<details>
<summary>Зачем перекрытие?</summary>


Мысль на границе попадёт целиком хотя бы в один кусок. Плата — повторы.


</details>

<details>
<summary>Можно ли искать мелкими кусками, а отдавать крупные?</summary>


Да, приём «малое к большому»: вектор — у предложения, в запрос идёт весь раздел.


</details>

<details>
<summary>Как не показать закрытый документ?</summary>


Права хранят с куском и проверяют фильтром поиска. Просьба в промпте не защита.


</details>

<details>
<summary>Как обновлять?</summary>


По событию или расписанию: хеш, замена всех кусков документа, удаление исчезнувших.


</details>

<details>
<summary>Окно модели — миллион токенов. Нужен ли RAG?</summary>


Часто да: цена, задержка, права и источники. Для малого набора — нет.


</details>

<details>
<summary>Как поймать выдумку?</summary>


Дословные цитаты с проверкой, оценка «следует ли ответ из источников», отказ при слабом поиске.


</details>

<details>
<summary>Вопрос на русском, документы на английском?</summary>


Многоязычная модель эмбеддингов или перевод запроса; полнотекстовый поиск без перевода не сработает.


</details>

<details>
<summary>Когда делать поиск инструментом?</summary>


Составные вопросы, уточняющие поиски, вопросы, которым поиск не нужен.


</details>

## Чек-лист code review

- Права проверяются фильтром.
- Пустой результат не доходит до модели.
- Куски содержат заголовок, источник и дату.
- Ссылки в ответе проверяются кодом.
- Размер контекста ограничен в токенах.
- Есть набор вопросов и измерение recall@k.
- Текст документов отмечен как данные.

## Связанные материалы

- [RAG](../../../llm/modules/07-rag/overview.ru.md)
- [Управление контекстом](../../../llm/modules/12-context-engineering/overview.ru.md)
- [Оценка LLM](../../../llm/modules/10-evals/overview.ru.md)

## Источники

- [Microsoft.Extensions.DataIngestion](https://learn.microsoft.com/dotnet/ai/conceptual/medi-library)
- [Use Microsoft.ML.Tokenizers](https://learn.microsoft.com/dotnet/ai/how-to/use-tokenizers)
- [Lost in the Middle](https://arxiv.org/abs/2307.03172)
