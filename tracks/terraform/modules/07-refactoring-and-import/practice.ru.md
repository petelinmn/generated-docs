---
title: "Практикум: Рефакторинг и импорт"
lang: ru
track: terraform
kind: module
doc: practice
slug: 07-refactoring-and-import
part: 2
tags: [terraform, refactoring, import, moved, removed, drift]
versions: "Terraform 1.17"
status: draft
updated: 2027-01-02
---

# Практикум: Рефакторинг и импорт

🌐 **Русский** · [English](practice.en.md)

Ресурсы переименовываются, переносятся в модуль и берутся под управление без удаления и пересоздания.

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Нужны Docker и терминал bash (в Windows — Git Bash). Terraform запускается в контейнере, файлы лежат в папке `tf-practice` на вашем компьютере. Если Terraform установлен, вместо функции `tf` пишите `terraform`.

```bash
mkdir tf-practice && cd tf-practice
MSYS_NO_PATHCONV=1 docker run -d --name tf-practice -v "$(pwd -W 2>/dev/null || pwd):/work" -w /work -e TF_CLI_ARGS=-no-color -e TF_IN_AUTOMATION=1 --entrypoint sleep hashicorp/terraform:1.17 infinity >/dev/null
tf() { docker exec -i tf-practice terraform "$@" 2>&1 | sed '/^ *$/d'; return ${PIPESTATUS[0]}; }
tf version | head -1
```

```text
Terraform v1.17.3
```

```bash
cat > main.tf <<'EOT'
resource "terraform_data" "queue" { input = "orders" }
EOT
tf init | grep success; tf apply -auto-approve | tail -1
```

```text
Terraform has been successfully initialized!
Apply complete! Resources: 1 added, 0 changed, 0 destroyed.
```

## Часть 1. Переименование

```bash
sed -i 's/"queue"/"orders_queue"/' main.tf
tf plan | grep -E '^  #|Plan:'
cat >> main.tf <<'EOT'
moved {
  from = terraform_data.queue
  to   = terraform_data.orders_queue
}
EOT
tf plan | grep -E '^  #|Plan:'; tf apply -auto-approve | tail -1
```

```text
  # terraform_data.orders_queue will be created
  # terraform_data.queue will be destroyed
  # (because terraform_data.queue is not in configuration)
Plan: 1 to add, 0 to change, 1 to destroy.
  # terraform_data.queue has moved to terraform_data.orders_queue
Plan: 0 to add, 0 to change, 0 to destroy.
Apply complete! Resources: 0 added, 0 changed, 0 destroyed.
```

**Проверка:** без `moved` ресурс был бы удалён и создан заново, с ним изменился только адрес.

## Часть 2. Перенос в модуль

```bash
mkdir -p modules/queue
echo 'resource "terraform_data" "this" { input = "orders" }' > modules/queue/main.tf
cat > main.tf <<'EOT'
module "orders" { source = "./modules/queue" }
moved {
  from = terraform_data.orders_queue
  to   = module.orders.terraform_data.this
}
EOT
tf init | grep success; tf plan | grep -E '^  #|Plan:'; tf apply -auto-approve | tail -1; tf state list
```

```text
Terraform has been successfully initialized!
  # terraform_data.orders_queue has moved to module.orders.terraform_data.this
Plan: 0 to add, 0 to change, 0 to destroy.
Apply complete! Resources: 0 added, 0 changed, 0 destroyed.
module.orders.terraform_data.this
```

## Часть 3. Взять готовое под управление

Объект уже существует, а управлять им должен Terraform. Для наглядности используется ресурс со случайным числом: его номер известен.

```bash
cat > import.tf <<'EOT'
terraform {
  required_providers {
    random = { source = "hashicorp/random", version = "~> 3.6" }
  }
}
import {
  to = random_integer.port
  id = "8042,8000,9000"
}
EOT
tf init | grep success
tf plan -generate-config-out=generated.tf | grep -E '^  #|Plan:'
cat generated.tf
tf apply -auto-approve | tail -1; tf plan | tail -1
```

```text
Terraform has been successfully initialized!
  # random_integer.port will be imported
  # (config will be generated)
Plan: 1 to import, 0 to add, 0 to change, 0 to destroy.
# __generated__ by Terraform
# Please review these resources and move them into your main configuration files.
# __generated__ by Terraform from "8042,8000,9000"
resource "random_integer" "port" {
  keepers = null
  max     = 9000
  min     = 8000
  seed    = null
}
Apply complete! Resources: 1 imported, 0 added, 0 changed, 0 destroyed.
and found no differences, so no changes are needed.
```

**Проверка:** Terraform написал код сам и принял существующий объект. Блок `import` после применения можно удалить.

## Часть 4. Несовпадение при импорте

```bash
tf state rm random_integer.port | tail -1
sed -i 's/max *= 9000/max = 9500/' generated.tf
tf plan | grep -E 'replace|forces|Plan:'
```

```text
Successfully removed 1 resource instance(s).
-/+ destroy and then create replacement
  # random_integer.port must be replaced
      ~ max    = 9000 -> 9500 # forces replacement
Plan: 1 to import, 1 to add, 0 to change, 1 to destroy.
```

**Проверка:** код не совпал с настоящим объектом, и план предлагает замену. Импорт принимают, только когда план не меняет ничего лишнего.

## Часть 5. Отпустить без удаления

```bash
sed -i 's/max = 9500/max = 9000/' generated.tf; tf apply -auto-approve | tail -1
rm generated.tf
cat > import.tf <<'EOT'
terraform {
  required_providers {
    random = { source = "hashicorp/random", version = "~> 3.6" }
  }
}
removed {
  from = random_integer.port
  lifecycle { destroy = false }
}
EOT
tf plan | grep -E '^ *#|Plan:|will no longer'; tf apply -auto-approve | tail -1; tf state list
```

```text
Apply complete! Resources: 1 imported, 0 added, 0 changed, 0 destroyed.
 # random_integer.port will no longer be managed by Terraform, but will not be destroyed
 # (destroy = false is set in the configuration)
        # (3 unchanged attributes hidden)
Plan: 0 to add, 0 to change, 0 to destroy.
Warning: Some objects will no longer be managed by Terraform
After applying this plan, Terraform will no longer manage these objects. You
Apply complete! Resources: 0 added, 0 changed, 0 destroyed.
module.orders.terraform_data.this
```

## Убрать за собой

```bash
docker rm -f -v tf-practice
cd .. && rm -r tf-practice
```

```text
tf-practice
```

## Связанные материалы

- [Обзор](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Продвинутая теория](advanced.ru.md)
- [Экспертная теория](expert.ru.md)
- [Упражнения](exercises.ru.md)
