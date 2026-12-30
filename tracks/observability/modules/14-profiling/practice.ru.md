---
title: "Практикум: Непрерывное профилирование"
lang: ru
track: observability
kind: module
doc: practice
slug: 14-profiling
part: 3
tags: [observability, profiling, cpu, memory, flame-graph]
versions: "Python 3.15, .NET 11"
status: draft
updated: 2026-12-30
---

# Практикум: Непрерывное профилирование

🌐 **Русский** · [English](practice.en.md)

Профиль CPU показывает, куда уходит время. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Нужны: Python 3.13+.

```bash
mkdir obs-practice && cd obs-practice   # папка для файлов практикума
python -m venv .venv                    # Windows: py -m venv .venv
source .venv/Scripts/activate           # Linux, WSL, macOS: source .venv/bin/activate
```

## Часть 1. Профиль CPU

`cpu.py`:

```bash
cat > cpu.py <<'EOF'
import cProfile
import pstats


def normalize(name):
    return name.strip().lower()


def find_duplicates_slow(names):
    result = []
    for i, name in enumerate(names):
        if normalize(name) in [normalize(n) for n in names[:i]]:     # rebuilt on every step
            result.append(name)
    return result


def find_duplicates_fast(names):
    seen, result = set(), []
    for name in names:
        key = normalize(name)
        if key in seen:
            result.append(name)
        seen.add(key)
    return result


names = [f" User{i % 900} " for i in range(1000)]
for function in (find_duplicates_slow, find_duplicates_fast):
    profile = cProfile.Profile()
    found = len(profile.runcall(function, names))
    calls = sum(v[1] for k, v in pstats.Stats(profile).stats.items() if k[2] == "normalize")
    print(f"{function.__name__}: {found} duplicates, normalize called {calls:,} times")
EOF
```

```bash
python cpu.py
```

```text
find_duplicates_slow: 100 duplicates, normalize called 500,500 times
find_duplicates_fast: 100 duplicates, normalize called 1,000 times
```

**Проверка:** Оба варианта находят одни и те же дубликаты, но медленный вызывает `normalize` в 500 раз чаще: это видно по счётчику вызовов из профиля.

## Убрать за собой

```bash
deactivate
cd .. && rm -r obs-practice
```

## Связанные материалы

- [Непрерывное профилирование](overview.ru.md)
