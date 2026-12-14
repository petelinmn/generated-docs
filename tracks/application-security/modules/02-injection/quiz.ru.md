---
title: "Квиз: инъекции"
lang: ru
track: application-security
kind: module
doc: quiz
slug: 02-injection
part: 1
tags: [security, application-security, injection, sql-injection, command-injection, ssti]
versions: ".NET 11, EF Core 10, Python 3.14"
status: draft
updated: 2026-12-14
---

# Квиз: инъекции

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что защищает от SQL-инъекции надёжнее всего?

- A) удаление кавычек из ввода
- B) параметризованный запрос
- C) проверка в браузере
- D) скрытие текста ошибок

<details><summary>Ответ</summary>

**B.** A ломает корректные данные и пропускает числовые контексты, C обходится, D не мешает слепой инъекции. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что выведет код, если в таблице пользователи alice и bob?

```python
evil = "' OR 1=1 --"
print(db.execute("SELECT name FROM users WHERE name = ?", (evil,)).fetchall())
```

<details><summary>Ответ</summary>

```text
[]
```

Значение сравнивается как строка. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Выбери безопасные способы запуска программы с вводом пользователя

- [ ] A) `subprocess.run(["ping", host])` с проверенным форматом `host`
- [ ] B) `subprocess.run(f"ping {host}", shell=True)`
- [ ] C) `ProcessStartInfo` с `ArgumentList` и проверенным значением
- [ ] D) `cmd.exe /c` со склеенной строкой

<details><summary>Ответ</summary>

**A, C.** B и D отдают ввод оболочке. Проверка формата нужна и в A, C: значение с дефиса может стать опцией. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Найди ошибку

```python
db.execute(f"SELECT name FROM users ORDER BY {request.args['sort']}")
```

<details><summary>Ответ</summary>

Имя столбца склеено из ввода. Параметр не поможет; нужен разрешающий список: `SORT.get(value, "name")`. → [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Какой вызов уязвим?

- A) `FromSql($"... WHERE Name = {name}")`
- B) `FromSqlRaw("... WHERE Name = {0}", name)`
- C) `FromSqlRaw($"... WHERE Name = '{name}'")`
- D) `Where(u => u.Name == name)`

<details><summary>Ответ</summary>

**C.** Строка собрана до передачи в метод. В остальных значение становится параметром. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Почему `LIKE ? || '%'` с вводом `%` возвращает всё?

<details><summary>Ключевые пункты ответа</summary>

- инъекции нет: значение не меняет структуру запроса;
- `%` остаётся знаком шаблона LIKE;
- экранировать `%`, `_` и сам символ экранирования, задать `ESCAPE`.

→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Зачем `--end-of-options`?

- A) ускорить запуск
- B) чтобы значение с дефиса не стало опцией
- C) отключить оболочку
- D) экранировать пробелы

<details><summary>Ответ</summary>

**B.** → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Что выведет код?

```python
class Config: SECRET = "p@ss"
class Greeting:
    def check(self): pass
print("{u.check.__globals__[Config].SECRET}".format(u=Greeting()))
```

<details><summary>Ответ</summary>

```text
p@ss
```

Формат-строка ходит по атрибутам и элементам, поэтому её нельзя брать от пользователя. → [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Найди ошибку

```csharp
Exec("INSERT INTO users(name) VALUES ($n)", ("$n", input));
var name = Query("SELECT name FROM users WHERE id = 3")[0];
Query($"SELECT name FROM users WHERE name = '{name}'");
```

<details><summary>Ответ</summary>

Инъекция второго порядка: первая запись безопасна, а второй запрос склеивает значение из базы. Нужен параметр. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Открытый вопрос: пользователям нужен свой шаблон письма с именем и номером заказа. Как сделать?

<details><summary>Ключевые пункты ответа</summary>

- не давать полноценный движок шаблонов и `str.format`;
- разрешить фиксированный набор полей и заменять только их;
- неизвестное поле — ошибка;
- результат кодировать под канал вывода (HTML).

→ [Упражнения](exercises.ru.md)

</details>
