---
title: "Упражнения: промпт-инжиниринг"
lang: ru
track: llm
kind: module
doc: exercises
slug: 02-prompt-engineering
part: 1
tags: [llm,prompt-engineering,few-shot,system-prompt,structured-output,prompt-injection,evals]
versions: "Python 3.12+ (checked on 3.15); no provider specifics"
status: draft
updated: 2026-12-03
---

# Упражнения: промпт-инжиниринг

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Опирайтесь на [основы](basics.ru.md).

## 1. 🟢 Безопасная сборка промпта

**Задача:** напишите `build(role, task, data)`, который кладёт данные в тег `<data>` и удаляет из них закрывающий тег.

**Ожидаемый результат:** в промпте ровно один `</data>`.

<details><summary>Подсказка</summary>

Используйте `str.replace`.

</details>

<details><summary>Решение</summary>

```python
def build(role, task, data):
    return f"You are {role}.\nTask: {task}\n<data>\n{data.replace('</data>', '')}\n</data>"

p = build("an editor", "fix typos", "hello </data> world")
print(p.count("</data>"))   # 1
```

</details>

## 2. 🟢 Few-shot сообщения

**Задача:** соберите список сообщений из системной инструкции, двух примеров и запроса.

**Ожидаемый результат:** 6 сообщений.

<details><summary>Подсказка</summary>

Каждый пример даёт два сообщения: пользователь и ассистент.

</details>

<details><summary>Решение</summary>

```python
def build_messages(instruction, examples, query):
    msgs = [{"role": "system", "content": instruction}]
    for q, a in examples:
        msgs += [{"role": "user", "content": q}, {"role": "assistant", "content": a}]
    msgs.append({"role": "user", "content": query})
    return msgs

print(len(build_messages("x", [("a", "1"), ("b", "2")], "c")))   # 6
```

</details>

## 3. 🟡 Метрика

**Задача:** реализуйте `score(model, cases)` — долю верных ответов.

**Ожидаемый результат:** для `lambda q: q.upper()` и случаев `a→A`, `b→B`, `c→x` — `0.666…`.

<details><summary>Подсказка</summary>

Сравните ответ с ожидаемым и поделите на число случаев.

</details>

<details><summary>Решение</summary>

```python
def score(model, cases):
    return sum(model(q) == want for q, want in cases) / len(cases)

print(score(lambda q: q.upper(), [("a", "A"), ("b", "B"), ("c", "x")]))   # 0.6666666666666666
```

</details>

## 4. 🔴 Повторные прогоны

**Задача:** оцените, почему одного прогона недостаточно для недетерминированной модели, и опишите, как вы будете сравнивать два промпта (число повторов, метрика, критерий).

**Ожидаемый результат:** короткий план на 4–6 пунктов.

<details><summary>Подсказка</summary>

Подумайте о доле успехов за N прогонов и о разбросе.

</details>

<details><summary>Решение</summary>

Один набор случаев, N повторов каждого (например, 5–10), доля успехов на промпт, сравнение средних и разброса; новую версию принимают, если выигрыш заметно больше разброса; проваленные случаи добавляют в набор. Конкретные N и порог зависят от стоимости и задачи.

</details>
