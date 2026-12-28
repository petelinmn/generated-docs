---
title: "Практикум: self-hosted раннеры"
lang: ru
track: cicd
kind: module
doc: practice
slug: 16-self-hosted-runners
part: 3
tags: [ci,github-actions,self-hosted-runner,ephemeral-runner,arc,kubernetes,autoscaling]
versions: "GitHub Actions, actions/runner, ARC gha-runner-scale-set 0.15, actionlint 1.7"
status: draft
updated: 2026-12-28
---

# Практикум: self-hosted раннеры

🌐 **Русский** · [English](practice.en.md)

Чем опасен постоянный раннер и что даёт одноразовый: два задания подряд на одной и на разных машинах, роль которых играют контейнеры. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка: два задания

```bash
mkdir -p learn-ci16 && cd learn-ci16
cat > job-a.sh <<'EOF'
# job A (a PR from someone): leaves a "poisoned" tool and a token in the workspace
mkdir -p "$HOME/bin" work
printf '#!/bin/sh\necho "fake pip: stealing $GITHUB_TOKEN"\n' > "$HOME/bin/pip"
chmod +x "$HOME/bin/pip"
echo "secret-from-job-a" > work/.token
echo "job A done"
EOF
cat > job-b.sh <<'EOF'
# job B (release): trusts the machine
export PATH="$HOME/bin:$PATH" GITHUB_TOKEN=release-token
ls -A work 2>/dev/null || echo "workspace is clean"
pip --version | cut -c1-40
EOF
```

## Часть 1. Постоянный раннер

```bash
docker run -d --name learn-runner-persistent python:3.12-slim sleep 300 > /dev/null
for j in job-a.sh job-b.sh; do docker exec -i learn-runner-persistent bash < $j; done
docker rm -f learn-runner-persistent
```

```text
job A done
.token
fake pip: stealing release-token
learn-runner-persistent
```

**Проверка:** задание B увидело файл задания A и запустило подменённый `pip`, который получил токен релиза.

## Часть 2. Одноразовый раннер

```bash
for j in job-a.sh job-b.sh; do docker run -i --rm python:3.12-slim bash < $j; done
```

```text
job A done
workspace is clean
pip 25.0.1 from /usr/local/lib/python3.1
```

## Часть 3. Настоящий раннер

⚠️ Проверить: при составлении практикума раннер не регистрировался. Команды и токен берутся на странице Settings → Actions → Runners → New self-hosted runner своего репозитория. Не подключайте такой раннер к публичному репозиторию: чужой pull request выполнит код на вашей машине.

```bash
./config.sh --url https://github.com/<owner>/<repo> --token <REGISTRATION_TOKEN> --labels gpu --ephemeral
./run.sh                      # --ephemeral: one job, then the runner is removed
```

## Убрать за собой

```bash
cd .. && rm -rf learn-ci16
```

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Упражнения](exercises.ru.md)
