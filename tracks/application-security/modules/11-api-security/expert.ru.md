---
title: "Безопасность API: экспертная теория"
lang: ru
track: application-security
kind: module
doc: expert
slug: 11-api-security
part: 3
tags: [security, application-security, api-security, rate-limiting, owasp]
versions: ".NET 11, OWASP API Security Top 10 2023"
status: draft
updated: 2026-12-14
---

# Безопасность API: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Авторизация API — это три независимых вопроса: можно ли вызывать функцию, можно ли работать с этим объектом, можно ли видеть или менять это поле. Пропуск любого из них даёт отдельный класс уязвимостей.

```mermaid
flowchart LR
    R[Request] --> A[Authenticate] --> L[Rate limit] --> F[Function] --> O[Object] --> P[Properties] --> S[Response]
```

## Справочник

### Стили API и их особенности

| Стиль | Особый риск | Мера |
|---|---|---|
| REST | перебор идентификаторов | проверка объекта |
| GraphQL | дорогие вложенные запросы, пакеты и алиасы | лимит глубины и сложности, права в резолверах |
| gRPC | большие сообщения, открытая reflection | лимит размера, права в interceptor |
| WebSocket | проверка только при подключении | проверять каждое действие, `Origin` |
| webhooks | поддельный отправитель, повтор | подпись, отметка времени |

В gRPC для .NET размер принимаемого сообщения по умолчанию ограничен 4 МБ.

## Подвохи

### Лимит на запрос, а не на операцию

GraphQL позволяет отправить в одном HTTP-запросе сотню алиасов `login`. Лимит по числу запросов это не видит: считай операции.

### Разные проверки у разных версий

Мобильное приложение перешло на `/v2`, а `/v1` осталась без новой проверки прав.

### Подпись webhook

```python
import hashlib, hmac

def verify(secret, body, timestamp, signature, now):
    expected = hmac.new(secret, f"{timestamp}.".encode() + body, hashlib.sha256).hexdigest()
    return abs(now - timestamp) <= 300 and hmac.compare_digest(expected, signature)

s = b"whsec"
sig = hmac.new(s, b"1000." + b'{"paid":true}', hashlib.sha256).hexdigest()
print(verify(s, b'{"paid":true}', 1000, sig, 1100),
      verify(s, b'{"paid": true}', 1000, sig, 1100),
      verify(s, b'{"paid":true}', 1000, sig, 2000))
```

```text
True False False
```

Подписывается точная последовательность байтов: разобранный и заново собранный JSON подпись не пройдёт. Отметка времени ограничивает повтор.

### Документация открыта всем

Swagger UI в рабочей среде даёт атакующему готовую карту.

## Компромиссы и альтернативы

- Шлюз с общими правилами проще обслуживать, но он не знает владельцев объектов.
- Строгая схема запросов отсекает лишнее, но усложняет развитие версий.
- Строгие лимиты защищают, но мешают законным интеграциям: нужны разные планы и заголовки об остатке.
- mTLS надёжно опознаёт сервисы, но усложняет выдачу и ротацию сертификатов.

## Вопросы с собеседований

**1. Что такое BOLA?**

<details><summary>Ответ</summary>

Доступ к чужому объекту через API из-за отсутствия проверки прав на объект; то же, что IDOR.

</details>

**2. Чем BFLA отличается от BOLA?**

<details><summary>Ответ</summary>

BFLA — доступ к функции, которая роли не положена; BOLA — к чужому объекту.

</details>

**3. Как защитить API от перебора паролей?**

<details><summary>Ответ</summary>

Лимиты по учётной записи и адресу, задержки, MFA, оповещения.

</details>

**4. Что такое чрезмерная выдача данных?**

<details><summary>Ответ</summary>

Ответ содержит поля, которые клиенту не нужны и не положены.

</details>

**5. Где брать ключ лимита?**

<details><summary>Ответ</summary>

Из проверенной личности; для анонимных — из адреса, полученного от доверенного прокси.

</details>

**6. Что опасного в GraphQL?**

<details><summary>Ответ</summary>

Клиент строит запрос сам: глубина, сложность, алиасы и права в каждом резолвере.

</details>

**7. Как проверить webhook?**

<details><summary>Ответ</summary>

HMAC по телу и времени, сравнение за постоянное время, окно по времени и учёт повторов.

</details>

**8. Нужна ли защита внутреннему API?**

<details><summary>Ответ</summary>

Да: внутренняя сеть не гарантирует доверия.

</details>

**9. Что делать со старыми версиями?**

<details><summary>Ответ</summary>

Объявить срок, следить за использованием и отключить.

</details>

**10. Ключ API или OAuth?**

<details><summary>Ответ</summary>

Ключ опознаёт приложение; для действий от имени пользователя нужен OAuth с ограниченными правами.

</details>

## Шпаргалка

| Задача | Решение |
|---|---|
| объекты | проверка владельца |
| поля | DTO входа и выхода |
| ресурсы | лимиты и постраничность |
| версии | инвентарь и отключение |
| чужие данные | схема, тайм-аут, размер |

## Связанные материалы

- [API-дизайн и идемпотентность](../../../system-design/modules/05-api-design/overview.ru.md)
- [gRPC-сервис](../../../csharp/recipes/grpc-service/overview.ru.md)

## Источники

- [OWASP: GraphQL Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/GraphQL_Cheat_Sheet.html)
- [gRPC for .NET: configuration](https://learn.microsoft.com/en-us/aspnet/core/grpc/configuration)
- [OWASP API Security Project](https://owasp.org/www-project-api-security/)
