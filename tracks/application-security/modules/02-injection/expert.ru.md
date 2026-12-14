---
title: "Инъекции: экспертная теория"
lang: ru
track: application-security
kind: module
doc: expert
slug: 02-injection
part: 1
tags: [security, application-security, injection, sql-injection, command-injection, ssti]
versions: ".NET 11, EF Core 10, Python 3.14"
status: draft
updated: 2026-12-14
---

# Инъекции: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Интерпретатор получает одну строку, разбирает её на лексемы и строит дерево. Если ввод добавлен до разбора, он участвует в построении дерева. При параметризации дерево строится по тексту с плейсхолдерами, а значения подставляются в готовое дерево и не могут добавить в него узлы.

```mermaid
flowchart LR
    A[Text with placeholders] --> P[Parse] --> T[Syntax tree] --> E[Execute]
    V[Values] --> E
```

## Справочник

| Вид инъекции | Интерпретатор | Основная защита | CWE |
|---|---|---|---|
| SQL | СУБД | параметры | CWE-89 |
| команды ОС | оболочка | без оболочки, список аргументов | CWE-78 |
| аргументы | сама программа | формат значения, конец опций | CWE-88 |
| код | `eval`, скрипты | не выполнять ввод | CWE-94 |
| шаблоны | движок шаблонов | ввод только как данные | CWE-1336 |
| выражения | Expression Language | не вычислять ввод | CWE-917 |
| XPath | XML-запросы | переменные XPath | CWE-643 |
| LDAP | каталог | экранирование по RFC 4515 | CWE-90 |
| NoSQL | документная БД | проверка типа значения | CWE-943 |
| разметка | браузер | [кодирование вывода](../03-xss/basics.ru.md) | CWE-79 |
| логи | читатель и анализатор логов | структурированные логи | CWE-117 |
| формулы CSV | табличный редактор | префикс у опасных ячеек | CWE-1236 |

### Как обнаруживают SQL-инъекцию

| Приём | Откуда атакующий получает данные |
|---|---|
| error-based | из сообщений об ошибках |
| union-based | из результата запроса |
| blind boolean | из различия двух ответов |
| blind time-based | из времени ответа |
| second order | ввод сохранён и выполнен позже |

Поэтому «ошибки не показываем» не защищает: слепым приёмам хватает различия в ответе.

## Подвохи

### Инъекция второго порядка

Значение записано безопасно, а потом склеено:

```csharp
var stored = "x' OR role='admin";
Exec("INSERT INTO users(name,password,role) VALUES ($n,'p','user')", ("$n", stored));
var fromDb = Query("SELECT name FROM users WHERE id = 3")[0];
Console.WriteLine(string.Join(",", Query($"SELECT name FROM users WHERE name = '{fromDb}'")));
```

```text
alice
```

Запрос «по своим данным» вернул администратора.

### Интерполяция через переменную

Безопасность `FromSql` зависит от типа аргумента. Стоит собрать строку заранее и передать в `FromSqlRaw`, как защита исчезает:

```csharp
string q = $"SELECT * FROM Users WHERE Name = '{evil}'";
Console.WriteLine(db.Users.FromSqlRaw(q).AsEnumerable().Count());
Console.WriteLine(db.Users.Where(u => u.Name == evil).Count());
```

```text
2
0
```

### str.format читает внутренности объектов

```python
class Config: SECRET = "p@ss"
class Greeting:
    def __init__(self): self.name = "Bob"
    def check(self): pass
tmpl = "Hello {u.check.__globals__[Config].SECRET}"
print(tmpl.format(u=Greeting()))
```

```text
Hello p@ss
```

Если формат-строку задаёт пользователь, он ходит по атрибутам. Для пользовательских шаблонов есть `string.Template`, который умеет только имена.

### t-строки не защищают сами по себе

В Python 3.14 t-строка отдаёт части и значения раздельно. Безопасной её делает только функция, которая ставит плейсхолдеры:

```python
from string.templatelib import Interpolation

def sql(t):
    q, p = [], []
    for part in t:
        if isinstance(part, Interpolation): q.append("?"); p.append(part.value)
        else: q.append(part)
    return "".join(q), p

evil = "' OR 1=1 --"
q, p = sql(t"SELECT name FROM users WHERE name = {evil}")
print(q, p)
```

