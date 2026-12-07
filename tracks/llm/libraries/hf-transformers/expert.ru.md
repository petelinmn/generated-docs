---
title: "Hugging Face Transformers: экспертная теория"
lang: ru
track: llm
kind: library
doc: expert
slug: hf-transformers
part: 2
tags: [transformers, tokenizer, generation, open-weight-models]
versions: "transformers 5.26.0, torch 2.15.0, SmolLM2-135M-Instruct"
status: draft
updated: 2026-12-07
---

# Hugging Face Transformers: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Параметры генерации

| Параметр | Смысл |
|---|---|
| `max_new_tokens` | предел новых токенов |
| `do_sample` | выборка вместо жадного выбора |
| `temperature`, `top_p`, `top_k`, `min_p` | форма распределения (при `do_sample=True`) |
| `num_beams` | beam search |
| `repetition_penalty`, `no_repeat_ngram_size` | против повторов |
| `eos_token_id`, `pad_token_id` | конец и заполнитель |
| `streamer`, `stopping_criteria` | поток и условия остановки |

Значения по умолчанию берутся из `generation_config.json` модели.

## Размер модели и память

```python
from common import model

params = sum(p.numel() for p in model.parameters())
print(f"{params / 1e6:.1f}M parameters")
print(f"{params * 4 / 1e9:.2f} GB at float32, {params * 2 / 1e9:.2f} GB at 16 bit")
print(model.config.num_hidden_layers, model.config.hidden_size, model.config.max_position_embeddings)
```

```text
134.5M parameters
0.54 GB at float32, 0.27 GB at 16 bit
30 576 8192
```

Это только веса: во время генерации память нужна ещё под KV-кэш, растущий с длиной контекста и размером батча.

## Устройства, точность, квантизация

| Настройка | Смысл |
|---|---|
| `dtype` | тип весов: `float32`, `float16`, `bfloat16`, `"auto"` |
| `device_map="auto"` | разложить модель по GPU и CPU (нужен `accelerate`) |
| `quantization_config` | 8 или 4 бита через `bitsandbytes` и другие |
| `attn_implementation` | реализация внимания: `sdpa`, `flash_attention_2`, `eager` |

В transformers 5 параметр типа называется `dtype`; в старом коде встречается `torch_dtype`.

> ⚠️ Проверить: GPU, `device_map` и квантизация здесь не запускались.

## Подвохи и безопасность

- Без `inference_mode` тратится память на градиенты.
- Base-модель не следует инструкциям: нужна instruct-версия.
- Padding справа портит генерацию в батче.
- `trust_remote_code=True` выполняет код из репозитория.
- Предпочитайте safetensors: pickle-файлы могут выполнять код при загрузке.
- Фиксируйте `revision` — содержимое репозитория может измениться.
- Жадный режим воспроизводим на одном железе, но не обязан совпадать между разными.

## Вопросы с собеседований

<details><summary>1. Что такое `Ġ` в токенах?</summary>

Метка пробела перед токеном.

→ [основы](basics.ru.md#токенизатор)

</details>

<details><summary>2. Зачем шаблон чата?</summary>

Модель обучена на своих маркерах ролей.

→ [основы](basics.ru.md#шаблон-чата)

</details>

<details><summary>3. Что возвращает `generate`?</summary>

Промпт и новые токены вместе.

→ [продвинутая](advanced.ru.md#generate)

</details>

<details><summary>4. Что такое logits?</summary>

Оценки токенов до softmax.

→ [продвинутая](advanced.ru.md#что-стоит-за-temperature)

</details>

<details><summary>5. С какой стороны дополнять при генерации?</summary>

Слева.

→ [продвинутая](advanced.ru.md#батчи-и-padding)

</details>

<details><summary>6. Когда действует `temperature`?</summary>

При `do_sample=True`.

→ [эксперт](expert.ru.md#параметры-генерации)

</details>

<details><summary>7. Что занимает память кроме весов?</summary>

KV-кэш.

→ [эксперт](expert.ru.md#размер-модели-и-память)

</details>

<details><summary>8. Что делает `device_map="auto"`?</summary>

Раскладывает слои по устройствам.

→ [эксперт](expert.ru.md#устройства-точность-квантизация)

</details>

<details><summary>9. Почему safetensors безопаснее pickle?</summary>

Не выполняет код при загрузке.

→ [эксперт](expert.ru.md#подвохи-и-безопасность)

</details>

<details><summary>10. Зачем `revision`?</summary>

Зафиксировать конкретную версию модели.

→ [эксперт](expert.ru.md#подвохи-и-безопасность)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [01 · Как работают LLM](../../modules/01-how-llms-work/overview.ru.md)
- [13 · Трансформер изнутри](../../modules/13-transformer-internals/overview.ru.md)
- [14 · Дообучение](../../modules/14-fine-tuning/overview.ru.md)
- [11 · Локальные модели](../../modules/11-local-models/overview.ru.md)
- [Ollama](../../libraries/ollama/overview.ru.md)

## Источники

- [Text generation](https://huggingface.co/docs/transformers/llm_tutorial)
- [Pipelines](https://huggingface.co/docs/transformers/pipeline_tutorial)
- [Chat templates](https://huggingface.co/docs/transformers/chat_templating)
- [Generation strategies](https://huggingface.co/docs/transformers/generation_strategies)
- [SmolLM2 model card](https://huggingface.co/HuggingFaceTB/SmolLM2-135M-Instruct)
