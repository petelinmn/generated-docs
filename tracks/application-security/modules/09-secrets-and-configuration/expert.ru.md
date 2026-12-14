---
title: "Секреты и конфигурация: экспертная теория"
lang: ru
track: application-security
kind: module
doc: expert
slug: 09-secrets-and-configuration
part: 2
tags: [security, application-security, secrets, security-headers, misconfiguration]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Секреты и конфигурация: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Конфигурация — это слои: значения по умолчанию, файлы, переменные окружения, аргументы, хранилище. Побеждает последний слой, поэтому «безопасное значение в файле» может быть отменено переменной окружения на сервере. Проверять нужно итоговую конфигурацию, а не файл.

```mermaid
flowchart LR
    D[Defaults] --> F[Files] --> E[Environment] --> A[Arguments] --> R[Effective config]
    V[Secret store] --> R
```

## Справочник

### Заголовки

| Заголовок | Рекомендация OWASP |
|---|---|
| `Strict-Transport-Security` | `max-age=63072000; includeSubDomains; preload` |
| `X-Content-Type-Options` | `nosniff` |
| `Referrer-Policy` | `strict-origin-when-cross-origin` |
| `Permissions-Policy` | отключить ненужное, например `geolocation=(), camera=(), microphone=()` |
| `X-XSS-Protection` | не ставить или `0` |
| `Content-Security-Policy` | см. [XSS](../03-xss/advanced.ru.md) |

`preload` и `includeSubDomains` трудно отменить: включай, когда все поддомены работают по HTTPS.

### Где утекают секреты

Репозиторий и его история, слои образов, артефакты сборки, логи, дампы, сообщения об ошибках, переписка и тикеты, клиентский код, резервные копии.

## Подвохи

### Маскирование в CI неполно

Система сборки прячет точное значение секрета, но не его части и не преобразованную форму (Base64, перевод строки).

### Секрет в URL

Строка запроса попадает в логи прокси, историю браузера и `Referer`. Токены передавай в заголовках.

### Сравнение ключей

Проверяй присланный ключ сравнением за постоянное время (`hmac.compare_digest`, `CryptographicOperations.FixedTimeEquals`), а храни по возможности хеш.

### Значение по умолчанию в коде

`os.environ.get("JWT_KEY", "dev-secret")` в рабочей среде без переменной тихо использует известный всем ключ. Лучше упасть при старте.

## Компромиссы и альтернативы

- Переменные окружения просты, но видны всему процессу; монтируемые файлы удобнее для ротации.
- Хранилище секретов даёт аудит и отзыв, но становится критичной зависимостью.
- Короткий срок жизни уменьшает ущерб, но требует надёжного обновления.
- Шифрованные секреты в репозитории (SOPS, sealed secrets) удобны для GitOps, но ключ расшифровки всё равно нужно хранить отдельно.

## Вопросы с собеседований

**1. Что делать, если ключ попал в публичный репозиторий?**

<details><summary>Ответ</summary>

Немедленно отозвать и выпустить новый, проверить журналы использования, затем очистить историю.

</details>

**2. Безопасны ли переменные окружения?**

<details><summary>Ответ</summary>

Лучше файла в репозитории, но читаются процессом, его потомками и диагностикой.

</details>

**3. Шифрует ли `dotnet user-secrets`?**

<details><summary>Ответ</summary>

Нет.

</details>

**4. Как ротировать ключ без простоя?**

<details><summary>Ответ</summary>

Поддерживать два действующих значения на время переключения.

</details>

**5. Зачем управляемая идентичность?**

<details><summary>Ответ</summary>

Приложение получает временный токен, и хранить долгоживущий секрет не нужно.

</details>

**6. Что такое HSTS?**

<details><summary>Ответ</summary>

Заголовок, велящий браузеру обращаться к сайту только по HTTPS.

</details>

**7. Почему секрет нельзя класть в `ENV` образа?**

<details><summary>Ответ</summary>

Значение видно в метаданных и слоях любому, у кого есть образ.

</details>

**8. Что такое неправильная конфигурация? Примеры.**

<details><summary>Ответ</summary>

Отладка в рабочей среде, пароли по умолчанию, открытые служебные страницы, публичные хранилища.

</details>

**9. Чем опасен запасной ключ по умолчанию?**

<details><summary>Ответ</summary>

Приложение работает с известным ключом, и этого никто не замечает.

</details>

**10. Можно ли хранить секрет в SPA?**

<details><summary>Ответ</summary>

Нет: всё, что получил браузер, доступно пользователю.

</details>

## Шпаргалка

| Задача | Решение |
|---|---|
| локально | user secrets или `.env` вне git |
| рабочая среда | управляемая идентичность или хранилище |
| утечка | отозвать, заменить, расследовать |
| ошибки | общий ответ, детали в лог |

## Связанные материалы

- [Конфигурация и Key Vault](../../../cloud/modules/11-secrets-and-configuration/overview.ru.md)
- [13 · Логи и обработка ошибок](../13-logging-and-errors/overview.ru.md)

## Источники

- [OWASP: Secrets Management Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Secrets_Management_Cheat_Sheet.html)
- [GitHub: Removing sensitive data from a repository](https://docs.github.com/en/authentication/keeping-your-account-and-data-secure/removing-sensitive-data-from-a-repository)
