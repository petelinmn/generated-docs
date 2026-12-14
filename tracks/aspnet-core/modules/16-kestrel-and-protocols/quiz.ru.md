---
title: "Квиз: Kestrel и протоколам"
lang: ru
track: aspnet-core
kind: module
doc: quiz
slug: 16-kestrel-and-protocols
part: 3
tags: [aspnet-core, kestrel, http2, http3, reverse-proxy]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Квиз: Kestrel и протоколам

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что такое Kestrel?

<details><summary>Ответ</summary>

Встроенный веб-сервер. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какой адрес слушать в контейнере?

- A) `localhost`
- B) все интерфейсы
- C) никакой

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Чем создать сертификат разработки?

<details><summary>Ответ</summary>

`dotnet dev-certs https`. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Какой протокол будет без TLS при настройке по умолчанию?

<details><summary>Ответ</summary>

HTTP/1.1. → [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Что вернётся на тело больше лимита?

<details><summary>Ответ</summary>

`413`. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Найди ошибку

```csharp
app.UseHttpsRedirection();
app.UseForwardedHeaders();
```

<details><summary>Ответ</summary>

Перенаправление выполняется раньше, чем восстановлена схема: за прокси получится цикл. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Поверх чего работает HTTP/3?

<details><summary>Ответ</summary>

QUIC (UDP). → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Кому доверяют `X-Forwarded-*` по умолчанию?

<details><summary>Ответ</summary>

Loopback. → [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Что значат пустые `KnownProxies` и `KnownIPNetworks`?

<details><summary>Ответ</summary>

Доверие всем. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Лимит потоков HTTP/2 на соединение по умолчанию?

<details><summary>Ответ</summary>

100. → [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Зачем `RequestHeadersTimeout`?

<details><summary>Ответ</summary>

Не держать соединение, пока клиент бесконечно шлёт заголовки. → [Экспертная теория](expert.ru.md)

</details>
