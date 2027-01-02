---
title: "Практикум: Инфраструктура как код"
lang: ru
track: terraform
kind: module
doc: practice
slug: 01-infrastructure-as-code
part: 1
tags: [terraform, infrastructure-as-code, plan-apply, drift, idempotency]
versions: "Terraform 1.17"
status: draft
updated: 2027-01-02
---

# Практикум: Инфраструктура как код

🌐 **Русский** · [English](practice.en.md)

Один файл создаётся, меняется и удаляется через Terraform. Затем его портят вручную, и Terraform находит расхождение.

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

## Часть 1. Первый ресурс

```bash
cat > main.tf <<'EOT'
terraform {
  required_providers {
    local = { source = "hashicorp/local", version = "~> 2.5" }
  }
}

resource "local_file" "motd" {
  filename = "${path.module}/motd.txt"
  content  = "Welcome to the shop\n"
}
EOT
tf init | grep -E 'Install|success'
tf plan | grep -E '^  #|Plan:|content  '
```

```text
- Installing hashicorp/local v2.9.1...
- Installed hashicorp/local v2.9.1 (signed by HashiCorp)
Terraform has been successfully initialized!
  # local_file.motd will be created
      + content              = <<-EOT
Plan: 1 to add, 0 to change, 0 to destroy.
```

**Проверка:** план показывает, что будет создано. Самого файла ещё нет.

```bash
tf apply -auto-approve | tail -1
cat motd.txt; tf state list
tf plan | tail -3
```

```text
Apply complete! Resources: 1 added, 0 changed, 0 destroyed.
Welcome to the shop
local_file.motd
No changes. Your infrastructure matches the configuration.
Terraform has compared your real infrastructure against your configuration
and found no differences, so no changes are needed.
```

**Проверка:** повторный план пуст: желаемое и настоящее совпадают.

## Часть 2. Изменение

```bash
sed -i 's/the shop/the tea shop/' main.tf
tf plan | grep -E 'must be|content  .*forces|Plan:'
tf apply -auto-approve | tail -1
```

```text
  # local_file.motd must be replaced
      ~ content              = <<-EOT # forces replacement
Plan: 1 to add, 0 to change, 1 to destroy.
Apply complete! Resources: 1 added, 0 changed, 1 destroyed.
```

**Проверка:** `forces replacement` значит, что ресурс будет удалён и создан заново. Для базы данных это потеря данных, поэтому план читают до конца.

## Часть 3. Ручная правка

```bash
echo "hacked" > motd.txt
tf plan -detailed-exitcode | grep -E 'Plan:|will be'; echo "exit code ${PIPESTATUS[0]}"
tf apply -auto-approve | tail -1; cat motd.txt
```

```text
  # local_file.motd will be created
Plan: 1 to add, 0 to change, 0 to destroy.
exit code 2
Apply complete! Resources: 1 added, 0 changed, 0 destroyed.
Welcome to the tea shop
```

**Проверка:** Terraform заметил правку и вернул описанное в коде. Код возврата 2 означает «есть изменения», его используют в автоматических проверках.

## Часть 4. Порядок в файлах

```bash
printf 'resource "terraform_data" "x" {\ninput="a"\n}\n' > extra.tf
tf fmt -check; echo "exit code $?"
tf fmt; cat extra.tf
sed -i 's/input/inputs/' extra.tf; tf validate | grep -A1 Error; rm extra.tf
```

```text
extra.tf
exit code 3
extra.tf
resource "terraform_data" "x" {
  input = "a"
}
Error: Unsupported argument
  on extra.tf line 2, in resource "terraform_data" "x":
```

## Часть 5. Что хранить в git

```bash
ls -A
```

```text
.terraform
.terraform.lock.hcl
main.tf
motd.txt
terraform.tfstate
terraform.tfstate.backup
```

В git попадают `*.tf` и `.terraform.lock.hcl`. Папка `.terraform` и файлы `terraform.tfstate*` — нет: в состоянии могут быть пароли.

## Часть 6. Удаление

```bash
tf plan -destroy | grep Plan:
tf destroy -auto-approve | tail -1      # DANGER: removes everything that is in the state
ls motd.txt
```

```text
Plan: 0 to add, 0 to change, 1 to destroy.
Destroy complete! Resources: 1 destroyed.
ls: cannot access 'motd.txt': No such file or directory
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
