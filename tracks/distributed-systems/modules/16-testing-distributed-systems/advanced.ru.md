---
title: "Тестирование распределённых систем: продвинутая теория"
lang: ru
track: distributed-systems
kind: module
doc: advanced
slug: 16-testing-distributed-systems
part: 3
tags: [testing, linearizability, jepsen, deterministic-simulation, fault-injection, model-checking, tla-plus, idempotency]
versions: "Python 3.14"
status: draft
updated: 2026-12-16
---

# Тестирование распределённых систем: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Сокращение расписания

Длинную трассу трудно отлаживать. **Shrinking** убирает события, без которых ошибка сохраняется.

```python
def apply(events):
    """Replays a schedule of faults against the buggy (non-deduplicating) server."""
    return sum({"ok": 1, "lost_request": 0, "lost_reply": 1, "duplicate": 2}[f] for _, f in events)

def violates(events):
    return apply(events) != len({r for r, f in events if f in ("ok", "duplicate")})

def shrink(events):
    i = 0
    while i < len(events):
        smaller = events[:i] + events[i + 1:]
        if violates(smaller):
            events = smaller                           # the event was not needed to fail
        else:
            i += 1
    return events

long_run = [(0, "ok"), (1, "lost_request"), (1, "lost_reply"), (1, "ok"), (2, "ok"), (3, "duplicate")]
print(shrink(long_run))
```

```text
[(3, 'duplicate')]
```

Из шести событий осталось одно — дубликат. Так работают библиотеки property-based testing (Hypothesis, FsCheck).

## Проверка модели

Вместо случайных прогонов можно перебрать **все** достижимые состояния маленькой модели. Два процесса берут блокировку «проверить, потом установить».

```python
def explore(check_then_set_atomic):
    """Exhaustive search over all interleavings of two processes taking a lock."""
    start = (False, "idle", "idle")                    # (lock, pc of P0, pc of P1)
    seen, frontier = {start}, [(start, [])]
    while frontier:
        (lock, *pcs), path = frontier.pop(0)           # breadth first: the shortest counterexample
        if pcs == ["critical", "critical"]:
            return len(seen), path
        for i in (0, 1):
            new_lock, new_pcs, pc = lock, list(pcs), pcs[i]
            if pc == "idle" and not lock:
                new_pcs[i] = "critical" if check_then_set_atomic else "saw_free"
                new_lock = check_then_set_atomic or lock
            elif pc == "saw_free":
                new_pcs[i], new_lock = "critical", True
            elif pc == "critical":
                new_pcs[i], new_lock = "idle", False
            else:
                continue
            state = (new_lock, *new_pcs)
            if state not in seen:
                seen.add(state); frontier.append((state, path + [f"P{i}:{pc}->{new_pcs[i]}"]))
    return len(seen), None

print("check-then-set:", explore(False))
print("atomic:        ", explore(True))
```

```text
check-then-set: (9, ['P0:idle->saw_free', 'P1:idle->saw_free', 'P0:saw_free->critical', 'P1:saw_free->critical'])
atomic:         (3, None)
```

Перебор в ширину нашёл кратчайший контрпример: оба увидели свободную блокировку и вошли. Атомарный вариант не имеет такого состояния. Так же работает **TLA+** с проверяющей программой TLC: вы описываете состояния, переходы и инварианты. ⚠️ TLA+ здесь не запускался.

## Почему случайных прогонов мало

```python
def found_within(p, runs):
    return 1 - (1 - p) ** runs

for p in (0.1, 0.001, 0.00001):
    print(f"bug probability per run {p}: found in 1000 runs with chance {found_within(p, 1000):.3f}")
```

```text
bug probability per run 0.1: found in 1000 runs with chance 1.000
bug probability per run 0.001: found in 1000 runs with chance 0.632
bug probability per run 1e-05: found in 1000 runs with chance 0.010
```

Ошибку с вероятностью `10⁻⁵` тысяча прогонов почти наверняка пропустит. Поэтому увеличивают вероятность редких событий: частые потери и перезапуски, короткие таймауты, разрывы в неудобные моменты.

## Инъекция сбоев

| Что ломать | Чем |
|---|---|
| Сеть: разрыв, задержка, потеря | `tc netem`, `iptables`, Toxiproxy ⚠️ |
| Процесс: падение, пауза | `kill -9`, `SIGSTOP` |
| Диск: ошибки, переполнение, потеря несинхронизированного | подмена файловой системы ⚠️ |
| Часы | сдвиг и скачки времени |

Пауза процесса часто полезнее убийства: узел возвращается, не зная, что прошло время, и действует по устаревшей аренде.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- Herlihy, Wing. Linearizability: A Correctness Condition for Concurrent Objects, ACM TOPLAS 1990
- Jepsen: consistency models and analyses (jepsen.io/consistency)
- Zhou et al. FoundationDB: A Distributed Unbundled Transactional Key Value Store, SIGMOD 2021
- Newcombe et al. How Amazon Web Services Uses Formal Methods, CACM 2015
- Yuan et al. Simple Testing Can Prevent Most Critical Failures, OSDI 2014
