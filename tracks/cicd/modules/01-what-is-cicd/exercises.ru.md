---
title: "Упражнения: Что такое CI/CD"
lang: ru
track: cicd
kind: module
doc: exercises
slug: 01-what-is-cicd
part: 1
tags: [ci-cd,ci,continuous-delivery,continuous-deployment,pipeline,artifact,trunk-based-development]
versions: "GitHub Actions (actions/checkout@v7, setup-python@v7), act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-04
---

# Упражнения: Что такое CI/CD

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Workflow запускайте в своём тестовом репозитории или локально через act.

## 1. 🟢 Локальный конвейер

**Задача:** напишите `ci.sh` для проекта `calc` (линтер, тесты, архив с SHA в имени), затем внесите ошибку в `add` и убедитесь, что скрипт падает.

**Ожидаемый результат:** `exit=0` с архивом `calc-<sha>.tar.gz`, после ошибки — `exit=1`.

<details><summary>Подсказка</summary>

`set -euo pipefail`, `git rev-parse --short HEAD`.

</details>

<details><summary>Решение</summary>

```bash
#!/usr/bin/env bash
set -euo pipefail
echo "== lint";    python -m py_compile calc.py test_calc.py
echo "== test";    python -m unittest -q
echo "== package"; mkdir -p dist; tar -czf "dist/calc-$(git rev-parse --short HEAD).tar.gz" calc.py
ls dist
```

```console
$ bash ci.sh; echo "exit=$?"
…
OK
== package
calc-b6d1067.tar.gz
exit=0
$ sed -i 's/a + b/a - b/' calc.py; bash ci.sh; echo "exit=$?"
== lint
== test
…
AssertionError: -1 != 5
FAILED (failures=1)
exit=1
```

</details>

## 2. 🟡 Конвейер в GitHub Actions

**Задача:** опишите тот же конвейер в `.github/workflows/ci.yml` для push в `main` и pull request, проверьте actionlint и запустите (на GitHub или `act push`).

**Ожидаемый результат:** `actionlint` без замечаний, job `test` зелёный.

<details><summary>Подсказка</summary>

`actions/checkout@v7`, `actions/setup-python@v7`.

</details>

<details><summary>Решение</summary>

```yaml
name: CI
on:
  push:
    branches: [main]
  pull_request:
jobs:
  test:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - uses: actions/setup-python@v7
        with:
          python-version: "3.13"
      - run: python -m py_compile calc.py test_calc.py
      - run: python -m unittest -v
```

</details>

## 3. 🟡 Найдите ошибку

**Задача:** в workflow шаг тестов записан как `python -m unittest -v || true`. Почему PR с упавшим тестом зелёный и как исправить?

**Ожидаемый результат:** после исправления job с упавшим тестом красный.

<details><summary>Подсказка</summary>

Что возвращает `команда || true`?

</details>

<details><summary>Решение</summary>

Шаг `python -m unittest -v || true` всегда успешен: `|| true` превращает любой код выхода в 0. Уберите его:

```yaml
      - run: python -m unittest -v
```

</details>

## 4. 🔴 Собрать один раз

**Задача:** сделайте workflow: job `build` собирает архив и `SHA256SUMS`, jobs `deploy-staging` и `deploy-production` по цепочке скачивают артефакт и проверяют сумму.

**Ожидаемый результат:** оба развёртывания печатают `calc-<sha>.tar.gz: OK` для одного и того же файла.

<details><summary>Подсказка</summary>

`needs`, `upload-artifact`/`download-artifact`; считайте сумму внутри `dist`. В act используйте `@v4` этих actions и `--artifact-server-path`.

</details>

<details><summary>Решение</summary>

```yaml
name: Release
on:
  push:
    branches: [main]
jobs:
  build:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - run: python3 -m unittest -q
      - run: |
          mkdir -p dist
          tar -czf "dist/calc-${GITHUB_SHA::7}.tar.gz" calc.py
          cd dist && sha256sum *.tar.gz | tee SHA256SUMS
      - uses: actions/upload-artifact@v7
        with:
          name: calc
          path: dist/
  deploy-staging:
    needs: build
    runs-on: ubuntu-latest
    steps:
      - uses: actions/download-artifact@v8
        with:
          name: calc
      - run: sha256sum -c SHA256SUMS && echo "deploying $(ls *.tar.gz) to staging"
  deploy-production:
    needs: deploy-staging
    runs-on: ubuntu-latest
    steps:
      - uses: actions/download-artifact@v8
        with:
          name: calc
      - run: sha256sum -c SHA256SUMS && echo "deploying $(ls *.tar.gz) to production"
```

</details>
