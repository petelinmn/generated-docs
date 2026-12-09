---
title: "Квиз: TLS"
lang: ru
track: cryptography
kind: module
doc: quiz
slug: 09-tls
part: 2
tags: [security, cryptography, tls, mtls, https]
versions: "Python 3.15, OpenSSL 3.5, cryptography 51"
status: verified
updated: 2026-12-09
---

# Квиз: TLS

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Чего не даёт TLS?

- A) секретность в пути
- B) целостность
- C) защиту данных на диске сервера
- D) аутентификацию сервера

<details><summary>Ответ</summary>

**C.** TLS заканчивается на конце соединения.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какие версии разрешать?

- A) SSL 3.0 – TLS 1.3
- B) TLS 1.0 – 1.2
- C) TLS 1.2 – 1.3

<details><summary>Ответ</summary>

**C.** Всё более старое объявлено устаревшим.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что выведет код?

```python
import ssl

context = ssl.create_default_context()
print(context.check_hostname, context.verify_mode == ssl.CERT_REQUIRED)
```

<details><summary>Ответ</summary>

```text
True True
```

Клиентский контекст проверяет и цепочку, и имя.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Найди ошибку: «чтобы тесты проходили, в клиенте стоит `verify_mode = CERT_NONE`»

<details><summary>Ответ</summary>

Проверка отключена, и этот код легко уезжает в продакшен. Нужен тестовый CA, добавленный в доверенные.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что подписывает сервер в `CertificateVerify`?

- A) только ClientHello
- B) транскрипт рукопожатия
- C) прикладные данные

<details><summary>Ответ</summary>

**B.** Подпись транскрипта связывает ключ из сертификата с этим конкретным рукопожатием.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Отметь верное про mTLS

- [ ] A) клиент предъявляет сертификат
- [ ] B) заменяет авторизацию
- [ ] C) серверу нужен список доверенных CA клиентов

<details><summary>Ответ</summary>

**A, C.** Сертификат отвечает на «кто это», но не на «что ему можно».
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Зачем SNI?

<details><summary>Ответ</summary>

Сервер выбирает сертификат по имени, когда на одном адресе несколько сайтов.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что вернёт `selected_alpn_protocol()`, если общих протоколов нет и сервер не оборвал соединение?

<details><summary>Ответ</summary>

`None`.

→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Почему 0-RTT нельзя использовать для перевода денег?

<details><summary>Ответ</summary>

Эти данные можно повторить: перевод выполнится несколько раз.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Открытый вопрос

Сервис внезапно перестал принимать соединения с ошибкой проверки сертификата. Ваш порядок действий?

<details><summary>Ключевые пункты ответа</summary>

- Прочитать точный текст ошибки.
- `openssl s_client`: срок, имя, цепочка, издатель.
- Проверить часы и хранилище доверенных CA клиента.
- Выяснить, что менялось: продление, смена CA, обновление библиотеки.
- Не отключать проверку; добавить мониторинг срока.

→ [Экспертная теория](expert.ru.md)

</details>
