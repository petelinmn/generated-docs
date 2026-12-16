---
title: "Дискретная математика и теория вычислений"
lang: ru
track: theory-of-computation
kind: track
doc: overview
slug: theory-of-computation
tags: [computer-science, discrete-math, automata, computability]
versions: "Python 3.12+"
default_level: 4
status: draft
updated: 2026-12-08
---

# Дискретная математика и теория вычислений

🌐 **Русский** · [English](overview.en.md)

## Коротко

Дискретная математика даёт язык, на котором формулируют и доказывают свойства программ, а теория вычислений отвечает, что вообще можно вычислить и какой ценой. Трек идёт от логики и множеств к автоматам, машинам Тьюринга и классам P и NP. Практический результат — понимать, почему регулярным выражением не разобрать вложенные скобки и когда искать точное быстрое решение бессмысленно.

**Пререквизиты:** школьная математика.

Незнакомые понятия объяснены в [словаре терминов](glossary.ru.md): на сайте они подсвечены в тексте, по клику открывается подсказка.

## Окружение

| Что | Инструмент |
|---|---|
| Язык примеров | Python 3.12+ |
| Менеджер проектов | [uv](https://docs.astral.sh/uv/) |
| Код модуля | `code/`: `examples/exNN_name.py`, `solutions/`, `tests/test_*.py` |
| Запустить все тесты модуля | `uv run pytest` в `code/` |
| Запустить один пример | `uv run python examples/ex01_name.py` |

## Дорожная карта

Прогресс изучения ведётся в [PROGRESS.md](../../PROGRESS.md). Уровень детализации модулей по умолчанию: **4** (теория и самопроверка), см. [уровни детализации](../../README.ru.md#уровни-детализации).

### Часть 1. Основы

- [01 · Логика и доказательства](modules/01-logic-and-proofs/overview.ru.md) — высказывания, предикаты, индукция, инварианты цикла
- [02 · Множества, отношения, функции](modules/02-sets-relations-functions/overview.ru.md) — операции, отношения эквивалентности и порядка, мощность
- [03 · Комбинаторика и вероятность](modules/03-combinatorics-and-probability/overview.ru.md) — перестановки, сочетания, принцип Дирихле, матожидание, парадокс дней рождения
- [04 · Теория графов](modules/04-graph-theory/overview.ru.md) — степени, деревья, пути Эйлера и Гамильтона, раскраски, планарность

### Часть 2. Продвинутые темы

- [05 · Теория чисел и криптография](modules/05-number-theory/overview.ru.md) — делимость, модульная арифметика, алгоритм Евклида, RSA
- [06 · Конечные автоматы и регулярные языки](modules/06-finite-automata/overview.ru.md) — DFA, NFA, регулярные выражения, лемма о накачке
- [07 · Контекстно-свободные языки](modules/07-context-free-languages/overview.ru.md) — грамматики, автоматы с магазинной памятью, неоднозначность

### Часть 3. Темы для опытных

- [08 · Машины Тьюринга и вычислимость](modules/08-turing-machines/overview.ru.md) — тезис Чёрча — Тьюринга, проблема остановки, теорема Райса
- [09 · Классы сложности](modules/09-complexity-classes/overview.ru.md) — P, NP, сведения, NP-полнота, PSPACE
- [10 · Что делать с трудными задачами](modules/10-coping-with-hardness/overview.ru.md) — приближённые алгоритмы, эвристики, параметризация, SAT-решатели

## Связанные треки

- [Алгоритмы и структуры данных](../algorithms/overview.ru.md) — применение: оценки сложности и графовые алгоритмы
- [Компиляторы](../compilers/overview.ru.md) — автоматы и грамматики на практике
- [Постквантовая криптография](../cryptography/modules/12-post-quantum/overview.ru.md)
- [Unity](../unity/overview.ru.md)

## Источники

- [MIT 6.042J Mathematics for Computer Science](https://ocw.mit.edu/courses/6-042j-mathematics-for-computer-science-spring-2015/)
- [MIT 18.404J Theory of Computation](https://ocw.mit.edu/courses/18-404j-theory-of-computation-fall-2020/)
- [Python: re](https://docs.python.org/3/library/re.html)
