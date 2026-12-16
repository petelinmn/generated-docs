---
title: "Упражнения: распределённая трассировка"
lang: ru
track: observability
kind: module
doc: exercises
slug: 07-distributed-tracing
part: 2
tags: [observability, tracing, spans, context-propagation, sampling]
status: draft
updated: 2026-12-16
---

# Упражнения: распределённая трассировка

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Атрибут

Добавьте номер заказа в span.

<details><summary>Подсказка</summary>

`set_attribute`.

</details>

<details><summary>Решение</summary>

```python
span.set_attribute("order.id", 42)
```
Атрибут с высокой кардинальностью в span допустим, в метке метрики — нет.

</details>

## 2. Очередь

Где вызвать `inject` и `extract` при работе с очередью?

<details><summary>Подсказка</summary>

Отправитель и получатель.

</details>

<details><summary>Решение</summary>

`inject(message.headers)` перед публикацией; `extract(message.headers)` в обработчике, затем span вида `CONSUMER` с этим контекстом.

</details>

## 3. Ошибки

Нужно хранить все ошибки и 5% остального. Как?

<details><summary>Подсказка</summary>

Где известен результат?

</details>

<details><summary>Решение</summary>

Tail sampling в Collector: политика по статусу `ERROR` плюс вероятностная 5%.

</details>
