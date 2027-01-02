---
title: "Практикум: Тесты и политики"
lang: ru
track: terraform
kind: module
doc: practice
slug: 08-testing-and-policy
part: 2
tags: [terraform, testing, validation, policy-as-code, linting]
versions: "Terraform 1.17"
status: draft
updated: 2027-01-02
---

# Практикум: Тесты и политики

🌐 **Русский** · [English](practice.en.md)

Правила конфигурации проверяются тестами без создания ресурсов, затем тест ловит ошибку.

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
variable "environment" { type = string }
variable "replicas" { type = number }

resource "terraform_data" "app" {
  input = { name = "shop-${var.environment}", replicas = var.replicas }

  lifecycle {
    precondition {
      condition     = var.environment != "prod" || var.replicas >= 2
      error_message = "Production needs at least two replicas."
    }
  }
}
output "name" { value = terraform_data.app.input.name }
EOT
tf init | grep success
```

```text
Terraform has been successfully initialized!
```

## Часть 1. Быстрые проверки

```bash
tf fmt -check && tf validate
tf plan -var environment=prod -var replicas=1 | grep -E 'Error|two replicas'
```

```text
Success! The configuration is valid.
Error: Resource precondition failed
Production needs at least two replicas.
```

## Часть 2. Тесты

```bash
mkdir tests
cat > tests/app.tftest.hcl <<'EOT'
run "name_has_prefix" {
  command = plan
  variables {
    environment = "dev"
    replicas    = 1
  }
  assert {
    condition     = output.name == "shop-dev"
    error_message = "unexpected name: ${output.name}"
  }
}

run "prod_needs_two_replicas" {
  command = plan
  variables {
    environment = "prod"
    replicas    = 1
  }
  expect_failures = [terraform_data.app]
}
EOT
tf test
```

```text
tests/app.tftest.hcl... in progress
  run "name_has_prefix"... pass
  run "prod_needs_two_replicas"... pass
tests/app.tftest.hcl... tearing down
tests/app.tftest.hcl... pass
Success! 2 passed, 0 failed.
```

**Проверка:** второй тест проверяет, что плохая настройка отклоняется. `command = plan` ничего не создаёт.

## Часть 3. Сломать и поймать

```bash
sed -i 's/>= 2/>= 1/; s/shop-/store-/' main.tf
tf test | grep -E 'fail$|unexpected name|expected failure|Failure'; echo "exit code ${PIPESTATUS[0]}"
sed -i 's/>= 1$/>= 2/; s/store-/shop-/' main.tf; tf test | tail -1
```

```text
  run "name_has_prefix"... fail
unexpected name: store-dev
  run "prod_needs_two_replicas"... fail
tests/app.tftest.hcl... fail
Failure! 0 passed, 2 failed.
Error: Missing expected failure
exit code 1
Success! 2 passed, 0 failed.
```

**Проверка:** тесты нашли и переименование, и ослабленное правило.

## Часть 4. Настоящее создание

```bash
cat > tests/apply.tftest.hcl <<'EOT'
run "create" {
  variables {
    environment = "test"
    replicas    = 2
  }
  assert {
    condition     = terraform_data.app.id != ""
    error_message = "no id"
  }
}
EOT
tf test -filter=tests/apply.tftest.hcl; ls terraform.tfstate
```

```text
tests/apply.tftest.hcl... in progress
  run "create"... pass
tests/apply.tftest.hcl... tearing down
tests/apply.tftest.hcl... pass
Success! 1 passed, 0 failed.
ls: cannot access 'terraform.tfstate': No such file or directory
```

**Проверка:** без `command = plan` тест создаёт ресурсы и сам их удаляет. Вашего состояния он не касается.

## Часть 5. Подставной провайдер

```bash
cat > file.tf <<'EOT'
terraform {
  required_providers {
    local = { source = "hashicorp/local", version = "~> 2.5" }
  }
}
resource "local_file" "config" {
  filename = "${path.module}/app.conf"
  content  = "name=${terraform_data.app.input.name}"
}
EOT
cat > tests/mock.tftest.hcl <<'EOT'
mock_provider "local" {}
run "config_has_name" {
  variables {
    environment = "dev"
    replicas    = 1
  }
  assert {
    condition     = local_file.config.content == "name=shop-dev"
    error_message = "wrong config"
  }
}
EOT
tf init | grep success; tf test -filter=tests/mock.tftest.hcl | tail -1; ls app.conf
```

```text
Terraform has been successfully initialized!
Success! 1 passed, 0 failed.
ls: cannot access 'app.conf': No such file or directory
```

**Проверка:** тест прошёл, но файла нет: провайдер был подставным. Так проверяют облачный код без облака.

## Часть 6. Проверка после развёртывания

```bash
cat > check.tf <<'EOT'
check "enough_replicas" {
  assert {
    condition     = terraform_data.app.input.replicas >= 3
    error_message = "Three replicas are recommended."
  }
}
EOT
tf apply -auto-approve -var environment=dev -var replicas=1 | grep -E 'Warning|recommended|Apply'
```

```text
Warning: Check block assertion failed
Three replicas are recommended.
Apply complete! Resources: 2 added, 0 changed, 0 destroyed.
```

**Проверка:** `check` предупреждает, но не останавливает применение.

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
