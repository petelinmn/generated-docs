---
title: "Квиз: SSRF"
lang: ru
track: application-security
kind: module
doc: quiz
slug: 06-ssrf
part: 2
tags: [security, application-security, ssrf, dns-rebinding]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Квиз: SSRF

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Кто отправляет запрос при SSRF?

- A) браузер жертвы
- B) твой сервер
- C) компьютер атакующего напрямую
- D) DNS-сервер

<details><summary>Ответ</summary>

**B.** Браузер жертвы — это CSRF. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что выведет код?

```python
from urllib.parse import urlsplit
print(urlsplit("https://api.example.com@evil.example/").hostname)
```

<details><summary>Ответ</summary>

```text
evil.example
```

Часть до `@` — это имя пользователя. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Самая надёжная защита, когда получателей три

- A) список запрещённых адресов
- B) выбор по имени из списка
- C) проверка префикса URL
- D) HTTPS

<details><summary>Ответ</summary>

**B.** Пользователь не задаёт адрес вообще. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Найди ошибку

```python
ip = socket.gethostbyname(host)
if ipaddress.ip_address(ip).is_global:
    requests.get(f"https://{host}/")
```

<details><summary>Ответ</summary>

Имя разрешается дважды, между разрешениями ответ может смениться; `gethostbyname` даёт один адрес IPv4, и перенаправления не отключены. → [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Что вернёт `HttpClient` по умолчанию на ответ `302`?

<details><summary>Ответ</summary>

Сам перейдёт по `Location` и вернёт ответ конечного адреса. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Какие адреса нельзя считать публичными? Выбери все

- [ ] A) `10.0.0.5`
- [ ] B) `100.64.0.1`
- [ ] C) `169.254.169.254`
- [ ] D) `93.184.216.34`

<details><summary>Ответ</summary>

**A, B, C.** → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что даёт IMDSv2?

<details><summary>Ответ</summary>

Для чтения метаданных нужен токен, полученный запросом `PUT` с заголовком. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Зачем ограничивать размер и время ответа?

<details><summary>Ответ</summary>

Чтобы чужой сервер не занял память и соединения бесконечным или медленным ответом. → [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Что выведет `new Uri("http://2130706433/").Host`?

<details><summary>Ответ</summary>

```text
127.0.0.1
```

→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Достаточно ли `ip.is_global` в Python?

<details><summary>Ответ</summary>

Нет: multicast и NAT64 со встроенным внутренним адресом тоже `is_global`. → [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Почему проверка IP в приложении не действует через прокси?

<details><summary>Ответ</summary>

Имя разрешает и соединяется прокси, а не приложение. → [Экспертная теория](expert.ru.md)

</details>
