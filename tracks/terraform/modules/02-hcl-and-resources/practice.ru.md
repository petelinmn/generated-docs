---
title: "Практикум: HCL и ресурсы"
lang: ru
track: terraform
kind: module
doc: practice
slug: 02-hcl-and-resources
part: 1
tags: [terraform, hcl, resources, data-sources, dependency-graph]
versions: "Terraform 1.17"
status: draft
updated: 2027-01-02
---

# Практикум: HCL и ресурсы

🌐 **Русский** · [English](practice.en.md)

Несколько связанных ресурсов создаются в нужном порядке, а правила жизненного цикла защищают их от удаления и лишних изменений.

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

## Часть 1. Связи задают порядок

```bash
cat > main.tf <<'EOT'
resource "terraform_data" "app" {
  input = "app uses ${terraform_data.db.output}"
}

resource "terraform_data" "db" {
  input = "shop-db"
}

resource "terraform_data" "monitoring" {
  input      = "monitoring"
  depends_on = [terraform_data.app]
}

output "app" { value = terraform_data.app.output }
EOT
tf init | grep success
tf apply -auto-approve | grep -E 'Creating|app ='
tf graph | grep -- '->'
```

```text
Terraform has been successfully initialized!
  + app = (known after apply)
terraform_data.db: Creating...
terraform_data.app: Creating...
terraform_data.monitoring: Creating...
app = "app uses shop-db"
  "terraform_data.app" -> "terraform_data.db";
  "terraform_data.monitoring" -> "terraform_data.app";
```

**Проверка:** база создана первой, хотя в файле она вторая: порядок задаёт ссылка. Связь, которой не видно в коде, указывает `depends_on`.

## Часть 2. Порядок удаления

```bash
tf destroy -auto-approve | grep -E 'Destroying'
```

```text
terraform_data.monitoring: Destroying... [id=fdeed213-bf48-f989-316d-f6b906729198]
terraform_data.app: Destroying... [id=8b601780-2464-165f-ad24-632d935d106e]
terraform_data.db: Destroying... [id=402edb1e-8699-fc5c-59a3-f0888046e009]
```

**Проверка:** удаление идёт в обратном порядке.

## Часть 3. Круг

```bash
cat > loop.tf <<'EOT'
resource "terraform_data" "a" { input = terraform_data.b.output }
resource "terraform_data" "b" { input = terraform_data.a.output }
EOT
tf plan | grep Cycle; rm loop.tf
```

```text
Error: Cycle:
```

## Часть 4. Защита от удаления

```bash
cat > main.tf <<'EOT'
variable "size" { default = 1 }

resource "terraform_data" "db" {
  input            = "shop-db"
  triggers_replace = var.size

  lifecycle {
    prevent_destroy = true
  }
}
EOT
tf apply -auto-approve | tail -1
tf plan -var size=2 | grep -E 'Error|prevent_destroy' | head -2
```

```text
Apply complete! Resources: 1 added, 0 changed, 0 destroyed.
Error: Instance cannot be destroyed
Resource terraform_data.db has lifecycle.prevent_destroy set, but the plan
```

**Проверка:** изменение, которое удалило бы базу, остановлено ещё на этапе плана.

## Часть 5. Сначала новый, потом старый

```bash
sed -i 's/prevent_destroy = true/create_before_destroy = true/' main.tf
tf apply -auto-approve -var size=2 | grep -E 'Creating|Destroying'
```

```text
terraform_data.db: Creating...
terraform_data.db (deposed object e494a5c4): Destroying... [id=f4707f64-d9d1-666f-84e1-ed3515cae0ae]
```

**Проверка:** новый ресурс создан до удаления старого, поэтому перерыва нет.

## Часть 6. Не трогать чужие изменения

```bash
cat > main.tf <<'EOT'
variable "replicas" { default = 2 }

resource "terraform_data" "service" {
  input = { name = "shop", replicas = var.replicas }

  lifecycle {
    ignore_changes = [input]
  }
}
EOT
tf apply -auto-approve | tail -1
tf plan -var replicas=5 | grep -E 'Plan:|No changes'
```

```text
Apply complete! Resources: 1 added, 0 changed, 1 destroyed.
No changes. Your infrastructure matches the configuration.
```

**Проверка:** различие есть, но Terraform его не исправляет. Так поступают, когда число копий меняет автоматика.

## Часть 7. Данные извне

```bash
echo '{"region":"eu"}' > settings.json
cat > main.tf <<'EOT'
terraform {
  required_providers {
    local = { source = "hashicorp/local", version = "~> 2.5" }
  }
}

data "local_file" "settings" { filename = "${path.module}/settings.json" }

output "region" { value = jsondecode(data.local_file.settings.content).region }
EOT
tf init | grep success; tf apply -auto-approve | tail -1
```

```text
Terraform has been successfully initialized!
region = "eu"
```

Блок `data` читает то, чем Terraform не управляет.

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
