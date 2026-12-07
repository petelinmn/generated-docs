---
title: "Упражнения: GitHub CLI (gh)"
lang: ru
track: cicd
kind: library
doc: exercises
slug: gh
part: 2
tags: [cicd, github-cli, github-actions, automation, rest-api]
versions: "GitHub CLI 2.106.1"
status: draft
updated: 2026-12-07
---

# Упражнения: GitHub CLI (gh)

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Ветки упавших запусков

**Задача:** выведите ветки запусков с `failure` из всех страниц.

**Ожидаемый результат:** имя ветки.

<details><summary>Подсказка</summary>

`--paginate` и `select`.

</details>

<details><summary>Решение</summary>

```console
$ gh api repos/{owner}/{repo}/actions/runs --paginate --jq '.workflow_runs[] | select(.conclusion == "failure") | .head_branch'
feature/x
```

</details>

## 2. Типы полей

**Задача:** отправьте число и строку с одинаковыми цифрами.

**Ожидаемый результат:** в теле `5` и `"5"`.

<details><summary>Подсказка</summary>

`-F` и `-f`.

</details>

<details><summary>Решение</summary>

```console
$ gh api echo -F retries=5 -f build=5
{"method": "POST", "query": "", "body": {"build": "5", "retries": 5}}
```

</details>

## 3. Список успешных

**Задача:** выведите id успешных запусков по всем страницам, по одному на строке.

**Ожидаемый результат:** два числа.

<details><summary>Подсказка</summary>

`--slurp` не совмещается с `--jq`: фильтруйте постранично.

</details>

<details><summary>Решение</summary>

```console
$ gh api repos/{owner}/{repo}/actions/runs --paginate --jq '.workflow_runs[] | select(.conclusion == "success") | .id'
101
103
```

</details>
