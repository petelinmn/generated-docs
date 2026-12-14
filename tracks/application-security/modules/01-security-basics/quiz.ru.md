---
title: "Квиз: основы безопасности и модель угроз"
lang: ru
track: application-security
kind: module
doc: quiz
slug: 01-security-basics
part: 1
tags: [security, application-security, threat-modeling, input-validation, stride]
versions: "OWASP Top 10:2025, .NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Квиз: основы безопасности и модель угроз

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Где обязательно проверять ввод?

- A) в браузере
- B) на сервере, принимающем данные
- C) только в базе данных
- D) нигде, если клиент свой

<details><summary>Ответ</summary>

**B.** Проверку в браузере обходят прямым запросом (A), проверка только в базе слишком поздняя (C), свой клиент можно подменить (D). → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Пользователь изменил цену товара в запросе. Какая это буква STRIDE?

- A) S
- B) T
- C) I
- D) D

<details><summary>Ответ</summary>

**B**, tampering: искажены данные. S — подмена личности, I — раскрытие, D — отказ в обслуживании. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Выбери верные утверждения

- [ ] A) Разрешающий список надёжнее запрещающего
- [ ] B) Скрытый адрес заменяет авторизацию
- [ ] C) Приложению стоит давать минимум прав в базе
- [ ] D) Проверка ввода заменяет параметризованные запросы

<details><summary>Ответ</summary>

**A, C.** Адрес утечёт (B); корректные данные тоже содержат кавычки (D). → [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Что выведет код?

```csharp
Console.WriteLine(Regex.IsMatch("admin\n", "^[a-z]+$"));
Console.WriteLine(Regex.IsMatch("admin\n", @"\A[a-z]+\z"));
```

<details><summary>Ответ</summary>

```text
True
False
```

`$` совпадает перед завершающим переводом строки, `\z` — только в самом конце. → [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Найди ошибку

```csharp
var allowed = true;
try { allowed = permissions.Check(user, action); }
catch (TimeoutException) { logger.LogWarning("permission service is down"); }
if (allowed) Execute(action);
```

<details><summary>Ответ</summary>

При сбое сервиса `allowed` остаётся `true`: fail open. Начальное значение должно быть `false`, а при ошибке нужно отказать. → [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Что такое массовое присваивание?

- A) много запросов подряд
- B) клиент заполняет поля объекта, которые не должен менять
- C) переполнение памяти
- D) копирование базы

<details><summary>Ответ</summary>

**B.** Защита — отдельный тип запроса с разрешёнными полями. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Уязвимость получила CVSS 9.8. Что это значит?

- A) тебя уже взломали
- B) уязвимость серьёзная; риск для твоей системы нужно оценить отдельно
- C) вероятность атаки 98%
- D) это тип слабости по каталогу CWE

<details><summary>Ответ</summary>

**B.** CVSS — шкала серьёзности от 0 до 10, а не вероятность и не тип. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Что выведет код?

```csharp
Console.WriteLine(Enum.TryParse<Role>("42", out var r) + " " + r + " " + Enum.IsDefined(r));

enum Role { User, Admin }
```

<details><summary>Ответ</summary>

```text
True 42 False
```

`TryParse` принимает любое число, помещающееся в базовый тип. → [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Чем опасна проверка прав через `assert` в Python?

<details><summary>Ключевые пункты ответа</summary>

- `python -O` удаляет все `assert`;
- проверка исчезает без ошибок;
- нужен `if` с исключением или отказом.

→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🟡 Открытый вопрос: составь три угрозы для формы загрузки аватара

<details><summary>Ключевые пункты ответа</summary>

- D: огромный файл или их множество — лимиты;
- T/E: исполняемое содержимое под видом картинки — проверка содержимого, хранение вне кода;
- T: имя файла с `../` — собственное имя на сервере;
- I: чужой аватар по перебору идентификатора — проверка прав.

→ [Продвинутая теория](advanced.ru.md)

</details>
