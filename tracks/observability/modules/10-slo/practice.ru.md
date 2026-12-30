---
title: "Практикум: SLI, SLO и бюджет ошибок"
lang: ru
track: observability
kind: module
doc: practice
slug: 10-slo
part: 2
tags: [observability, sli, slo, error-budget, burn-rate]
versions: "Prometheus 3.17, Alertmanager 0.35, OpenTelemetry Python 1.46, Collector 0.167"
status: draft
updated: 2026-12-30
---

# Практикум: SLI, SLO и бюджет ошибок

🌐 **Русский** · [English](practice.en.md)

Расчёт бюджета ошибок и допустимого простоя. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Нужны: Python 3.13+.

```bash
mkdir obs-practice && cd obs-practice   # папка для файлов практикума
python -m venv .venv                    # Windows: py -m venv .venv
source .venv/Scripts/activate           # Linux, WSL, macOS: source .venv/bin/activate
```

## Часть 1. Бюджет ошибок

`budget.py`:

```bash
cat > budget.py <<'EOF'
SLO = 0.999                       # 99.9% of requests succeed over 30 days
requests, failed = 12_000_000, 4_800

allowed = requests * (1 - SLO)
print(f"budget: {allowed:.0f} failed requests, used {failed / allowed:.0%}")
print(f"availability: {1 - failed / requests:.4%}")

for target in (0.99, 0.999, 0.9999):
    print(f"{target:.2%} -> {30 * 24 * 60 * (1 - target):7.1f} minutes of full outage per 30 days")

for error_ratio in (0.001, 0.006, 0.0144):
    burn = error_ratio / (1 - SLO)
    print(f"error ratio {error_ratio:.2%}: burn rate {burn:4.1f}, budget gone in {30 / burn:5.1f} days")
EOF
```

```bash
python budget.py
```

```text
budget: 12000 failed requests, used 40%
availability: 99.9600%
99.00% ->   432.0 minutes of full outage per 30 days
99.90% ->    43.2 minutes of full outage per 30 days
99.99% ->     4.3 minutes of full outage per 30 days
error ratio 0.10%: burn rate  1.0, budget gone in  30.0 days
error ratio 0.60%: burn rate  6.0, budget gone in   5.0 days
error ratio 1.44%: burn rate 14.4, budget gone in   2.1 days
```

**Проверка:** Каждая следующая девятка сокращает допустимый простой в десять раз.

## Убрать за собой

```bash
deactivate
cd .. && rm -r obs-practice
```

## Связанные материалы

- [SLI, SLO и бюджет ошибок](overview.ru.md)
