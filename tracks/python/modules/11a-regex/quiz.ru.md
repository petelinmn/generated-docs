---
title: "Квиз: Регулярные выражения"
lang: ru
track: python
kind: module
doc: quiz
slug: 11a-regex
part: 1
tags: [python, regex, text-processing]
versions: "Python 3.13"
status: draft
updated: 2026-12-29
---

# Квиз: Регулярные выражения

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что выведет `re.match(r"\d+", "id 42")`?

<details><summary>Ответ</summary>

`None`: `match` ищет только с начала.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Зачем префикс `r`?

- A) делает поиск регистронезависимым
- B) отключает обработку escape-последовательностей в строке Python
- C) компилирует шаблон
- D) ищет справа налево

<details><summary>Ответ</summary>

**B.**

</details>

## 3. 🟢 Что вернёт `re.split(r"([;,])", "a,b;c")`?

<details><summary>Ответ</summary>

```text
['a', ',', 'b', ';', 'c']
```

Захваченные разделители остаются.

</details>

## 4. 🟢 Как проверить, что вся строка — номер?

<details><summary>Ответ</summary>

`re.fullmatch`.

</details>

## 5. 🟡 Что выведет `re.findall(r"<.+>", "<a><b>")`?

<details><summary>Ответ</summary>

```text
['<a><b>']
```

Жадный `+`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Выберите верное

- [ ] A) `DOTALL` заставляет `.` совпадать с `\n`.
- [ ] B) `MULTILINE` меняет смысл `.`.
- [ ] C) `re.escape` нужен для чужого текста в шаблоне.
- [ ] D) `(a+)+$` работает за линейное время.

<details><summary>Ответ</summary>

**A, C.**

</details>

## 7. 🟡 Как удвоить все числа в строке?

<details><summary>Ответ</summary>

`re.sub` с функцией замены.

</details>

## 8. 🔴 Найдите ошибку: `re.match(r"^\d+$", value)` для проверки ввода.

<details><summary>Ответ</summary>

Пропустит `"42\n"` и нецифры ASCII. Нужен `re.fullmatch(r"[0-9]+", value)`.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Что выведет `re.findall(r"(ab)+", "ababab")`?

<details><summary>Ответ</summary>

```text
['ab']
```

</details>

## 10. 🔴 Почему `(a+)+$` опасен?

<details><summary>Ключевые пункты ответа</summary>

- много способов разделить одни и те же символы;
- при неудаче перебираются все;
- время растёт экспоненциально.

</details>
