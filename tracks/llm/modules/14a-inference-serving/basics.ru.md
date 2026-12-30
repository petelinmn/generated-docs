---
title: "Инференс и сервинг моделей: базовая теория"
lang: ru
track: llm
kind: module
doc: basics
slug: 14a-inference-serving
part: 3
tags: [llm, inference, serving, vllm, continuous-batching, kv-cache]
versions: "vLLM (документация stable, декабрь 2026), Python 3.12+"
status: draft
updated: 2026-12-29
---

# Инференс и сервинг моделей: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [локальные модели](../11-local-models/basics.ru.md), [токены](../01-how-llms-work/basics.ru.md) · **Время:** ~1,5 ч

## О чём этот модуль

Модуль о локальных моделях запускал модель для себя. Здесь ею пользуется весь магазин: чат поддержки, разбор писем, описания товаров. К концу модуля читатель понимает, откуда берутся очереди и задержки, и чем сервер инференса отличается от простого запуска.

## Подготовка

Python 3.12+. Примеры — модели поведения сервера на чистом Python, GPU не нужен.

## Модель: лифт и такси

Такси везёт одного пассажира: просто, но дорого. Лифт берёт всех, кто ждёт, и на каждом этаже кто-то выходит, а кто-то заходит. Сервер инференса — лифт: этаж здесь — один шаг генерации, когда каждый активный запрос получает по токену.

```mermaid
flowchart LR
  Q["queue"] --> S["scheduler"]
  S --> B["batch: active requests"]
  B -->|one token each| B
  B -->|finished| R["response"]
  R -.->|free slot| S
```

## Статический и непрерывный батчинг

Статический батч берёт несколько запросов и не принимает новых, пока не закончит все. Непрерывный (continuous batching) освобождает место сразу.

```python
def static_batching(lengths: list[int], batch: int) -> int:
    """Steps when a batch must finish completely before the next one starts."""
    return sum(max(lengths[i:i + batch]) for i in range(0, len(lengths), batch))


def continuous_batching(lengths: list[int], batch: int) -> int:
    """Steps when a finished request is replaced at the next step."""
    queue, running, steps = list(lengths), [], 0
    while queue or running:
        while queue and len(running) < batch:
            running.append(queue.pop(0))
        running = [left - 1 for left in running if left > 1]
        steps += 1
    return steps


lengths = [100, 10, 10, 10, 100, 10, 10, 10]
total = sum(lengths)
for name, fn in [("static", static_batching), ("continuous", continuous_batching)]:
    steps = fn(lengths, 4)
    print(f"{name}: {steps} steps, slot usage {total / (steps * 4):.0%}")
```

```text
static: 200 steps, slot usage 32%
continuous: 110 steps, slot usage 59%
```

В статическом режиме три коротких ответа ждут одного длинного, а их места пустуют. Непрерывный режим занимает освободившееся место на следующем же шаге и проходит ту же работу почти вдвое быстрее. Это модель: она не учитывает обработку промпта и то, что шаг с большим батчем чуть дольше.

## Две фазы и две метрики

| Фаза | Что делает | Что ограничивает | Метрика |
|---|---|---|---|
| prefill | читает весь промпт | вычисления | TTFT — время до первого токена |
| decode | генерирует по токену | пропускная способность памяти | TPOT — время на токен |

Пользователь чата замечает TTFT и скорость появления текста; пакетный разбор писем — только токены в секунду.

## Когда использовать

| Вариант | Подходит | Не подходит |
|---|---|---|
| API провайдера | переменная нагрузка, нет команды эксплуатации | данные нельзя передавать |
| Ollama, llama.cpp | один-два пользователя, CPU или ноутбук | сотни запросов |
| сервер инференса (vLLM и др.) | постоянная нагрузка на GPU | редкие запросы |

## Попробуйте сами

<details>
<summary>Сделайте все длины равными 10. Чем будут отличаться режимы?</summary>

Ничем: оба сделают 20 шагов при полной загрузке. Выигрыш непрерывного батчинга — из-за разной длины.

</details>

<details>
<summary>Увеличьте размер батча до 8.</summary>

Оба режима ускорятся; в реальности предел задаёт память под KV-кэш.

</details>

## Ошибки новичка

- ❌ Мерить скорость одним запросом → ✅ нагрузочный тест с реальной конкуренцией.
- ❌ Выбирать GPU по размеру весов → ✅ оставить место под KV-кэш.
- ❌ Ставить сервер без лимита длины ответа → ✅ ограничивать `max_tokens`.

## Итоги

- Батчинг делит ускоритель между запросами.
- Непрерывный батчинг не заставляет короткие ждать длинных.
- TTFT и TPOT описывают разные вещи.

**Дальше:** сколько памяти нужно и как настраивать сервер — в [продвинутой теории](advanced.ru.md).

## Связанные материалы

- [Локальные модели](../11-local-models/advanced.ru.md)

## Источники

- [vLLM documentation](https://docs.vllm.ai/en/stable/)
- [Orca: continuous batching (OSDI '22)](https://www.usenix.org/conference/osdi22/presentation/yu)
