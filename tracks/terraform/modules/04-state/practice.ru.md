---
title: "Практикум: State"
lang: ru
track: terraform
kind: module
doc: practice
slug: 04-state
part: 1
tags: [terraform, state, remote-backend, state-locking, secrets]
versions: "Terraform 1.17"
status: draft
updated: 2027-01-02
---

# Практикум: State

🌐 **Русский** · [English](practice.en.md)

Файл состояния рассматривается, теряется и восстанавливается, а два запуска сразу упираются в блокировку.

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
terraform {
  required_providers {
    local = { source = "hashicorp/local", version = "~> 2.5" }
  }
}
resource "local_file" "a" {
  filename = "${path.module}/a.txt"
  content  = "a"
}
resource "local_file" "b" {
  filename = "${path.module}/b.txt"
  content  = "b"
}
EOT
tf init | grep success; tf apply -auto-approve | tail -1
```

```text
Terraform has been successfully initialized!
Apply complete! Resources: 2 added, 0 changed, 0 destroyed.
```

## Часть 1. Что внутри

```bash
tf state list
tf state show local_file.a | grep -E 'filename|content  '
grep -E '"(version|serial|terraform_version)"' terraform.tfstate
```

```text
local_file.a
local_file.b
    content              = "a"
    filename             = "./a.txt"
  "version": 4,
  "terraform_version": "1.17.3",
  "serial": 3,
```

Состояние связывает имя в коде с настоящим объектом.

## Часть 2. Потеря состояния

```bash
mv terraform.tfstate lost.json; mv terraform.tfstate.backup lost.backup 2>/dev/null
tf plan | grep Plan:; ls *.txt
mv lost.json terraform.tfstate; tf plan | head -3 | tail -1
```

```text
Plan: 2 to add, 0 to change, 0 to destroy.
a.txt
b.txt
No changes. Your infrastructure matches the configuration.
```

**Проверка:** файлы на месте, но без состояния Terraform о них не знает и хочет создать заново. В облаке это дало бы второй комплект или ошибки «уже существует».

## Часть 3. Два запуска сразу

```bash
cat > slow.tf <<'EOT'
resource "terraform_data" "slow" {
  provisioner "local-exec" { command = "sleep 8" }
}
EOT
tf apply -auto-approve > first.log & sleep 4
tf apply -auto-approve | grep -E 'Error|Operation'
wait; tail -1 first.log
```

```text
Error: Error acquiring the state lock
Error message: resource temporarily unavailable
  Operation: OperationTypeApply
Apply complete! Resources: 1 added, 0 changed, 0 destroyed.
```

**Проверка:** второй запуск остановлен блокировкой. `-lock-timeout=60s` заставит его подождать, а `force-unlock` нужен, только если первый запуск умер.

## Часть 4. Перестать управлять

```bash
rm slow.tf; tf apply -auto-approve | tail -1
tf state rm local_file.b | tail -1
tf plan | grep -E '^  #|Plan:'
```

```text
Apply complete! Resources: 0 added, 0 changed, 1 destroyed.
Successfully removed 1 resource instance(s).
  # local_file.b will be created
Plan: 1 to add, 0 to change, 0 to destroy.
```

**Проверка:** файл `b.txt` остался, но Terraform о нём забыл и хочет создать снова. Поэтому вместе с командой убирают и блок из кода.

## Часть 5. Другое место хранения

```bash
cat > backend.tf <<'EOT'
terraform {
  backend "local" { path = "shared/shop.tfstate" }
}
EOT
tf plan | grep -E 'Error|Backend' | head -2
echo yes | tf init -migrate-state | grep -E 'success|Successfully' | head -1
ls shared; tf state list
```

```text
Error: Backend initialization required, please run "terraform init"
Successfully configured the backend "local"! Terraform will automatically
shop.tfstate
local_file.a
```

**Проверка:** состояние перенесено. В команде так переходят на общее хранилище с блокировкой, например S3.

## Часть 6. Копия

```bash
tf state pull > copy.json; grep -c '"type"' copy.json
```

```text
2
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
