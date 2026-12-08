---
title: "GitHub CLI (gh): продвинутая теория"
lang: ru
track: cicd
kind: library
doc: advanced
slug: gh
part: 2
tags: [cicd, github-cli, github-actions, automation, rest-api]
versions: "GitHub CLI 2.106.1"
status: draft
updated: 2026-12-08
---

# GitHub CLI (gh): продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Запрос и фильтрация

```console
$ gh api 'repos/{owner}/{repo}/actions/runs' --jq '.workflow_runs[] | [.id, .name, .conclusion] | @tsv'
101	ci	success
102	ci	failure
```

`{owner}` и `{repo}` подставляются из текущего репозитория или `GH_REPO`. `--jq` работает без установленного `jq`.

## Постраничные ответы

```console
$ gh api 'repos/{owner}/{repo}/actions/runs' --jq '.workflow_runs | length'
2
$ gh api 'repos/{owner}/{repo}/actions/runs' --paginate --jq '.workflow_runs[].id'
101
102
103
$ gh api 'repos/{owner}/{repo}/actions/runs' --paginate --slurp
[{"total_count": 3, "workflow_runs": [{"id": 101, "name": "ci", "conclusion": "success", "head_branch": "main"}, {"id": 102, "name": "ci", "conclusion": "failure", "head_branch": "feature/x"}]},{"total_count": 3, "workflow_runs": [{"id": 103, "name": "release", "conclusion": "success", "head_branch": "main"}]}]
```

Без `--paginate` получена только первая страница. С ним `--jq` применяется к каждой странице по очереди, а `--slurp` собирает страницы в общий массив (с `--jq` и `--template` он не совмещается).

```console
$ gh api 'repos/{owner}/{repo}/actions/runs' --paginate --jq '.workflow_runs[] | select(.conclusion == "failure") | .head_branch'
feature/x
```

## Шаблоны Go

```console
$ gh api 'repos/{owner}/{repo}/actions/runs' --template '{{range .workflow_runs}}{{.id}} {{.head_branch}}{{"\n"}}{{end}}'
101 main
102 feature/x
```

## Поля и методы

```console
$ gh api echo -f count=5 -F total=5 -F draft=true -f tag=true
{"method": "POST", "query": "", "body": {"count": "5", "draft": true, "tag": "true", "total": 5}}
```

`-f` всегда передаёт строку. `-F` преобразует `true`, `false`, `null` и целые числа, а значение `@файл` читает из файла. Наличие полей меняет метод на POST:

```console
$ gh api echo -X GET -f per_page=50
{"method": "GET", "query": "per_page=50", "body": null}
$ gh api echo -X PATCH -f state=closed
{"method": "PATCH", "query": "", "body": {"state": "closed"}}
```

При `-X GET` поля уходят в строку запроса.

## Ошибки

```console
$ gh api 'repos/{owner}/{repo}/nothing'
{"message": "Not Found", "status": "404"}gh: Not Found (HTTP 404)
$ echo $?
1
```

GitHub часто отвечает 404 и на отсутствие прав, чтобы не раскрывать существование приватного ресурса: проверьте права токена.

## Псевдонимы и настройки

```console
$ gh alias set failed 'run list --status failure --limit 5'
$ gh alias set co 'pr checkout'
X Could not create alias co: name already taken, use the --clobber flag to overwrite it
$ gh alias list
co: pr checkout
failed: run list --status failure --limit 5
```

Имя `co` занято встроенным псевдонимом, поэтому повторное задание отклонено; перезаписать можно флагом `--clobber`.

```console
$ gh config set git_protocol ssh
$ gh config get git_protocol
ssh
```

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [02 · Git workflows](../../modules/02-git-workflows/overview.ru.md)
- [06 · Секреты и окружения](../../modules/06-secrets-and-environments/overview.ru.md)
- [10 · Релизы и версии](../../modules/10-releases-and-versioning/overview.ru.md)
- [15 · Цепочка поставок](../../modules/15-supply-chain/overview.ru.md)
- [actionlint](../../tools/actionlint/overview.ru.md)
- [act](../../tools/act/overview.ru.md)

## Источники

- [GitHub CLI manual](https://cli.github.com/manual/)
- [gh api](https://cli.github.com/manual/gh_api)
- [Using GitHub CLI in workflows](https://docs.github.com/en/actions/how-tos/write-workflows/choose-what-workflows-do/use-github-cli)
- [Automatic token authentication](https://docs.github.com/en/actions/concepts/security/github_token)