```text
SELECT name FROM users WHERE name = ? ["' OR 1=1 --"]
```

### Вместо строки пришёл объект

```python
import json

body = json.loads('{"name": {"$ne": null}}'); print(type(body["name"]).__name__, body["name"])
```

```text
dict {'$ne': None}
```

Если передать такое значение прямо в фильтр документной базы, оно станет оператором. Проверяй тип.

### Имя программы без пути

Windows ищет исполняемый файл сначала в папке самой программы, и лишь потом в системных. `Process.Start("cmd.exe")` запустит чужой `cmd.exe`, положенный рядом с приложением. Когда это важно, указывай полный путь, например от `Environment.SystemDirectory`.

## Компромиссы и альтернативы

- Параметры почти бесплатны и ускоряют повторное использование планов; исключения бывают при сильно неравномерных данных и решаются средствами СУБД, а не склейкой.
- Динамический SQL иногда нужен: построитель запросов с разрешающим списком лучше ручной склейки.
- WAF отсекает часть массовых атак, но не заменяет исправление кода.
- Вместо внешней программы часто есть библиотека: она убирает и оболочку, и разбор аргументов.

## Вопросы с собеседований

**1. Что такое инъекция в одном предложении?**

<details><summary>Ответ</summary>

Данные интерпретируются как часть команды.

</details>

**2. Почему параметризация надёжнее экранирования?**

<details><summary>Ответ</summary>

Значения не участвуют в разборе команды. Экранирование зависит от контекста и правил интерпретатора, и его легко применить неверно.

</details>

**3. Можно ли параметром передать имя таблицы?**

<details><summary>Ответ</summary>

Нет. Нужен разрешающий список.

</details>

**4. Гарантирует ли ORM защиту?**

<details><summary>Ответ</summary>

Нет: сырой SQL и динамические выражения остаются уязвимыми.

</details>

**5. Что такое инъекция второго порядка?**

<details><summary>Ответ</summary>

Вредное значение сначала сохраняется, а выполняется при последующем использовании.

</details>

**6. Есть ли инъекция, если ошибки и данные не видны в ответе?**

<details><summary>Ответ</summary>

Да: слепая инъекция использует различие ответов или времени.

</details>

**7. Чем внедрение аргументов отличается от внедрения команд?**

<details><summary>Ответ</summary>

Для него не нужна оболочка: программа принимает значение за свою опцию.

</details>

**8. Достаточно ли `shlex.quote` на Windows?**

<details><summary>Ответ</summary>

Нет: он рассчитан на POSIX-оболочки. Лучше не использовать оболочку вовсе.

</details>

**9. Что такое SSTI и чем оно опасно?**

<details><summary>Ответ</summary>

Ввод выполняется как шаблон на сервере; часто это приводит к выполнению кода.

</details>

**10. Как защититься, если пользователю нужны свои фильтры?**

<details><summary>Ответ</summary>

Разбирать их в собственную структуру с разрешёнными полями и операторами и строить из неё параметризованный запрос.

</details>

**11. Помогают ли минимальные права в базе?**

<details><summary>Ответ</summary>

Они не устраняют инъекцию, но ограничивают ущерб.

</details>

## Шпаргалка

| Что вставляется | Как |
|---|---|
| значение в SQL | параметр |
| имя столбца, направление | разрешающий список |
| подстрока LIKE | параметр и `ESCAPE` |
| аргумент программы | список, формат, конец опций |
| переменная шаблона | данные, не текст шаблона |
| строка в лог | поле структурированного лога |

## Связанные материалы

- [Роли и права в PostgreSQL](../../../postgresql/modules/13-security/overview.ru.md)
- [Безопасность CI: внедрение в скрипты](../../../cicd/modules/14-pipeline-security/overview.ru.md)

## Источники

- [OWASP Top 10:2025: A05 Injection](https://top10.owasp.org/2025/A05_2025-Injection)
- [OWASP: Injection Prevention Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Injection_Prevention_Cheat_Sheet.html)
- [Python: string.templatelib](https://docs.python.org/3/library/string.templatelib.html)
- [Windows: CreateProcessW](https://learn.microsoft.com/en-us/windows/win32/api/processthreadsapi/nf-processthreadsapi-createprocessw)
