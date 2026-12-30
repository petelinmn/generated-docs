---
title: "Упражнения: Terraform в CI/CD"
lang: ru
track: terraform
kind: module
doc: exercises
slug: 09-ci-cd
part: 3
tags: [terraform, ci-cd, plan-review, oidc, automation]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Упражнения: Terraform в CI/CD

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Скрипт дрейфа

**Задача:** вывести `drift`, если есть изменения.

**Ожидаемый результат:** различает 0, 1, 2.

<details><summary>Подсказка</summary>

`$?`.

</details>

<details><summary>Решение</summary>

```bash
terraform plan -detailed-exitcode >/dev/null
case $? in
  0) echo "clean" ;;
  2) echo "drift" ;;
  *) echo "error"; exit 1 ;;
esac
```

</details>

## 2. 🟡 План для человека

**Задача:** превратить план-файл в текст.

**Ожидаемый результат:** файл `plan.txt`.

<details><summary>Подсказка</summary>

`show`.

</details>

<details><summary>Решение</summary>

```bash
terraform show -no-color tfplan > plan.txt
```

</details>

## 3. 🔴 Счёт удалений

**Задача:** посчитать удаляемые ресурсы по JSON плана.

**Ожидаемый результат:** число.

<details><summary>Подсказка</summary>

`resource_changes[].change.actions`.

</details>

<details><summary>Решение</summary>

```bash
terraform show -json tfplan | node -e "let s='';process.stdin.on('data',d=>s+=d).on('end',()=>console.log((JSON.parse(s).resource_changes||[]).filter(r=>r.change.actions.includes('delete')).length))"
```

</details>
