---
title: "02 · Плейлист пользователя"
lang: ru
track: python
kind: code-review
doc: task
slug: 02-playlist
part: 1
tags: [code-review]
versions: "Python 3.12+"
status: draft
updated: 2026-12-16
---


# 02 · Плейлист пользователя 🟢

🌐 **Русский** · [English](02-playlist.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Музыкальный сервис добавляет плейлисты. Требования:

- У каждого пользователя свой список треков; новый плейлист пуст, если треки не переданы.
- `add` добавляет трек в конец.
- `remove_short` удаляет **все** треки короче заданной длительности.
- `by_duration` возвращает треки по возрастанию длительности и **не меняет** порядок в самом плейлисте.

## Код

`playlist.py`:

```python
from dataclasses import dataclass


@dataclass
class Track:
    title: str
    seconds: int


class Playlist:
    history = []

    def __init__(self, owner: str, tracks: list[Track] = []):
        self.owner = owner
        self.tracks = tracks

    def add(self, track: Track) -> None:
        self.tracks.append(track)
        self.history.append(track.title)

    def remove_short(self, min_seconds: int) -> None:
        for track in self.tracks:
            if track.seconds < min_seconds:
                self.tracks.remove(track)

    def by_duration(self) -> list[Track]:
        self.tracks.sort(key=lambda t: t.seconds)
        return self.tracks

    def total_seconds(self) -> int:
        return sum(t.seconds for t in self.tracks)
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**4 проблемы:** 2 блокера и 2 важные. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 11 · блокер · история общая для всех пользователей**

`history` объявлен в теле класса, значит это один список на все экземпляры. `self.history.append` не создаёт атрибут экземпляра, а меняет общий. Пользователи видят чужую историю. Инициализируй список в `__init__`.

**Комментарий к PR:** «`history` — атрибут класса, он общий. Перенеси в `__init__`»

</details>

<details><summary>Проблема 2</summary>

**Строка 13 · блокер · изменяемое значение по умолчанию**

Значение по умолчанию вычисляется один раз, при определении функции. Все плейлисты без явного списка получают один и тот же. Пиши `None` и создавай список внутри; заодно копируй переданный список, чтобы внешний код не менял плейлист.

**Комментарий к PR:** «Изменяемый дефолт: треки утекают между пользователями»

</details>

<details><summary>Проблема 3</summary>

**Строка 24 · важно · удаление из списка во время обхода**

Итератор списка идёт по индексам. После `remove` элементы сдвигаются, и следующий пропускается: из двух коротких подряд останется один. Построй новый список: `[t for t in self.tracks if t.seconds >= min_seconds]`.

**Комментарий к PR:** «Соседние короткие треки пропускаются. Нужна фильтрация в новый список»

</details>

<details><summary>Проблема 4</summary>

**Строка 27 · важно · геттер переставляет треки**

`list.sort` сортирует на месте, а по требованию порядок плейлиста не меняется. Нужно `sorted(...)`: он возвращает новый список, и вызывающий код не получает ссылку на внутренний.

**Комментарий к PR:** «`by_duration` ломает порядок плейлиста: используй `sorted`»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 31.** `sum` с генераторным выражением без квадратных скобок — нормально: промежуточный список не нужен. Для пустого плейлиста результат `0`.

</details>

<details><summary>Замечания вне счёта</summary>

`Track` можно сделать `frozen=True`. `owner` нигде не используется. Нет тестов.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/playlist.py](code/fixed/playlist.py), [code/tests/test_playlist.py](code/tests/test_playlist.py).

```bash
cd tracks/python/code-review/code
python -m pytest tests/test_playlist.py
```

</details>

<details><summary>Связанные материалы</summary>

- [ООП](../modules/05-oop/overview.ru.md)
- [Типы и структуры данных](../modules/02-types-and-data-structures/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [Default argument values](https://docs.python.org/3/tutorial/controlflow.html#default-argument-values)
- [Class and instance variables](https://docs.python.org/3/tutorial/classes.html#class-and-instance-variables)

</details>
