---
title: "State: базовая теория"
lang: ru
track: terraform
kind: module
doc: basics
slug: 04-state
part: 1
tags: [terraform, state, remote-backend, state-locking, secrets]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# State: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 01](../01-infrastructure-as-code/overview.ru.md) · **Время:** ~3 ч

## О чём этот модуль

Разработчик «Лавки чая» применил конфигурацию со своего ноутбука, а коллега — с другого. Во второй раз Terraform предложил создать всё заново: у коллеги не было записей о созданном.

К концу модуля читатель понимает, что лежит в state, и почему его берегут.

## Модель

Инвентарная книга: «шкаф №3 в описи — это вот этот шкаф в комнате». Потеряли книгу — вещи на месте, но кому они принадлежат, неизвестно.

```mermaid
flowchart LR
  C["resource block"] --- S["state: address → real id"] --- R["real object"]
```

## Основные понятия

**State** — JSON с адресами ресурсов, их идентификаторами и атрибутами.

**Backend** — где хранится state: локальный файл или удалённое хранилище.

**Блокировка** (lock) — запрет двум запускам менять state одновременно.

**`sensitive`** — скрытие в выводе команд, не шифрование.

## Что внутри

```hcl
terraform {
  required_providers {
    random = { source = "hashicorp/random", version = "~> 3.6" }
  }
}

resource "random_password" "db" {
  length = 16
}

output "password" {
  value     = random_password.db.result
  sensitive = true
}
```

После `apply` вывод скрывает пароль:

```text
password = <sensitive>
```

`terraform state show random_password.db`:

```text
# random_password.db:
resource "random_password" "db" {
    bcrypt_hash = (sensitive value)
    id          = "none"
    length      = 16
    lower       = true
    min_lower   = 0
    min_numeric = 0
    min_special = 0
    min_upper   = 0
    number      = true
    numeric     = true
    result      = (sensitive value)
    special     = true
    upper       = true
}
```

Но в самом файле `terraform.tfstate` значение лежит как есть (пример пароля из учебного запуска):

```text
35:            "result": "jb?$DU}+ZM9Hd_5S",
49:                "value": "result"
```

## Потеря state

Файл убрали и выполнили `plan`:

```text
# random_password.db will be created
  + resource "random_password" "db" {
      + bcrypt_hash = (sensitive value)
      + id          = (known after apply)
      + length      = 16
      + lower       = true
      + min_lower   = 0
      + min_numeric = 0
      + min_special = 0
      + min_upper   = 0
      + number      = true
      + numeric     = true
      + result      = (sensitive value)
      + special     = true
      + upper       = true
    }

Plan: 1 to add, 0 to change, 0 to destroy.

Changes to Outputs:
  + password = (sensitive value)
```

Terraform предлагает создать пароль заново. С настоящей базой это значило бы вторую базу или ошибку «имя занято», а старая осталась бы без присмотра.

## Когда использовать

| Хранение | Когда |
|---|---|
| локальный файл | учёба, один человек, временные опыты |
| объектное хранилище (`s3`, `azurerm`, `gcs`) | команда |
| HCP Terraform и аналоги | нужны запуски и политики на стороне сервиса |

```hcl
terraform {
  backend "s3" {
    bucket       = "tea-tfstate"
    key          = "shop/prod.tfstate"
    region       = "eu-central-1"
    use_lockfile = true
  }
}
```

> ⚠️ Проверить: удалённый backend здесь не запускался.

## Попробуйте сами

<details>
<summary>Выполните <code>terraform output -raw password</code>.</summary>

Пароль будет напечатан: <code>sensitive</code> защищает лишь от случайного показа.

</details>

<details>
<summary>Измените <code>length</code> на 24.</summary>

Пароль будет заменён (<code>-/+</code>): всё, что его использовало, нужно обновить.

</details>

<details>
<summary>Выполните <code>terraform state rm random_password.db</code> и затем <code>plan</code>.</summary>

Ресурс забыт, план предложит создать новый.

</details>

## Ошибки новичка

- ❌ State в git.
- ❌ Общий диск без блокировки.
- ❌ Считать `sensitive` защитой хранения.
- ❌ Удалить state, чтобы «начать заново», не удалив ресурсы.

## Итоги

- State связывает код и объекты.
- Он секретен.
- Удалённое хранение, версии и блокировка.

**Дальше:** как переиспользовать конфигурацию — [модуль 05](../05-modules/overview.ru.md).

## Связанные материалы

- [Криптография](../../../cryptography/overview.ru.md)

## Источники

- [Terraform: State](https://developer.hashicorp.com/terraform/language/state)
- [Sensitive data in state](https://developer.hashicorp.com/terraform/language/manage-sensitive-data)
- [S3 backend](https://developer.hashicorp.com/terraform/language/backend/s3)
