---
title: "Основы безопасности и модель угроз: экспертная теория"
lang: ru
track: application-security
kind: module
doc: expert
slug: 01-security-basics
part: 1
tags: [security, application-security, threat-modeling, input-validation, stride]
versions: "OWASP Top 10:2025, .NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Основы безопасности и модель угроз: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Почти каждая уязвимость — это расхождение между тем, как данные поняла проверка, и тем, как их понял исполнитель. Проверка видит строку, а база данных, браузер или файловая система видят язык со своими правилами. Поэтому работают две разные меры: проверка на входе (это допустимое значение?) и безопасная передача на выходе (как сделать, чтобы значение осталось значением?).

```mermaid
flowchart LR
    I[Input bytes] --> C[Decode and normalize] --> V[Validate] --> L[Logic] --> O[Encode or parameterize] --> X[Interpreter]
```

Порядок важен: декодировать и нормализовать нужно до проверки, а после проверки не преобразовывать.

## Справочник

### OWASP Top 10:2025

| Код | Категория | Где в треке |
|---|---|---|
| A01 | Broken Access Control (включая SSRF) | модули 05, 06 |
| A02 | Security Misconfiguration | модуль 09 |
| A03 | Software Supply Chain Failures | модуль 10 |
| A04 | Cryptographic Failures | трек криптографии |
| A05 | Injection (включая XSS) | модули 02, 03 |
| A06 | Insecure Design | этот модуль, модуль 12 |
| A07 | Authentication Failures | отдельная тема аутентификации |
| A08 | Software or Data Integrity Failures | модули 08, 10 |
| A09 | Security Logging and Alerting Failures | модуль 13 |
| A10 | Mishandling of Exceptional Conditions | модуль 13 |

Top 10 — список для осведомлённости, а не стандарт проверки. Для требований и приёмки есть OWASP ASVS (версия 5.0.0). CWE Top 25 за 2025 год начинается с XSS, SQL-инъекции, CSRF и отсутствующей авторизации.

### Другие способы моделировать угрозы

| Подход | Суть | Когда |
|---|---|---|
| STRIDE | шесть категорий по элементам схемы | обычная разработка |
| дерево атак (attack tree) | цель атакующего и пути к ней | один важный актив |
| сценарии злоупотребления (abuse cases) | пользовательские истории от лица атакующего | работа с бизнес-требованиями |
| LINDDUN | угрозы приватности | персональные данные |

### Что проверять у ввода

| Свойство | Пример правила |
|---|---|
| размер | тело не больше заданного предела |
| тип | число разобрано с инвариантной культурой |
| диапазон | 1–100 |
| формат | разрешающее выражение с `\A` и `\z` |
| множество | значение есть в списке |
| согласованность | конец не раньше начала |
| принадлежность | объект принадлежит пользователю |

## Подвохи

### Перечисление принимает любое число

```csharp
Console.WriteLine(Enum.TryParse<Role>("42", out var r) + " " + r + " " + Enum.IsDefined(r));

enum Role { User, Admin }
```

```text
True 42 False
```

`TryParse` отвечает, можно ли преобразовать строку, а не объявлено ли значение. Проверяй `Enum.IsDefined` или сравнивай с разрешённым списком.

### Переполнение целых

```csharp
int price = 1000, qty = 5_000_000;
Console.WriteLine(unchecked(price * qty));
try { Console.WriteLine(checked(price * qty)); } catch (OverflowException) { Console.WriteLine("OverflowException"); }
```

```text
705032704
OverflowException
```

Без `checked` сумма молча стала другой. Ограничивай количество и проверяй арифметику с деньгами.

### Похожие символы после нормализации

```csharp
var fw = "ａｄｍｉｎ";
Console.WriteLine(fw == "admin");
Console.WriteLine(fw.Normalize(System.Text.NormalizationForm.FormKC) == "admin");
```

```text
False
True
```

Если имя проверили на уникальность до нормализации, а где-то дальше его нормализуют, появится второй «admin». Нормализуй до проверки.

### Регистр зависит от культуры

```csharp
var tr = CultureInfo.GetCultureInfo("tr-TR");
Console.WriteLine("FILE".ToLower(tr) == "file");
Console.WriteLine(string.Equals("FILE", "file", StringComparison.OrdinalIgnoreCase));
```

