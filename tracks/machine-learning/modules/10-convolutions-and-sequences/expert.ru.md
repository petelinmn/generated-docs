---
title: "Свёртки и последовательности: экспертная теория"
lang: ru
track: machine-learning
kind: module
doc: expert
slug: 10-convolutions-and-sequences
part: 3
tags: [machine-learning, neural-networks, convolution, attention, transformer]
versions: "Python 3.13; NumPy 2.6"
status: draft
updated: 2026-12-30
---

# Свёртки и последовательности: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Сложность

Внимание сравнивает каждую пару: время и память растут квадратично с длиной. Отсюда ограничения контекста и приёмы: окна, разрежённое внимание, FlashAttention, кэш ключей и значений при генерации.

## Эквивариантность

Свёртка эквивариантна сдвигу: сдвинули вход — сдвинулась карта. Пулинг даёт приближённую инвариантность. Поворот и масштаб этим не покрываются.

## Почему делить на √d

Скалярное произведение векторов с независимыми компонентами имеет дисперсию порядка `d`; без деления softmax насыщается.

## Позиции

Синусоидальные, обучаемые, вращательные (RoPE).

## Подвохи

- «Свёртка» в библиотеках — на самом деле взаимная корреляция (ядро не переворачивается).
- Batch norm ведёт себя иначе при маленьких пакетах.
- Веса внимания не равны важности для ответа.
- Токен — не слово.

## Компромиссы

CNN дешевле и лучше при малых данных; трансформеры выигрывают на больших объёмах.

> ⚠️ Проверить: сравнительные утверждения об архитектурах основаны на литературе и не проверялись запуском.

## Code review

Плохо:

```python
scores = q @ k.transpose(-2, -1)
weights = scores.softmax(dim=-1) * causal_mask
```

Замечания: нет деления на `√d`; маска после softmax нарушает сумму 1.

Лучше:

```python
scores = q @ k.transpose(-2, -1) / q.shape[-1] ** 0.5
weights = scores.masked_fill(~causal_mask, float("-inf")).softmax(dim=-1)
```

## Чек-лист code review

- Порядок осей и формы?
- Маски до softmax?
- Те же нормализация и размер, что у предобученной модели?

## Вопросы с собеседований

**1. Почему свёртки экономят параметры?**

<details><summary>Ответ</summary>

Один фильтр для всех положений.

</details>

**2. Что такое receptive field?**

<details><summary>Ответ</summary>

Область входа, влияющая на значение.

</details>

**3. Зачем пулинг?**

<details><summary>Ответ</summary>

Уменьшить карту и расширить обзор.

</details>

**4. Что такое Q, K, V?**

<details><summary>Ответ</summary>

Запрос, ключ, значение — проекции входа.

</details>

**5. Зачем делить на √d?**

<details><summary>Ответ</summary>

Чтобы softmax не насыщался.

</details>

**6. Зачем позиции?**

<details><summary>Ответ</summary>

Внимание не различает порядок.

</details>

**7. Что такое causal mask?**

<details><summary>Ответ</summary>

Запрет смотреть в будущее.

</details>

**8. Чем LSTM лучше простой RNN?**

<details><summary>Ответ</summary>

Вентили помогают помнить долго.

</details>

**9. Что такое остаточная связь?**

<details><summary>Ответ</summary>

Вход блока прибавляется к его выходу.

</details>

**10. Сложность внимания?**

<details><summary>Ответ</summary>

Квадратичная по длине.

</details>

**11. Много голов — зачем?**

<details><summary>Ответ</summary>

Разные виды связей.

</details>

## Шпаргалка

- Картинки — свёртки; текст — внимание и позиции; готовая модель.

## Связанные материалы

- [Нейросети](../09-neural-networks/overview.ru.md)

## Источники

- [RoFormer: Rotary position embedding](https://arxiv.org/abs/2104.09864)
- [PyTorch: scaled_dot_product_attention](https://docs.pytorch.org/docs/stable/generated/torch.nn.functional.scaled_dot_product_attention.html)
