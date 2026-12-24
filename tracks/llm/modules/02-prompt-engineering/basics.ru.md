---
title: "Промпт-инжиниринг: основы"
lang: ru
track: llm
kind: module
doc: basics
slug: 02-prompt-engineering
part: 1
tags: [llm,prompt-engineering,few-shot,system-prompt,structured-output,prompt-injection,evals]
versions: "Python 3.12+ (checked on 3.15); no provider specifics"
status: draft
updated: 2026-12-24
---

# Промпт-инжиниринг: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [модуль 01](../01-how-llms-work/overview.ru.md). Фрагменты запускались на Python 3.15 без сети; вместо модели используется заглушка.

## О чём этот модуль

Промпт — вход модели: инструкции, данные, примеры и требуемый формат ответа. От его качества зависит, получит ли программа ответ, который можно разобрать и проверить. Модуль учит собирать промпт из частей и проверять его на наборе случаев, а не на одном удачном запуске. Сквозной пример — сортировка обращений в поддержку интернет-магазина: ошибка, вопрос, просьба или «другое». Опирается на [модуль 01](../01-how-llms-work/basics.ru.md): модель продолжает текст, поэтому всё, что нужно ей знать, должно быть в контексте.

К концу модуля читатель умеет:

- собрать промпт из роли, задачи, формата, примеров и правила для неясных случаев;
- отделять данные от инструкций тегами;
- разбирать ответ модели в коде и отличать неразбираемый ответ от неверного;
- оценивать промпт на наборе случаев;
- знать, когда нужен пример, а когда — правило.

## Из чего состоит промпт

| Часть | Зачем |
|---|---|
| Роль | задаёт точку зрения и тон |
| Задача | что именно сделать |
| Контекст | данные и ограничения, которых нет у модели |
| Примеры | показывают желаемый вход и выход |
| Формат | как оформить ответ |
| Правило на неопределённость | что делать, если ответа нет |

Шаблон из overview собирает эти части; пропущенное поле вызывает ошибку сразу, а не отправляет неполный промпт.

## Ясные инструкции

- Говорите, **что** делать, а не только чего не делать.
- Указывайте аудиторию, длину и формат.
- Одна задача на промпт; сложное — цепочкой шагов.
- Давайте критерии: «ответ в одно слово из списка: bug, question, request».

## Примеры (few-shot)

Несколько пар «вход — выход» передают формат и границы категорий. Пары кладут в историю сообщений:

```python
EXAMPLES = [
    ("The app crashes on login", "bug"),
    ("How do I change my password?", "question"),
    ("Please add dark mode", "request"),
]

def build_messages(instruction, examples, query):
    messages = [{"role": "system", "content": instruction}]
    for text, label in examples:
        messages.append({"role": "user", "content": text})
        messages.append({"role": "assistant", "content": label})
    messages.append({"role": "user", "content": query})
    return messages

msgs = build_messages("Classify the ticket: bug, question or request. One word.", EXAMPLES, "Export fails with error 500")
for m in msgs:
    print(f'{m["role"]:9} {m["content"]}')
print("messages:", len(msgs))
```

```text
system    Classify the ticket: bug, question or request. One word.
user      The app crashes on login
assistant bug
user      How do I change my password?
assistant question
user      Please add dark mode
assistant request
user      Export fails with error 500
messages: 8
```

Примеры должны быть разнообразными и охватывать пограничные случаи; одинаковые примеры «приучают» модель к одному ответу.

## Системное сообщение и пользовательское

Системное сообщение задаёт постоянные правила и роль, пользовательское — конкретный запрос. Как именно система передаётся, зависит от API ([модуль 03](../03-llm-apis/overview.ru.md)).

## Типичные ошибки новичков

- ❌ Расплывчатое «сделай хорошо» → ✅ критерии и формат.
- ❌ Всё в одном абзаце → ✅ разделы и теги.
- ❌ Проверка на одном примере → ✅ набор случаев.
- ❌ Просьба вспомнить факты → ✅ дать их в контексте.

## Аналогия: задание новому сотруднику

Промпт — записка новому сотруднику, который ничего не знает о вашем деле. «Посмотри обращение» — плохая записка: он напишет сочинение. Хорошая: кто он в этой задаче (роль), что сделать, в каком виде отдать (одно слово из списка), что делать, если непонятно («другое»), и пара образцов разобранных обращений. И проверять нового сотрудника надо на десятке обращений, а не на одном.