```text
False
True
```

В турецкой культуре строчная `I` — это `ı`. Для идентификаторов используй `Ordinal` или `OrdinalIgnoreCase`.

### assert не защищает

```python
def check(u):
    assert u == "alice", "not allowed"
    return True

try:
    print(check("mallory"))
except AssertionError as e:
    print("AssertionError", e)
```

```text
AssertionError not allowed
```

При запуске `python -O` инструкции `assert` удаляются, и тот же код печатает `True`. Проверки прав пиши обычным `if`.

## Компромиссы и альтернативы

- Строгая проверка отсекает атаки, но и настоящих людей: имена с апострофом, не латиницей, из одного слова.
- Подробные сообщения об ошибках удобны пользователю и атакующему; разделяй их по получателям.
- Fail closed снижает доступность при сбое сервиса авторизации. Кеш разрешений с коротким сроком — компромисс, который стоит записать в модель угроз.
- Глубокая защита стоит денег и сложности; вкладывай их туда, где риск выше.

## Вопросы с собеседований

**1. Чем уязвимость отличается от угрозы и риска?**

<details><summary>Ответ</summary>

Угроза — что может случиться, уязвимость — слабое место, риск — вероятность вместе с ущербом.

</details>

**2. Достаточно ли проверять ввод, чтобы не было инъекций?**

<details><summary>Ответ</summary>

Нет. Корректные данные могут содержать спецсимволы (`O'Brien`). Нужны параметризация и кодирование вывода.

</details>

**3. Почему разрешающий список лучше запрещающего?**

<details><summary>Ответ</summary>

Забытый случай в разрешающем списке приводит к отказу, а в запрещающем — к пропуску атаки.

</details>

**4. Что такое fail closed?**

<details><summary>Ответ</summary>

При ошибке проверки действие запрещается.

</details>

**5. Защищает ли проверка в браузере?**

<details><summary>Ответ</summary>

Нет: запрос можно отправить напрямую. Проверять нужно на сервере.

</details>

**6. Что означает буква R в STRIDE и как от этого защищаться?**

<details><summary>Ответ</summary>

Repudiation — отказ от совершённого действия. Нужен журнал аудита, который трудно изменить.

</details>

**7. Может ли уязвимость с CVSS 9.8 быть малым риском?**

<details><summary>Ответ</summary>

Да, если уязвимая функция не используется или недоступна атакующему. CVSS оценивает серьёзность, а не твой контекст. Вывод о недоступности нужно проверить, а не предположить.

</details>

**8. Чем CWE отличается от CVE?**

<details><summary>Ответ</summary>

CWE — тип слабости, CVE — конкретный экземпляр в конкретном продукте.

</details>

**9. Что не так с `^\d+$`?**

<details><summary>Ответ</summary>

`$` пропускает завершающий перевод строки, `\d` — любые цифры Unicode. Нужно `\A[0-9]+\z`.

</details>

**10. Где граница доверия между двумя своими микросервисами?**

<details><summary>Ответ</summary>

Между ними она тоже есть: любой из них может быть взломан. Нужны взаимная аутентификация и проверка данных.

</details>

## Шпаргалка

| Задача | Решение |
|---|---|
| проверить формат | `\A[...]{n,m}\z` и таймаут |
| принять JSON | отдельный тип запроса |
| принять число | разбор, диапазон, `checked` |
| сравнить идентификаторы | `StringComparison.Ordinal*` |
| сбой проверки прав | запретить |
| новая функция | схема потоков, границы, STRIDE |

## Связанные материалы

- [Безопасность LLM-приложений](../../../llm/modules/16-security/overview.ru.md)
- [Безопасность CI](../../../cicd/modules/14-pipeline-security/overview.ru.md)
- [Углублённая безопасность Docker](../../../docker/modules/13-security-deep-dive/overview.ru.md): модель угроз контейнера

## Источники

- [OWASP Top 10:2025](https://top10.owasp.org/2025)
- [OWASP ASVS](https://asvs.owasp.org/)
- [MITRE: CWE Top 25](https://cwe.mitre.org/top25/)
- [Python: assert](https://docs.python.org/3/reference/simple_stmts.html#the-assert-statement)
