---
title: "Практикум: Окружения"
lang: ru
track: terraform
kind: module
doc: practice
slug: 06-environments
part: 2
tags: [terraform, environments, workspaces, state-isolation]
versions: "Terraform 1.17"
status: draft
updated: 2027-01-02
---

# Практикум: Окружения

🌐 **Русский** · [English](practice.en.md)

Одна конфигурация разворачивается для dev и prod двумя способами: через рабочие области и через отдельные папки.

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

## Часть 1. Рабочие области

```bash
cat > main.tf <<'EOT'
locals {
  sizes = { dev = 1, prod = 3 }
}
resource "terraform_data" "app" {
  input = { name = "shop-${terraform.workspace}", replicas = local.sizes[terraform.workspace] }
}
output "app" { value = terraform_data.app.output }
EOT
tf init | grep success
tf workspace new dev | head -1; tf apply -auto-approve | tail -4
tf workspace new prod | head -1; tf state list; tf apply -auto-approve | tail -4
tf workspace list; find terraform.tfstate.d -name '*.tfstate'
```

```text
Terraform has been successfully initialized!
Created and switched to workspace "dev"!
app = {
  "name" = "shop-dev"
  "replicas" = 1
}
Created and switched to workspace "prod"!
No state file was found!
State management commands require a state file. Run this command
in a directory where Terraform has been run or use the -state flag
to point the command to a specific state location.
app = {
  "name" = "shop-prod"
  "replicas" = 3
}
  default
  dev
* prod
terraform.tfstate.d/dev/terraform.tfstate
terraform.tfstate.d/prod/terraform.tfstate
```

**Проверка:** у каждой области своё состояние: новая область пуста.

## Часть 2. Опасность

```bash
tf workspace show
tf plan -destroy | grep -E '  - name|Plan:'
```

```text
prod
          - name     = "shop-prod"
          - name     = "shop-prod"
Plan: 0 to add, 0 to change, 1 to destroy.
      - name     = "shop-prod"
```

> ⚠️ Проверить: команда одинакова для dev и prod, а текущая область не видна на экране. Легко удалить не то.

```bash
tf workspace select default | head -1; tf plan | grep -A3 Error
```

```text
Switched to workspace "default".
Error: Invalid index
  on main.tf line 5, in resource "terraform_data" "app":
   5:   input = { name = "shop-${terraform.workspace}", replicas = local.sizes[terraform.workspace] }
    ├────────────────
```

**Проверка:** область без настроек остановлена ошибкой: в карте `sizes` нет ключа `default`.

## Часть 3. Отдельные папки

```bash
mkdir -p modules/app envs/dev envs/prod
cat > modules/app/main.tf <<'EOT'
variable "env" { type = string }
variable "replicas" { type = number }
resource "terraform_data" "app" { input = { name = "shop-${var.env}", replicas = var.replicas } }
output "app" { value = terraform_data.app.output }
EOT
for e in dev prod; do cat > envs/$e/main.tf <<EOT
module "app" {
  source   = "../../modules/app"
  env      = "$e"
  replicas = $([ $e = prod ] && echo 3 || echo 1)
}
output "app" { value = module.app.app }
EOT
tf -chdir=envs/$e init | grep success; tf -chdir=envs/$e apply -auto-approve | tail -4; done
```

```text
Terraform has been successfully initialized!
app = {
  "name" = "shop-dev"
  "replicas" = 1
}
Terraform has been successfully initialized!
app = {
  "name" = "shop-prod"
  "replicas" = 3
}
```

**Проверка:** окружение указано в пути, состояния лежат отдельно, и доступ к prod можно закрыть.

## Часть 4. Продвинуть изменение

```bash
sed -i 's/shop-/store-/' modules/app/main.tf
tf -chdir=envs/dev apply -auto-approve | tail -4
tf -chdir=envs/prod plan | grep -E '~ name|Plan:'
```

```text
app = {
  "name" = "store-dev"
  "replicas" = 1
}
          ~ name     = "shop-prod" -> "store-prod"
Plan: 0 to add, 1 to change, 0 to destroy.
```

**Проверка:** в dev изменение уже работает, в prod его пока видно только в плане. Чтобы prod не зависел от правок в папке, модуль берут по версии.

## Часть 5. Один файл значений на окружение

```bash
mkdir values && cd values
printf 'variable "replicas" { type = number }\noutput "replicas" { value = var.replicas }\n' > main.tf
echo 'replicas = 3' > prod.tfvars
cd ..; tf -chdir=values init | grep success; tf -chdir=values plan -var-file=prod.tfvars | grep 'replicas ='
tf -chdir=values plan -input=false | grep Error
```

```text
Terraform has been successfully initialized!
  + replicas = 3
Error: No value for required variable
```

**Проверка:** забытый файл значений — ошибка, а не тихое значение по умолчанию. Поэтому для важных настроек `default` не задают.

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
