---
title: "Упражнения: расследование инцидентов"
lang: ru
track: observability
kind: module
doc: exercises
slug: 15-incident-response
part: 3
tags: [observability, incidents, postmortem, on-call, runbook]
status: draft
updated: 2026-12-16
---

# Упражнения: расследование инцидентов

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Окно

Посчитайте долю ошибок до 14:17 и после.

<details><summary>Подсказка</summary>

Фильтр по времени.

</details>

<details><summary>Решение</summary>

```python
before = [r for r in records if r["time"][:5] < "14:17"]
print(sum(r["status"] == 500 for r in before) / len(before))
```

</details>

## 2. Runbook

Набросайте runbook для алерта о доле ошибок.

<details><summary>Подсказка</summary>

Проверки и действия.

</details>

<details><summary>Решение</summary>

Открыть дашборд ошибок; разбить по версии и эндпоинту; проверить последнюю выкатку; при совпадении — откат командой релиза; подтвердить по SLI.

</details>

## 3. Постмортем

Какое действие предотвратит повтор?

<details><summary>Подсказка</summary>

Где это можно было поймать?

</details>

<details><summary>Решение</summary>

Постепенная выкатка с автоматическим откатом по доле ошибок и тест на обнаруженный `NullReferenceException`.

</details>