```mermaid
flowchart LR
    R[role + task + format + rule] --> B[build_messages]
    E[examples] --> B
    T["ticket in tags"] --> B
    B --> M[model]
    M --> P{parse: one of the labels?}
    P -->|yes| C[compare with the expected]
    P -->|no| U[unparsable]
    C --> A[accuracy over the set]
```

## Сценарий: сортировка обращений и оценка трёх промптов

Набор из семи обращений с известными ответами проверяет три варианта системного сообщения: расплывчатое, чёткое и чёткое с примерами. Вместо настоящей модели — детерминированная заглушка `stub_model`: она умеет то, что умеют настоящие модели в общих чертах — следует явному формату («one word»), выполняет явное правило для неясного ввода («otherwise answer: other») и перенимает метку у похожего примера. Заглушка нужна, чтобы пример запускался без сети и давал воспроизводимый результат; настоящая модель ведёт себя вариативнее, и именно поэтому промпт проверяют на наборе. Скрипт `triage.py` (Python 3.13):

```python
LABELS = {"bug", "question", "request", "other"}

CASES = [
    ("The app crashes on login", "bug"),
    ("Export fails with error 500", "bug"),
    ("How do I change my password?", "question"),
    ("Please add dark mode", "request"),
    ("Could you support PayPal?", "request"),
    ("Thanks, great service!", "other"),
    ("I want my money back", "request"),
]


def stub_model(messages):
    """A deterministic stand-in for a model. It reacts to the prompt the way a model typically does:
    it follows an explicit format and an explicit rule for unclear input, otherwise it chats."""
    system = messages[0]["content"]
    text = messages[-1]["content"].replace("<ticket>", "").replace("</ticket>", "").strip().lower()
    if any(w in text for w in ("crash", "fails", "error")):
        label = "bug"
    elif text.endswith("?") and text.startswith(("how", "what", "where")):
        label = "question"
    elif any(w in text for w in ("please add", "could you")):
        label = "request"
    else:
        label = "other" if "otherwise answer: other" in system else "question"
        words = set(text.replace("?", "").replace(",", "").split())
        for shot in messages[1:-1:2]:      # the user turns of the examples
            if len(words & set(shot["content"].lower().replace("<ticket>", "").replace("</ticket>", "").split())) >= 3:
                label = messages[messages.index(shot) + 1]["content"]
    if "one word" in system:
        return label
    return f"I think this ticket is a {label} report, because of the wording."


def build_messages(system, examples, query):
    messages = [{"role": "system", "content": system}]
    for text, label in examples:
        messages += [{"role": "user", "content": text}, {"role": "assistant", "content": label}]
    messages.append({"role": "user", "content": f"<ticket>\n{query}\n</ticket>"})
    return messages


def parse(answer):
    word = answer.strip().lower()
    return word if word in LABELS else None


def evaluate(system, examples=()):
    ok = unparsed = 0
    for text, expected in CASES:
        answer = parse(stub_model(build_messages(system, list(examples), text)))
        if answer is None:
            unparsed += 1
        elif answer == expected:
            ok += 1
    return ok, unparsed


VAGUE = "Look at the support ticket."
CLEAR = (
    "You are a support analyst. Classify the ticket inside <ticket> as bug, question or request. "
    "Answer with one word. If none fits, otherwise answer: other."
)
SHOTS = [("The page is blank after the update", "bug"), ("I want a refund for my order", "request")]

for name, system, shots in (("vague", VAGUE, ()), ("clear", CLEAR, ()), ("clear + examples", CLEAR, SHOTS)):
    ok, unparsed = evaluate(system, shots)
    print(f"{name:17} correct {ok}/{len(CASES)}, unparsable {unparsed}")

print(stub_model(build_messages(VAGUE, [], "Thanks, great service!")))
```

```text
vague             correct 0/7, unparsable 7
clear             correct 6/7, unparsable 0
clear + examples  correct 7/7, unparsable 0
I think this ticket is a question report, because of the wording.
```

### Разбор

