---
title: "Практикум: Большие конфигурации"
lang: ru
track: terraform
kind: module
doc: practice
slug: 10-at-scale
part: 3
tags: [terraform, state-splitting, performance, provider-upgrades]
versions: "Terraform 1.17"
status: draft
updated: 2027-01-02
---

# Практикум: Большие конфигурации

🌐 **Русский** · [English](practice.en.md)

Одна большая конфигурация измеряется, делится на две, а части обмениваются данными. Затем применяются точечные команды для аварий.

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

## Часть 1. Большое состояние

```bash
cat > main.tf <<'EOT'
resource "terraform_data" "item" {
  count = 2000
  input = "item-${count.index}"
}
EOT
tf init | grep success; tf apply -auto-approve | tail -1
time_it() { local t=$(date +%s%N); "$@" >/dev/null; echo "$(( ($(date +%s%N) - t) / 1000000 )) ms"; }
time_it tf plan
time_it tf plan -refresh=false
ls -l terraform.tfstate | awk '{print $5 / 1024 " KB"}'
```

```text
Terraform has been successfully initialized!
Apply complete! Resources: 2000 added, 0 changed, 0 destroyed.
3133 ms
3079 ms
1032.27 KB
```

Здесь проверка ничего не стоит: ресурсы ненастоящие. В облаке на каждый ресурс уходит запрос, и план растёт до минут.

## Часть 2. Разделить

```bash
rm main.tf terraform.tfstate*; mkdir network app
cat > network/main.tf <<'EOT'
resource "terraform_data" "subnet" { input = "10.0.1.0/24" }
output "subnet" { value = terraform_data.subnet.output }
EOT
cat > app/main.tf <<'EOT'
data "terraform_remote_state" "network" {
  backend = "local"
  config  = { path = "../network/terraform.tfstate" }
}
resource "terraform_data" "app" { input = "app in ${data.terraform_remote_state.network.outputs.subnet}" }
output "app" { value = terraform_data.app.output }
EOT
for d in network app; do tf -chdir=$d init | grep success; done
tf -chdir=app plan | grep Error
for d in network app; do tf -chdir=$d apply -auto-approve | tail -1; done
```

```text
Terraform has been successfully initialized!
Terraform has been successfully initialized!
Error: Unable to find remote state
subnet = "10.0.1.0/24"
app = "app in 10.0.1.0/24"
```

**Проверка:** приложение не разворачивается раньше сети: её выходов ещё нет.

## Часть 3. Изменение проходит по частям

```bash
sed -i 's/10.0.1.0/10.0.9.0/' network/main.tf
tf -chdir=app plan | tail -1
tf -chdir=network apply -auto-approve | tail -1
tf -chdir=app plan | grep -E 'input|Plan:'
```

```text
and found no differences, so no changes are needed.
subnet = "10.0.9.0/24"
      ~ input  = "app in 10.0.1.0/24" -> "app in 10.0.9.0/24"
Plan: 0 to add, 1 to change, 0 to destroy.
```

**Проверка:** приложение увидело новую сеть только после её применения. Порядок между частями обеспечиваете вы или конвейер.

## Часть 4. Точечные команды

```bash
cat > main.tf <<'EOT'
resource "terraform_data" "a" { input = "a" }
resource "terraform_data" "b" { input = terraform_data.a.output }
resource "terraform_data" "c" { input = "c" }
EOT
tf apply -auto-approve -target=terraform_data.b | grep -E 'Creating|Warning|Apply'
tf plan | grep -E '^  #|Plan:'
```

```text
terraform_data.a: Creating...
terraform_data.b: Creating...
Warning: Resource targeting is in effect
Warning: Applied changes may be incomplete
Apply complete! Resources: 2 added, 0 changed, 0 destroyed.
  # terraform_data.c will be created
Plan: 1 to add, 0 to change, 0 to destroy.
```

**Проверка:** `-target` взял `b` и то, от чего он зависит, а `c` остался несозданным. Это средство для аварии, а не для обычной работы.

```bash
tf apply -auto-approve | tail -1
tf apply -auto-approve -replace=terraform_data.c | grep -E 'Destroying|Creating|Apply'
```

```text
Apply complete! Resources: 1 added, 0 changed, 0 destroyed.
terraform_data.c: Destroying... [id=26a0362d-69b1-102e-59d4-60b848cc4b95]
terraform_data.c: Creating...
Apply complete! Resources: 1 added, 0 changed, 1 destroyed.
```

`-replace` пересоздаёт испорченный ресурс.

## Часть 5. Версии провайдеров

```bash
cat > versions.tf <<'EOT'
terraform {
  required_providers {
    random = { source = "hashicorp/random", version = "3.5.1" }
  }
}
EOT
tf init | grep -E 'Installing'
sed -i 's/"3.5.1"/"~> 3.5"/' versions.tf
tf init | grep -E 'Using|Reusing'
tf init -upgrade | grep -E 'Installing'
grep version .terraform.lock.hcl
```

```text
- Installing hashicorp/random v3.5.1...
- Reusing version 3.5.1 of hashicorp/random from the dependency lock file
- Using previously-installed hashicorp/random v3.5.1
- Installing hashicorp/random v3.9.1...
  version     = "3.9.1"
```

**Проверка:** файл блокировки держит прежнюю версию, пока её не обновят командой `-upgrade`.

## Часть 6. Подробный журнал

```bash
docker exec -e TF_LOG=DEBUG tf-practice terraform plan 2>&1 >/dev/null | grep -oE '\[(DEBUG|INFO)\]' | sort | uniq -c | awk '{print $2}'
```

```text
[DEBUG]
[INFO]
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
