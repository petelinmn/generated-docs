---
title: "Регулярные выражения: экспертная теория"
lang: ru
track: python
kind: module
doc: expert
slug: 11a-regex
part: 1
tags: [python, regex, text-processing]
versions: "Python 3.13"
status: draft
updated: 2026-12-29
---

# Регулярные выражения: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

`re.compile` разбирает шаблон в байт-код, который исполняет движок с возвратами (backtracking). Поэтому возможны обратные ссылки и lookaround, но нет гарантии линейного времени, как у автоматных движков (RE2). Функции модуля кэшируют недавно скомпилированные шаблоны, так что `compile` — вопрос читаемости и накладных расходов на поиск в кэше.

## Справочник

| Конструкция | Значение |
|---|---|
| `(?P<n>…)`, `(?P=n)` | именованная группа и ссылка на неё |
| `(?=…)`, `(?!…)` | просмотр вперёд |
| `(?<=…)`, `(?<!…)` | просмотр назад, фиксированной длины |
| `(?>…)`, `*+`, `++`, `?+` | атомарная группа, possessive |
| `\1` | обратная ссылка |
| `\g<name>` | группа в строке замены |
| `(?i)`, `(?i:…)` | флаг в шаблоне |
| `\A`, `\Z` | начало и конец всей строки |

Функции: `compile`, `search`, `match`, `fullmatch`, `findall`, `finditer`, `sub`, `subn`, `split`, `escape`, `purge`.

## Подвохи

### `$` и перевод строки

```python
print(bool(re.match(r"^\d+$", "42\n")), bool(re.fullmatch(r"\d+", "42\n")))
```

```text
True False
```

### `\d` — любые цифры Юникода

```python
print(re.findall(r"\d", "4\u0665"), re.findall(r"\d", "4\u0665", re.ASCII))
```

```text
['4', '٥'] ['4']
```

### `findall` с группами

```python
print(re.findall(r"(?:ab)+", "ababab"), re.findall(r"(ab)+", "ababab"))
print(re.findall(r"(\w)\1", "coffee book"))
```

```text
['ababab'] ['ab']
['f', 'e', 'o']
```

Возвращаются группы, а не всё совпадение; повторённая группа хранит последнее значение.

### Пустые совпадения

```python
print(re.findall(r"x*", "axxb"))
```

```text
['', 'xx', '', '']
```

### Несработавшая группа

```python
m = re.search(r"(?P<a>x)?y", "y")
print(m["a"], m.groupdict(default="-"))
```

```text
None {'a': '-'}
```

## Пример code review

```python
def is_order_id(value):
    return re.match("[A-Z]-\d+", value)
```

Замечания: не raw-строка (`\d` — недопустимый escape с предупреждением); `match` пропустит `A-1; DROP`; возвращается `Match`, а не `bool`.

```python
ORDER_ID = re.compile(r"[A-Z]-[0-9]{1,10}")

def is_order_id(value: str) -> bool:
    return ORDER_ID.fullmatch(value) is not None
```

## Чек-лист code review

- [ ] Raw-строка.
- [ ] Проверка формата — `fullmatch`.
- [ ] Нет вложенных квантификаторов на чужом вводе.
- [ ] Чужой текст экранирован `re.escape`.
- [ ] `None` обработан.
- [ ] Для HTML и JSON не используется regex.

## Компромиссы и альтернативы

`re` удобен и встроен; сторонний `regex` даёт больше возможностей; RE2-привязки гарантируют линейное время ценой отсутствия обратных ссылок. Для настоящих грамматик берут парсер (`lark`, `pyparsing`).

## Вопросы с собеседований

**1. `match` против `search`?**

<details><summary>Ответ</summary>

Только начало против любой позиции.

</details>

**2. Что значит жадность?**

<details><summary>Ответ</summary>

Квантификатор берёт максимум и отдаёт назад при неудаче.

</details>

**3. Что такое ReDoS?**

<details><summary>Ответ</summary>

Зависание из-за экспоненциального перебора.

</details>

**4. Зачем `(?:…)`?**

<details><summary>Ответ</summary>

Сгруппировать без захвата.

</details>

**5. Что вернёт `findall` с двумя группами?**

<details><summary>Ответ</summary>

Список кортежей.

</details>

**6. Почему raw-строка?**

<details><summary>Ответ</summary>

Чтобы обратные слэши дошли до `re`.

</details>

**7. Можно ли разобрать HTML?**

<details><summary>Ответ</summary>

Надёжно — нет: вложенность.

</details>

**8. Что делает `MULTILINE`?**

<details><summary>Ответ</summary>

`^` и `$` действуют для каждой строки.

</details>

**9. Что такое атомарная группа?**

<details><summary>Ответ</summary>

Не возвращает захваченное при откате.

</details>

**10. Как безопасно вставить строку пользователя?**

<details><summary>Ответ</summary>

`re.escape`.

</details>

## Шпаргалка

- `r""`, `fullmatch`, именованные группы.
- `+?` или `[^x]+` против жадности.
- Без `(a+)+`.

## Связанные материалы

- [Производительность](../18-performance/expert.ru.md)

## Источники

- [re module](https://docs.python.org/3/library/re.html)
- [What's New in Python 3.11: re](https://docs.python.org/3/whatsnew/3.11.html#re)
