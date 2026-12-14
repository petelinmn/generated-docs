---
title: "Основы безопасности и модель угроз: продвинутая теория"
lang: ru
track: application-security
kind: module
doc: advanced
slug: 01-security-basics
part: 1
tags: [security, application-security, threat-modeling, input-validation, stride]
versions: "OWASP Top 10:2025, .NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Основы безопасности и модель угроз: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Модель угроз по шагам

Четыре вопроса: что мы строим, что может пойти не так, что мы с этим делаем, достаточно ли этого.

1. Нарисуй поток данных: участники, процессы, хранилища, стрелки.
2. Отметь границы доверия.
3. Для каждой стрелки и хранилища пройди STRIDE.
4. Оцени риск и выбери: устранить, снизить, передать или принять.
5. Заведи задачи и проверь меры тестами.

Пример для сброса пароля:

| Угроза | Мера |
|---|---|
| S: подбор кода сброса | длинный случайный токен, лимит попыток |
| T: подмена адреса в ссылке | адрес сайта берётся из настроек, не из заголовка `Host` |
| R: «я не менял пароль» | запись в журнал и письмо владельцу |
| I: по ответу видно, есть ли аккаунт | одинаковый ответ в обоих случаях |
| D: тысяча писем на чужой ящик | лимит на адрес и на IP |
| E: токен подходит к другому аккаунту | токен привязан к пользователю и одноразовый |

## Оценка риска

Достаточно простой матрицы «вероятность × ущерб». Для чужих уязвимостей используют CVSS — стандарт FIRST с оценкой от 0 до 10. CVSS описывает серьёзность уязвимости, а не риск именно для твоей системы: учитывай, доступно ли уязвимое место снаружи.

| Что | Что это | Пример |
|---|---|---|
| CWE | тип слабости | CWE-89, SQL-инъекция |
| CVE | конкретная уязвимость в конкретном продукте | запись вида `CVE-год-номер` |
| CVSS | оценка серьёзности | 0.0–10.0 |

## Подвохи проверки ввода

В [базовой теории](basics.ru.md) пример использует `\A` и `\z`. Якорь `$` совпадает и перед завершающим переводом строки:

```csharp
Console.WriteLine(Regex.IsMatch("admin\n", "^[a-z]+$"));
Console.WriteLine(Regex.IsMatch("admin\n", @"\A[a-z]+\z"));
```

```text
True
False
```

`\d` означает любую цифру Unicode, а не только `0`–`9`:

```csharp
Console.WriteLine(Regex.IsMatch("١٢٣", @"\A\d+\z"));
Console.WriteLine(int.TryParse("١٢٣", out _));
Console.WriteLine(Regex.IsMatch("١٢٣", @"\A[0-9]+\z"));
```

```text
True
False
False
```

В Python то же с `$` и `\d`, но `int()` принимает и такие цифры:

```python
import re

print(bool(re.match(r"^[a-z]+$", "admin\n")), bool(re.fullmatch(r"[a-z]+", "admin\n")))
print(bool(re.fullmatch(r"\d+", "١٢٣")), int("١٢٣"), bool(re.fullmatch(r"[0-9]+", "١٢٣")))
print(int(" +1_000\n"))
```

```text
True False
True 123 False
1000
```

## Регулярные выражения и отказ в обслуживании

Вложенные повторения заставляют движок с возвратами перебирать экспоненциально много вариантов (ReDoS). В .NET задавай таймаут или `RegexOptions.NonBacktracking`:

```csharp
try { new Regex(@"\A(a+)+\z", RegexOptions.None, TimeSpan.FromMilliseconds(200)).IsMatch(new string('a', 40) + "!"); }
catch (RegexMatchTimeoutException) { Console.WriteLine("RegexMatchTimeoutException"); }
Console.WriteLine(new Regex(@"\A(a+)+\z", RegexOptions.NonBacktracking).IsMatch(new string('a', 40) + "!"));
```

```text
RegexMatchTimeoutException
False
```

## Массовое присваивание

Если привязывать запрос прямо к сущности, клиент заполнит и поля, которых нет в форме:

```csharp
var o = new JsonSerializerOptions(JsonSerializerDefaults.Web);
Console.WriteLine(JsonSerializer.Deserialize<User>("""{"name":"Eve","isAdmin":true}""", o));
Console.WriteLine(JsonSerializer.Deserialize<UpdateProfile>("""{"name":"Eve","isAdmin":true}""", o));

record User(string Name, bool IsAdmin);
record UpdateProfile(string Name);
```

```text
User { Name = Eve, IsAdmin = True }
UpdateProfile { Name = Eve }
```

Принимай отдельный тип запроса только с разрешёнными полями. `UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow` дополнительно отклонит лишние поля с `JsonException`.

## Лучшие практики

- Разбирай ввод в типизированное значение один раз на границе и дальше работай с ним.
- Задавай пределы всему: размеру тела, длине строк, числу элементов, времени.
- Пиши тесты на запрещённые случаи, а не только на разрешённые.
- Возвращай клиенту общее сообщение, подробности пиши в журнал.

## Частые ошибки

- ❌ Модель угроз один раз на старте → ✅ обновлять при изменении потоков данных.
- ❌ «Очищать» ввод, вырезая опасные слова → ✅ отклонять неверный ввод и кодировать вывод.
- ❌ `catch`, который продолжает выполнение после сбоя проверки → ✅ запрещать.

## Связанные материалы

- [Ограничение частоты запросов](../../../csharp/recipes/rate-limiting/overview.ru.md)
- [Инъекции](../02-injection/overview.ru.md)

## Источники

- [OWASP: Threat Modeling Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Threat_Modeling_Cheat_Sheet.html)
- [.NET: Best practices for regular expressions](https://learn.microsoft.com/en-us/dotnet/standard/base-types/best-practices-regex)
- [FIRST: CVSS](https://www.first.org/cvss/)
