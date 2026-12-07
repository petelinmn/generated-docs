---
title: "Упражнения: Мониторинг и резервные копии"
lang: ru
track: opensearch
kind: module
doc: exercises
slug: 12-monitoring-and-snapshots
part: 3
tags: [opensearch, monitoring, snapshots, backup, slow-log]
versions: "OpenSearch 3.10.1"
status: draft
updated: 2026-12-07
---

# Упражнения: Мониторинг и резервные копии

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Незелёные индексы

**Задача:** выведите здоровье всех обычных индексов.

**Ожидаемый результат:** список строк.

<details><summary>Подсказка</summary>

`cat.indices`.

</details>

<details><summary>Решение</summary>

```python
rows = client.cat.indices(format="json", h="index,health")
print(sorted((r["index"], r["health"]) for r in rows if not r["index"].startswith((".", "top_queries"))))
```

```text
[('orders', 'green'), ('restored-orders', 'green')]
```

</details>

## 2. Проверка восстановления

**Задача:** сравните число документов в снимке-восстановлении и ожидаемое.

**Ожидаемый результат:** `True`.

<details><summary>Подсказка</summary>

восстановите под новым именем.

</details>

<details><summary>Решение</summary>

```python
client.snapshot.restore(repository="local", snapshot="snap-2", params={"wait_for_completion": "true"},
                        body={"indices": "orders", "rename_pattern": "(.+)", "rename_replacement": "check-$1"})
print(client.count(index="check-orders")["count"] == client.count(index="orders")["count"])
client.indices.delete(index="check-orders")
```

```text
True
```

</details>

## 3. Порог диска

**Задача:** посчитайте долю занятого места и сравните с 85%.

**Ожидаемый результат:** логическое значение.

<details><summary>Подсказка</summary>

`nodes.stats(metric="fs")`.

</details>

<details><summary>Решение</summary>

```python
fs = next(iter(client.nodes.stats(metric="fs")["nodes"].values()))["fs"]["total"]
used = 1 - fs["available_in_bytes"] / fs["total_in_bytes"]
print(isinstance(used > 0.85, bool))
```

```text
True
```

</details>
