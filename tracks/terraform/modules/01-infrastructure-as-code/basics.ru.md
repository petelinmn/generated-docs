---
title: "Инфраструктура как код: базовая теория"
lang: ru
track: terraform
kind: module
doc: basics
slug: 01-infrastructure-as-code
part: 1
tags: [terraform, infrastructure-as-code, plan-apply, drift, idempotency]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Инфраструктура как код: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** командная строка · **Время:** ~3 ч

## О чём этот модуль

Сервер «Лавки чая» настраивали руками год. Повторить его на тестовой машине никто не может: шаги не записаны, а часть настроек сделана в веб-консоли.

К концу модуля читатель может описать простой ресурс, прочитать план и понять, что будет изменено.

## Модель

Термостат: задают нужную температуру, а не «включи нагрев на 10 минут». Устройство само сравнивает желаемое с фактическим.

```mermaid
flowchart LR
  C["configuration: what I want"] --> P["plan: the difference"]
  R["real infrastructure"] --> P
  S["state: what Terraform created"] --> P
  P --> A["apply"] --> R
```

## Основные понятия

**Инфраструктура как код** (IaC) — описание инфраструктуры в файлах под контролем версий.

**Декларативный подход** — описывается конечное состояние; порядок действий выбирает инструмент.

**Ресурс** — один управляемый объект: файл, сервер, база, DNS-запись.

**Провайдер** — плагин, умеющий работать с конкретной платформой.

**План** — список того, что будет создано, изменено и удалено.

**State** — записи Terraform о созданных им объектах.

**Дрейф** — расхождение реальности с описанием.

## Первый ресурс

Облако не нужно: провайдер `local` управляет файлами. Сохраните конфигурацию в `main.tf` в пустой папке.

```hcl
terraform {
  required_providers {
    local = { source = "hashicorp/local", version = "~> 2.5" }
  }
}

resource "local_file" "motd" {
  filename = "${path.module}/motd.txt"
  content  = "Welcome to the Tea Shop\n"
}
```

Команда `terraform init` скачивает провайдер. Затем `terraform plan`:

```text
# local_file.motd will be created
  + resource "local_file" "motd" {
      + content              = <<-EOT
            Welcome to the Tea Shop
        EOT
      + directory_permission = "0777"
      + file_permission      = "0777"
      + filename             = "./motd.txt"
      + id                   = (known after apply)
    }

Plan: 1 to add, 0 to change, 0 to destroy.
```

Разбор:

- `+` означает создание.
- `(known after apply)` — значение появится только после создания.
- Последняя строка — сводка: 1 создать, 0 изменить, 0 удалить.

`terraform apply` выполняет план после подтверждения. Повторный `plan`:

```text
local_file.motd: Refreshing state... [id=5c76498bbc0c39eaccac2aafcb38f8bb85e628a4]

No changes. Your infrastructure matches the configuration.

Terraform has compared your real infrastructure against your configuration
and found no differences, so no changes are needed.
```

## Дрейф

Файл изменили руками. Снова `plan`:

```text
local_file.motd: Refreshing state... [id=5c76498bbc0c39eaccac2aafcb38f8bb85e628a4]

  # local_file.motd will be created
  + resource "local_file" "motd" {
      + content              = <<-EOT
            Welcome to the Tea Shop
        EOT
      + directory_permission = "0777"
      + file_permission      = "0777"
      + filename             = "./motd.txt"
      + id                   = (known after apply)
    }

Plan: 1 to add, 0 to change, 0 to destroy.
```

Провайдер `local` считает файл с другим содержимым отсутствующим и предлагает создать его заново. `apply` вернёт описанное содержимое: правка руками будет потеряна. Другие провайдеры чаще показывают обновление на месте (`~`).

`terraform destroy` удаляет всё, что описано и записано в state.

## Когда использовать

| Подход | Подходит | Не подходит |
|---|---|---|
| консоль облака | изучение, разовый опыт | повторяемые среды |
| скрипты CLI | простые разовые действия | изменение и удаление существующего |
| Terraform | много связанных ресурсов, несколько платформ | настройка содержимого сервера |
| Ansible | настройка внутри сервера | учёт созданных ресурсов |
| Kubernetes-манифесты | объекты внутри кластера | сам кластер и сеть вокруг |

## Попробуйте сами

<details>
<summary>Запустите <code>apply</code> дважды.</summary>

Второй раз будет «No changes».

</details>

<details>
<summary>Измените <code>content</code> в конфигурации.</summary>

План покажет замену файла (<code>-/+</code>): содержимое этого ресурса нельзя изменить на месте.

</details>

<details>
<summary>Удалите блок ресурса из файла.</summary>

План предложит удалить файл: он есть в state, но не в описании.

</details>

## Ошибки новичка

- ❌ `apply` без чтения плана.
- ❌ Править руками то, чем управляет Terraform.
- ❌ Коммитить `terraform.tfstate` и папку `.terraform`.
- ❌ Удалить state и ждать, что Terraform «вспомнит» ресурсы.

## Итоги

- Описание — желаемое состояние.
- Сначала план, потом применение.
- Ручные правки перезаписываются.

**Дальше:** как связать ресурсы друг с другом — [модуль 02](../02-hcl-and-resources/overview.ru.md).

## Связанные материалы

- [Docker](../../../docker/overview.ru.md)

## Источники

- [Terraform: What is Terraform](https://developer.hashicorp.com/terraform/intro)
- [Terraform CLI: plan](https://developer.hashicorp.com/terraform/cli/commands/plan)
- [local provider](https://registry.terraform.io/providers/hashicorp/local/latest/docs)
