---
title: "Практикум: Масштаб и стоимость"
lang: ru
track: observability
kind: module
doc: practice
slug: 13-scaling-and-cost
part: 3
tags: [observability, cardinality, retention, long-term-storage, cost]
versions: "Prometheus 3.17, Alertmanager 0.35, OpenTelemetry Python 1.46, Collector 0.167, prometheus_client 0.27"
status: draft
updated: 2026-12-30
---

# Практикум: Масштаб и стоимость

🌐 **Русский** · [English](practice.en.md)

Как метки умножают число временных рядов. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Нужны: Python 3.13+.

```bash
mkdir obs-practice && cd obs-practice   # папка для файлов практикума
python -m venv .venv                    # Windows: py -m venv .venv
source .venv/Scripts/activate           # Linux, WSL, macOS: source .venv/bin/activate
pip install -q "prometheus-client==0.27.*"
```

## Часть 1. Кардинальность

`cardinality.py`:

```bash
cat > cardinality.py <<'EOF'
from prometheus_client import CollectorRegistry, Counter, generate_latest


def series(label_names, rows):
    registry = CollectorRegistry()
    counter = Counter("http_requests", "Requests", label_names, registry=registry)
    for row in rows:
        counter.labels(*[row[name] for name in label_names]).inc()
    text = generate_latest(registry).decode()
    return sum(line.startswith("http_requests_total") for line in text.splitlines())


rows = [{"method": ("GET", "POST")[i % 2], "status": ("200", "404", "500")[i % 3],
         "user_id": str(i % 5000), "path": f"/orders/{i % 2000}", "route": "/orders/{id}"}
        for i in range(30_000)]

for labels in (["method"], ["method", "status"], ["method", "status", "route"],
               ["method", "status", "path"], ["method", "status", "user_id"]):
    print(f"{'+'.join(labels):26}{series(labels, rows):6} series")
EOF
```

```bash
python cardinality.py
```

```text
method                         2 series
method+status                  6 series
method+status+route            6 series
method+status+path          6000 series
method+status+user_id      15000 series
```

**Проверка:** Метка с уникальными значениями увеличивает число рядов в тысячу раз.

## Убрать за собой

```bash
deactivate
cd .. && rm -r obs-practice
```

## Связанные материалы

- [Масштаб и стоимость](overview.ru.md)
