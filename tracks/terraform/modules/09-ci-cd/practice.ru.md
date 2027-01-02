---
title: "Практикум: Terraform в CI/CD"
lang: ru
track: terraform
kind: module
doc: practice
slug: 09-ci-cd
part: 3
tags: [terraform, ci-cd, plan-review, oidc, automation]
versions: "Terraform 1.17"
status: draft
updated: 2027-01-02
---

# Практикум: Terraform в CI/CD

🌐 **Русский** · [English](practice.en.md)

Шаги конвейера выполняются вручную: проверка, план в файле, применение именно этого плана и поиск расхождений.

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
variable "version_tag" { default = "1.0" }
resource "local_file" "release" {
  filename = "${path.module}/release.txt"
  content  = var.version_tag
}
EOT
```

## Часть 1. Проверки в запросе на изменение

```bash
tf fmt -check -recursive && echo "format ok"
tf init -backend=false -input=false | grep success
tf validate
```

```text
format ok
Terraform has been successfully initialized!
Success! The configuration is valid.
```

Этим шагам не нужны ни доступ к облаку, ни состояние.

## Часть 2. План как файл

```bash
tf init -input=false | grep success
tf plan -input=false -out=tfplan | grep Plan:
tf show tfplan | grep -E '^  #|content  '
tf show -json tfplan | grep -oE '"actions":\[[^]]*\]' | sort | uniq -c
tf apply -input=false tfplan | tail -1
```

```text
Terraform has been successfully initialized!
Plan: 1 to add, 0 to change, 0 to destroy.
  # local_file.release will be created
      + content              = "1.0"
      1 "actions":["create"]
Apply complete! Resources: 1 added, 0 changed, 0 destroyed.
```

**Проверка:** применён ровно тот план, который просмотрен: подтверждение больше не спрашивается.

## Часть 3. Запретить удаление

```bash
tf plan -destroy -out=danger >/dev/null
if tf show -json danger | grep -q '"actions":\["delete"\]'; then echo "blocked: the plan deletes resources"; fi
```

```text
blocked: the plan deletes resources
```

Такую проверку ставят в конвейер перед применением.

## Часть 4. Устаревший план

```bash
tf plan -var version_tag=2.0 -out=plan-a | grep Plan:
tf apply -auto-approve -var version_tag=1.5 | tail -1
tf apply plan-a | grep -A3 Error; cat release.txt; echo
```

```text
Plan: 1 to add, 0 to change, 1 to destroy.
Apply complete! Resources: 1 added, 0 changed, 1 destroyed.
Error: Saved plan is stale
The given plan file can no longer be applied because the state was changed by
another operation after the plan was created.
1.5
```

**Проверка:** между планом и применением состояние изменилось, и старый план отклонён. Его нужно построить заново.

## Часть 5. Расхождение

```bash
echo manual > release.txt
tf plan -input=false -var version_tag=1.5 -detailed-exitcode >/dev/null; echo "exit code $?"
tf apply -auto-approve -var version_tag=1.5 | tail -1
tf plan -input=false -var version_tag=1.5 -detailed-exitcode >/dev/null; echo "exit code $?"
```

```text
exit code 2
Apply complete! Resources: 1 added, 0 changed, 0 destroyed.
exit code 0
```

**Проверка:** 0 — изменений нет, 2 — есть, 1 — ошибка. Такую проверку запускают по расписанию.

## Часть 6. Секреты в плане

```bash
cat > secret.tf <<'EOT'
variable "token" {
  type      = string
  sensitive = true
}
resource "terraform_data" "s" { input = var.token }
EOT
docker exec -e TF_VAR_token=learn-token tf-practice terraform plan -out=p >/dev/null
tf show p | grep 'input'; tf show -json p | grep -c learn-token
```

```text
      + input  = (sensitive value)
1
```

**Проверка:** на экране значение скрыто, но в файле плана оно есть. Файл плана хранят недолго и с ограниченным доступом.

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
