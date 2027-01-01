---
title: "10 · Оценка и тесты: экспертная теория"
lang: ru
track: dotnet-ai
kind: module
doc: expert
slug: 10-evaluation-and-testing
part: 3
tags: [dotnet, llm, evals, testing, xunit, llm-judge]
versions: ".NET 11; Microsoft.Extensions.AI.Evaluation 11.1; xUnit 4.0; Microsoft.Agents.AI 1.29"
status: draft
updated: 2027-01-01
---

# 10 · Оценка и тесты: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

Файл `FakeChatClient.cs` — из раздела [«Подготовка»](basics.ru.md#подготовка).

## Справочник

| Пакет `…AI.Evaluation` | Что измеряет | Нужна модель |
|---|---|---|
| `.Quality`: `RelevanceEvaluator`, `CompletenessEvaluator`, `CoherenceEvaluator`, `FluencyEvaluator` | по теме ли, полно, связно, грамотно | да |
| `.Quality`: `GroundednessEvaluator`, `EquivalenceEvaluator`, `RetrievalEvaluator` | подтверждён ли контекстом, совпал ли с эталоном, годен ли найденный контекст | да |
| `.Quality`: `ToolCallAccuracyEvaluator`, `TaskAdherenceEvaluator`, `IntentResolutionEvaluator` | работа агента | да |
| `.NLP`: `BLEUEvaluator`, `GLEUEvaluator`, `F1Evaluator` | совпадение слов с эталоном | нет |
| `.Safety` | вредное содержание, косвенные атаки | служба Microsoft Foundry |
| `.Reporting` | хранение, кэш, отчёты | нет |

| Тип | Назначение |
|---|---|
| `NumericMetric`, `BooleanMetric`, `StringMetric` | значение метрики |
| `EvaluationMetricInterpretation` | оценка от `Unacceptable` до `Exceptional` и признак `Failed` |
| `EvaluationContext` | данные для проверки: эталон, контекст |
| `EvaluationDiagnostic` | предупреждения и ошибки самой проверки |
| `CompositeEvaluator` | несколько проверок сразу |

## Шум измерений

«Было 85 %, стало 95 %» на двадцати примерах — это 17 и 19 верных ответов. Значит ли это что-нибудь?

`app.cs`:

```csharp
foreach (var (right, total) in new[] { (17, 20), (19, 20), (170, 200), (190, 200) })
{
    var (low, high) = Wilson(right, total);
    Console.WriteLine($"{right,3} of {total,3} = {100.0 * right / total:F0} %: the real value is most likely {100 * low:F0}–{100 * high:F0} %");
}

static (double Low, double High) Wilson(int right, int total)      // a 95 % confidence interval of a share
{
    const double z = 1.96;
    double p = (double)right / total, d = 1 + z * z / total;
    var centre = (p + z * z / (2 * total)) / d;
    var half = z * Math.Sqrt(p * (1 - p) / total + z * z / (4.0 * total * total)) / d;
    return (centre - half, centre + half);
}
```

```text
 17 of  20 = 85 %: the real value is most likely 64–95 %
 19 of  20 = 95 %: the real value is most likely 76–99 %
170 of 200 = 85 %: the real value is most likely 79–89 %
190 of 200 = 95 %: the real value is most likely 91–97 %
```

На двадцати примерах интервалы сильно перекрываются: разница может быть случайной. На двухстах — уже нет. Поэтому малым набором ищут грубые поломки, а для решения «A лучше B» берут сотни примеров или сравнивают попарно одни и те же вопросы: считают, сколько исправлено и сколько сломано.

Второй источник шума — сама модель: один запрос даёт разные ответы. Каждый пример прогоняют несколько раз и смотрят долю удач.

## Предвзятость судьи

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;
// A biased judge: when it hesitates, it chooses the first answer.
using var judge = new FakeChatClient((messages, _) =>
{
    var answers = messages[^1].Text.Split('\n');
    return new(ChatRole.Assistant, answers[1].Contains("30") && !answers[0].Contains("30") ? "2" : "1");
});
(string Old, string New)[] pairs =
[
    ("Within 30 days.", "You have 30 days."),
    ("Ask the shop.", "You have 30 days."),
    ("It is 30 days.", "Tea is returned in 30 days."),
];
foreach (var (old, fresh) in pairs)
{
    var direct = (await judge.GetResponseAsync($"{old}\n{fresh}")).Text == "2";       // the new one is better?
    var swapped = (await judge.GetResponseAsync($"{fresh}\n{old}")).Text == "1";
    Console.WriteLine($"{old,-16} | {fresh,-28} | {(direct == swapped ? direct ? "the new one" : "the old one" : "a draw: the judge follows the order")}");
}
```

```text
Within 30 days.  | You have 30 days.            | a draw: the judge follows the order
Ask the shop.    | You have 30 days.            | the new one
It is 30 days.   | Tea is returned in 30 days.  | a draw: the judge follows the order
```

Сравнивать два ответа судье легче, чем ставить баллы. Но на порядок он смотрит тоже: первый и третий результаты меняются вместе с местами. Перестановка вскрывает это: вывод засчитывают, только если он не зависит от порядка. Ещё судьи склонны завышать длинные ответы и тексты своей же модели.

## Сбой проверки

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:package Microsoft.Extensions.AI.Evaluation.Quality@11.1.0
#:property PublishAot=false
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;
using Microsoft.Extensions.AI.Evaluation;
using Microsoft.Extensions.AI.Evaluation.Quality;
using var chatty = new FakeChatClient((_, _) => new(ChatRole.Assistant, "I would give it five out of five."));
var result = await new FluencyEvaluator().EvaluateAsync(
    [new ChatMessage(ChatRole.User, "Hi")], new ChatResponse(new ChatMessage(ChatRole.Assistant, "Hello!")), new ChatConfiguration(chatty));
var metric = result.Get<NumericMetric>(FluencyEvaluator.FluencyMetricName);
Console.WriteLine($"value: {metric.Value?.ToString() ?? "null"}, {metric.Interpretation!.Rating}, failed: {metric.Interpretation.Failed}");
Console.WriteLine(metric.Diagnostics!.Single().Message.Split('\n')[0]);
```

```text
value: null, Inconclusive, failed: True
Failed to parse score for 'Fluency' from the following evaluation response:
```

Судья ответил не по формату. Это не плохая оценка, а её отсутствие: `Value` равно `null`, `Failed` — `true`, причина — в `Diagnostics`. Если взять среднее от непустых значений, такие случаи молча исчезнут. Их число печатают отдельно.

## Подвохи

- Набор стареет: покупатели спрашивают о новом. Его пополняют из живых разговоров.
- Промпт, который сто раз подгоняли под набор, хорош только на нём. Часть примеров держат отдельно и смотрят редко.
- Поставщик обновил модель под тем же именем — числа изменились без правок. Указывают точную версию и повторяют оценку по расписанию.
- Средняя скрывает редкое и опасное: возврат чужих денег не искупается вежливостью. Такие случаи проверяют отдельно с порогом 100 %.
- Тексты покупателей в наборе и кэше — личные данные.

## Вопросы с собеседований

<details>
<summary>Как тестировать код, который вызывает модель?</summary>


Подставить `IChatClient`: проверить запрос, выполнение инструментов, ошибки. Качество ответов — отдельная оценка на настоящей модели.


</details>

<details>
<summary>Почему температура 0 не делает тест с настоящей моделью надёжным?</summary>


Ответ всё равно может меняться из-за вычислений и обновлений модели, а сеть — отказать.


</details>

<details>
<summary>С чего начать, если оценок ещё нет?</summary>


Собрать 20–50 реальных вопросов с верными ответами, прогнать, прочитать ошибки глазами.


</details>

<details>
<summary>Когда нужна модель-судья?</summary>


Когда свойство не проверить кодом: подтверждённость, тон, полнота. Судью сверяют с людьми.


</details>

<details>
<summary>RAG отвечает неверно. Что измерять первым?</summary>


Попала ли нужная статья в найденное. Если нет, менять промпт бесполезно.


</details>

<details>
<summary>Было 85 %, стало 90 % на двадцати примерах. Выпускаем?</summary>


Это один пример разницы — шум. Смотреть исправленные и сломанные случаи, увеличить набор.


</details>

<details>
<summary>Как не тратить деньги на каждую сборку?</summary>


Тесты с подставной моделью — всегда; оценка — при изменении промпта и по расписанию; кэш ответов.


</details>

<details>
<summary>BLEU для ответов поддержки — хорошая метрика?</summary>


Плохая: верный ответ другими словами получит низкий балл.


</details>

<details>
<summary>Что измерять у агента?</summary>


Итог задачи, вызванные инструменты и аргументы, число шагов, цену.


</details>

<details>
<summary>Судья и проверяемая модель одинаковы. Чем плохо?</summary>


Одни и те же слепые места и склонность хвалить свои тексты.


</details>

<details>
<summary>Как заметить ухудшение после выпуска?</summary>


Та же метрика на выборке живых ответов, отзывы, доля передач сотруднику.


</details>

## Чек-лист code review

- Правила с деньгами и правами покрыты тестами без модели.
- Правка промпта сопровождается числами до и после.
- Набор лежит в репозитории, версия видна в отчёте.
- Судья сверен с человеком, неразобранные ответы посчитаны.
- Порог учитывает размер набора.
- Точная версия модели записана вместе с результатом.

## Связанные материалы

- [Оценка LLM-приложений](../../../llm/modules/10-evals/overview.ru.md)
- [RAG](../06-rag/overview.ru.md)
- [Агенты](../08-agents/overview.ru.md)

## Источники

- [Evaluation libraries: метрики](https://learn.microsoft.com/dotnet/ai/evaluation/libraries#comprehensive-evaluation-metrics)
- [Binomial proportion confidence interval](https://www.itl.nist.gov/div898/handbook/prc/section2/prc241.htm)
