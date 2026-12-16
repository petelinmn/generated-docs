---
title: "03 · Отчёт о продажах по дням"
lang: ru
track: python
kind: code-review
doc: task
slug: 03-daily-report
part: 1
tags: [code-review]
versions: "Python 3.12+"
status: draft
updated: 2026-12-16
---


# 03 · Отчёт о продажах по дням 🟢

🌐 **Русский** · [English](03-daily-report.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Нужна функция для отчёта. Требования:

- Вход — заказы: время создания (`datetime` с часовым поясом UTC) и сумма в копейках.
- Отчёт за период с `start` по `end`, **обе даты включительно**.
- Дни считаются по UTC.
- Результат — словарь «дата → сумма за день», дни по порядку. Заказы приходят в произвольном порядке.

## Код

`daily_report.py`:

```python
from datetime import date, datetime
from itertools import groupby

Order = tuple[datetime, int]


def daily_report(orders: list[Order], start: date, end: date) -> dict[date, int]:
    selected = filter(
        lambda o: o[0].date() >= start and o[0].date() < end,
        orders,
    )

    if not selected:
        return {}

    report = {}
    for day, group in groupby(selected, key=lambda o: o[0].date()):
        report[day] = sum(amount for _, amount in group)

    print(f"Orders in report: {len(list(selected))}")
    return report
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**4 проблемы:** 1 блокер, 2 важные и 1 мелочь. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 9 · важно · последний день не попадает в отчёт**

Обе даты включительные, а `< end` отбрасывает `end`. Нужно `start <= o[0].date() <= end`.

**Комментарий к PR:** «`end` должен входить в период»

</details>

<details><summary>Проблема 2</summary>

**Строка 13 · важно · проверка на пустоту не работает**

`filter` возвращает ленивый объект, а не список. Любой объект без `__bool__` и `__len__` истинен, поэтому условие никогда не выполняется. Если нужна проверка, сначала построй список.

**Комментарий к PR:** «`filter` всегда истинен — эта ветка мёртвая»

</details>

<details><summary>Проблема 3</summary>

**Строка 17 · блокер · `groupby` без сортировки теряет суммы**

`itertools.groupby` объединяет только соседние элементы с одинаковым ключом. Заказы идут вразнобой, один день образует несколько групп, и каждая **затирает** предыдущую в словаре. Отсортируй по ключу или накапливай в `defaultdict(int)`.

**Комментарий к PR:** «Блокер: суммы теряются, `groupby` требует отсортированного входа»

</details>

<details><summary>Проблема 4</summary>

**Строка 20 · мелочь · итератор уже исчерпан**

`filter` можно обойти один раз. После цикла `list(selected)` пуст, и в лог всегда пишется `0`.

**Комментарий к PR:** «Здесь всегда 0: итератор уже прочитан»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 9.** `.date()` у `datetime` с поясом возвращает дату в этом поясе. Входные значения по требованиям в UTC, поэтому дни считаются правильно. Если бы приходило локальное время, сначала понадобилось бы `astimezone(UTC)`.

</details>

<details><summary>Замечания вне счёта</summary>

`print` вместо `logging`; тип `Order` лучше сделать `NamedTuple`, чтобы не писать `o[0]`.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/daily_report.py](code/fixed/daily_report.py), [code/tests/test_daily_report.py](code/tests/test_daily_report.py).

```bash
cd tracks/python/code-review/code
python -m pytest tests/test_daily_report.py
```

</details>

<details><summary>Связанные материалы</summary>

- [Итераторы и генераторы](../modules/07-iterators-and-generators/overview.ru.md)
- [Comprehensions и функциональный стиль](../modules/08-comprehensions-and-functional/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [itertools.groupby](https://docs.python.org/3/library/itertools.html#itertools.groupby)
- [filter](https://docs.python.org/3/library/functions.html#filter)

</details>
