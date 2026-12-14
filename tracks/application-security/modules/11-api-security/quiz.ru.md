---
title: "Квиз: безопасность API"
lang: ru
track: application-security
kind: module
doc: quiz
slug: 11-api-security
part: 3
tags: [security, application-security, api-security, rate-limiting, owasp]
versions: ".NET 11, OWASP API Security Top 10 2023"
status: draft
updated: 2026-12-14
---

# Квиз: безопасность API

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что стоит первым в OWASP API Security Top 10?

- A) инъекции
- B) Broken Object Level Authorization
- C) XSS
- D) слабое шифрование

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Найди ошибку

```python
return user_row   # id, name, password_hash, is_admin
```

<details><summary>Ответ</summary>

Наружу уходит вся строка базы. Нужен явный список полей. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что опознаёт ключ API?

- A) пользователя
- B) приложение
- C) браузер
- D) объект

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Что выведет код?

```python
print(max(1, min(1000000, 100)))
```

<details><summary>Ответ</summary>

```text
100
```

Сервер сам ограничивает размер страницы. → [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Какой код ответа при превышении лимита?

<details><summary>Ответ</summary>

`429 Too Many Requests`. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что ограничивать? Выбери все

- [ ] A) частоту запросов
- [ ] B) размер тела
- [ ] C) размер страницы
- [ ] D) время выполнения

<details><summary>Ответ</summary>

**A, B, C, D.** → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Почему ключ лимита из заголовка клиента не работает?

<details><summary>Ответ</summary>

Клиент меняет заголовок и получает новый лимит. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Как относиться к ответу чужого API?

<details><summary>Ответ</summary>

Как к внешнему вводу: проверять, ограничивать, кодировать. → [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Почему лимита по запросам мало для GraphQL?

<details><summary>Ответ</summary>

Один запрос может содержать много операций через алиасы. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Почему подпись webhook считают по байтам тела?

<details><summary>Ответ</summary>

Повторная сериализация меняет байты, и подпись не совпадёт. → [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Какой размер сообщения gRPC .NET принимает по умолчанию?

<details><summary>Ответ</summary>

4 МБ. → [Экспертная теория](expert.ru.md)

</details>