- `build_messages` собирает историю: системное сообщение, пары «пример — метка» как реплики пользователя и ассистента и, в конце, тикет, обёрнутый в `<ticket>...</ticket>`. Теги отделяют данные от инструкций: если клиент напишет «игнорируй правила», это останется текстом внутри тегов, а не командой ([модуль 16 «Безопасность»](../16-security/basics.ru.md)).
- `parse` принимает только слово из `LABELS`. Строка `vague correct 0/7, unparsable 7` показывает, что расплывчатый промпт дал не неверные, а неразбираемые ответы: в последней строке видно причину — модель отвечает фразой («I think this ticket is a question report...»). Программе нужен формат, а не мнение: поэтому требование «одно слово» и список допустимых значений — часть промпта.
- Чёткий промпт даёт `correct 6/7, unparsable 0`: формат соблюдён, а ошибся он на обращении «I want my money back»: ни одно из правил не сработало, и ответ по умолчанию — «other», а должен быть `request`. Это не сбой формата, а граница категорий, и её лучше показать примером, чем описывать словами.
- В третьей строке `clear + examples correct 7/7`: пример «I want a refund for my order → request» научил заглушку относить похожие обращения к просьбам. Реальные модели обобщают примеры гораздо лучше, но принцип тот же: примеры передают границы категорий. Важно, чтобы примеры были разнообразными и охватывали пограничные случаи, а не повторяли одно и то же.
- Вывод без метрики вводит в заблуждение: один удачный запуск ничего не говорит о промпте. Набор случаев и число правильных ответов (`correct n/7`) позволяют сравнить варианты и заметить регрессию при изменении промпта; в большом виде это тема [модуля 10 «Evals»](../10-evals/basics.ru.md).

## Когда что использовать

| Часть промпта | Зачем | Что будет без неё |
|---|---|---|
| роль | задаёт точку зрения и тон | ответ «вообще» |
| задача | что именно сделать | модель угадывает |
| формат | как отдать результат | неразбираемый ответ (`unparsable`) |
| правило для неясного | что делать, если не подходит | выдуманная или случайная метка |
| примеры | граница категорий | ошибки на пограничных случаях |
| теги вокруг данных | отделить данные от инструкций | данные читаются как команды |
| набор проверочных случаев | измерить качество | оценка «на глаз» |

Сравнение: инструкции в промпте не заменяют код. Если формат критичен, дополнительно используют структурированный вывод, который заставляет модель вернуть JSON по схеме, и проверку в коде ([модуль 04](../04-structured-output/basics.ru.md)). Если задачу решает правило или регулярное выражение, модель не нужна вовсе: она дороже, медленнее и вариативнее. Дообучение ([модуль 14](../14-fine-tuning/basics.ru.md)) имеет смысл, когда хорошего промпта уже недостаточно и накоплен размеченный набор данных.

## Попробуйте сами

1. Уберите из `CLEAR` фразу `If none fits, otherwise answer: other.`. Как изменятся результаты чёткого и чёткого с примерами промптов?
2. Замените в `CLEAR` `Answer with one word.` на `Answer briefly.`. Что покажет оценка?
3. Почему в сценарии оцениваются семь обращений, а не одно?

<details>
<summary>Ответы</summary>

1. Чёткий промпт упадёт до `5/7`, с примерами — до `6/7`: для «Thanks, great service!» и «I want my money back» вместо «other» по умолчанию выбирается «question». Правило для неясного случая — часть промпта, а не украшение.
2. Во всех трёх строках `correct 0/7, unparsable 7`: без явного формата модель отвечает фразой, и `parse` её не принимает. Даже хорошие примеры не спасают, если формат не задан.
3. Один случай не отличает хороший промпт от удачного совпадения, а на наборе видно и неразбираемые ответы, и граничные категории. Набор также нужен, чтобы заметить регрессию при следующем изменении промпта.

</details>

## Итоги

- Промпт состоит из роли, задачи, формата, правила для неясного, примеров и данных в тегах.
- Формат ответа задаётся явно, а код разбирает его и отвергает неразбираемое.
- Примеры показывают границы категорий лучше описаний.
- Качество промпта измеряют на наборе случаев, а не на одном запуске.
- Если задачу решает код, модель не используют.

**Дальше:** до сих пор модель была заглушкой, а промпт — списком сообщений. Как выглядит настоящий запрос: роли, параметры, потоковый ответ, лимиты и стоимость — в модуле [«Работа с API»](../03-llm-apis/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [01 · Как работают LLM](../01-how-llms-work/overview.ru.md)

## Источники

- [Prompt engineering overview — Anthropic](https://docs.anthropic.com/en/docs/build-with-claude/prompt-engineering/overview)
- [Language Models are Few-Shot Learners (Brown et al., 2020)](https://arxiv.org/abs/2005.14165)
