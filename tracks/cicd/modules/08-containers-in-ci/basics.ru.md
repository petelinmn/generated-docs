---
title: "Контейнеры в CI: базовая теория"
lang: ru
track: cicd
kind: module
doc: basics
slug: 08-containers-in-ci
part: 2
tags: [ci,docker,github-actions,buildx,ghcr,service-containers,container-registry]
versions: "GitHub Actions, docker/build-push-action@v7, setup-buildx-action@v4, login-action@v4, metadata-action@v6, act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-28
---

# Контейнеры в CI: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [04 · Сборка и тесты в CI](../04-build-and-test/basics.ru.md) и [Docker: Dockerfile](../../../docker/modules/03-dockerfile/overview.ru.md). Workflow проверены actionlint 1.7.12 и запущены локально через act 0.2.99 (`act -P ubuntu-latest=catthehacker/ubuntu:act-latest`). В выводе — строки лога act (`[Workflow/job] | …`): на GitHub лог оформлен иначе, но шаги выполняются те же. Длинные пути сокращены до `…`. В act образ собирается в Docker вашей машины, поэтому в примере выбран драйвер `docker` и тег с префиксом `learn/`; после проверки образ удалён.

## О чём этот модуль

Артефакт современного приложения — часто контейнерный образ: его собирают в CI, помечают тегами и публикуют в реестр, откуда его берут окружения. Без продуманного порядка инструкций сборка тратит минуты на переустановку зависимостей, а без системы тегов непонятно, какой образ развёрнут. Модуль объясняет сборку образа, слои и кэш, теги, публикацию в GitHub Container Registry (GHCR) и контейнеры-службы (service containers) для тестов; сквозной сценарий моделирует кэш слоёв и вычисление тегов на Python. Опирается на [модуль 07](../07-reusable-workflows-and-actions/basics.ru.md) (повторное использование шагов сборки) и на трек [Docker](../../../docker/overview.ru.md): образ, слой, Dockerfile.

К концу модуля читатель умеет:

- расположить инструкции Dockerfile так, чтобы кэш слоёв работал;
- выбрать теги образа для ветки, коммита и выпуска;
- объяснить, как образ публикуется в GHCR;
- назвать назначение service containers.

## Сборка образа

Проект — `price.py` из [модуля 04](../04-build-and-test/basics.ru.md#проект-для-примеров) и Dockerfile:

```dockerfile
FROM python:3.12-alpine
WORKDIR /app
COPY price.py .
CMD ["python", "-c", "from price import total; print(total([(10.0, 2), (5.5, 1)], 0.1))"]
```

```yaml
name: Image
on: workflow_dispatch
jobs:
  build:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - uses: docker/setup-buildx-action@v4
        with:
          driver: docker
      - uses: docker/build-push-action@v7
        with:
          context: .
          load: true
          push: false
          tags: learn/shop:ci
      - run: docker run --rm learn/shop:ci
```

```console
$ act workflow_dispatch -W .github/workflows/image.yml
[Image/build]   | #5 [1/3] FROM docker.io/library/python:3.12-alpine@sha256:c5ba…
[Image/build]   | #6 [2/3] WORKDIR /app
[Image/build]   | #7 [3/3] COPY price.py .
[Image/build]   | #8 exporting to image
[Image/build]   | #8 naming to docker.io/learn/shop:ci
[Image/build]   ✅  Success - Main docker/build-push-action@v7
[Image/build]   | 22.95
[Image/build]   ✅  Success - Main docker run --rm learn/shop:ci
[Image/build] 🏁  Job succeeded
```

| Шаг | Зачем |
|---|---|
| `docker/setup-buildx-action@v4` | настраивает Buildx; по умолчанию создаёт сборщик с драйвером `docker-container`, здесь — `docker`, чтобы собрать прямо в Docker раннера |
| `docker/build-push-action@v7` | сборка BuildKit; `context: .` — папка после checkout |
| `load: true` | образ попадает в локальный Docker и доступен `docker run` |
| `push: false` | ничего не отправлять в реестр (значение по умолчанию) |

## Теги

`docker/metadata-action@v6` строит теги и OCI-метки из события. Примеры из его документации:

| Событие | `type=ref,event=branch`, `type=ref,event=pr`, `type=semver` (`{{version}}`, `{{major}}.{{minor}}`) |
|---|---|
| push в `main` | `main` |
| тег `v1.2.3` | `1.2.3`, `1.2`, `latest` |
| PR №2 | `pr-2` |

- `type=sha` добавляет тег `sha-<короткий хеш>` — по нему всегда понятно, из какого коммита образ.
- `latest` генерируется автоматически для тегов и semver; для веток — нет.
- Без `tags` у metadata-action действуют правила по умолчанию: ветка, тег, PR и `schedule`.

## Публикация в GHCR

```yaml
name: Publish
on:
  push:
    branches: [main]
    tags: ["v*"]
  pull_request:
jobs:
  image:
    runs-on: ubuntu-latest
    permissions:
      contents: read
      packages: write
    steps:
      - uses: actions/checkout@v7
      - id: meta
        uses: docker/metadata-action@v6
        with:
          images: ghcr.io/${{ github.repository }}
          tags: |
            type=ref,event=branch
            type=ref,event=pr
            type=semver,pattern={{version}}
            type=semver,pattern={{major}}.{{minor}}
            type=sha
      - if: github.event_name != 'pull_request'
        uses: docker/login-action@v4
        with:
          registry: ghcr.io
          username: ${{ github.actor }}
          password: ${{ secrets.GITHUB_TOKEN }}
      - uses: docker/setup-buildx-action@v4
      - uses: docker/build-push-action@v7
        with:
          context: .
          push: ${{ github.event_name != 'pull_request' }}
          tags: ${{ steps.meta.outputs.tags }}
          labels: ${{ steps.meta.outputs.labels }}
          cache-from: type=gha
          cache-to: type=gha,mode=max
```

- `permissions: packages: write` — право `GITHUB_TOKEN` на запись в GitHub Packages; личный токен не нужен.
- `docker/login-action` с `ghcr.io`, `github.actor` и `GITHUB_TOKEN`.
- На PR вход пропускается, а `push` вычисляется в `false`: образ только собирается.
- `cache-from`/`cache-to: type=gha` — кэш слоёв в кэше GitHub Actions ([продвинутая теория](advanced.ru.md#кэш-сборки-typegha)).

Workflow проверен actionlint; публикация в реестр в act не запускалась — её проверяют в своём тестовом репозитории.

## Service containers для тестов

```yaml
name: Services
on: workflow_dispatch
jobs:
  db-test:
    runs-on: ubuntu-latest
    container: postgres:17-alpine
    services:
      postgres:
        image: postgres:17-alpine
        env:
          POSTGRES_PASSWORD: postgres
        options: >-
          --health-cmd pg_isready
          --health-interval 5s
          --health-timeout 5s
          --health-retries 5
    steps:
      - name: Query the service
        env:
          PGHOST: postgres
          PGUSER: postgres
          PGPASSWORD: postgres
        run: |
          psql -tAc "select 'server ' || current_setting('server_version')"
          psql -tAc "create table orders(id int, total numeric); insert into orders values (1, 22.95); select sum(total) from orders"
```

```console
$ act workflow_dispatch -W .github/workflows/services.yml
[Services/db-test]   | server 17.11
[Services/db-test]   | CREATE TABLE
[Services/db-test]   | INSERT 0 1
[Services/db-test]   | 22.95
[Services/db-test] 🏁  Job succeeded
```

- `services.<метка>` — контейнер, который раннер запускает до шагов и останавливает после job.
- `options` — флаги `docker create`; health check заставляет раннер ждать, пока сервис станет healthy.
- Job выполняется в контейнере (`container:`), поэтому сервис доступен по имени метки `postgres`, а порты публиковать не нужно.
- Если job идёт прямо на раннере, порт пробрасывают и обращаются к `localhost`:

```yaml
jobs:
  db-test:
    runs-on: ubuntu-latest
    services:
      postgres:
        image: postgres:17-alpine
        env:
          POSTGRES_PASSWORD: postgres
        ports:
          - 5432:5432
        options: >-
          --health-cmd pg_isready
          --health-interval 5s
          --health-timeout 5s
          --health-retries 5
    steps:
      - run: pg_isready -h localhost -p 5432
```

## Типичные ошибки новичков

- ❌ Ждать, что собранный образ виден `docker run` → ✅ `load: true` (или `push` и `docker pull`).
- ❌ Публиковать образ на каждом PR → ✅ `push` только на `main` и тегах.
- ❌ Личный токен для GHCR → ✅ `GITHUB_TOKEN` и `packages: write`.
- ❌ Тесты стартуют раньше, чем база готова → ✅ health check в `options`.
- ❌ `localhost` в job-контейнере → ✅ имя метки сервиса.

## Аналогия: слоёный пирог

Образ — слоёный пирог: каждый слой печётся поверх предыдущего. Если изменили верхний слой, нижние остаются готовыми; но если изменили нижний, все слои над ним придётся печь заново. Поэтому редко меняющееся (зависимости) кладут вниз, а часто меняющееся (исходный код) — наверх. Этикетка на коробке (тег) говорит, что внутри: номер выпуска, дата, коммит.

```mermaid
flowchart TD
  F[FROM python:3.13-slim] --> R[COPY requirements.txt]
  R --> P[RUN pip install]
  P --> S[COPY source]
  S --> C[CMD]
  S -.changes often.-> X[only these layers rebuild]
```

## Сценарий: кэш слоёв и теги

Функция `build` моделирует кэш слоёв Docker: ключ каждой инструкции — хэш предыдущего ключа, текста инструкции и содержимого копируемых файлов, так что изменение сбрасывает кэш этой и всех последующих инструкций. Два Dockerfile различаются порядком: `bad` копирует весь код до установки зависимостей, `good` сначала копирует только `requirements.txt`. Функция `tags` упрощённо повторяет правила `docker/metadata-action`. Скрипт `image.py` использует только стандартную библиотеку (Python 3.13):

```python
import hashlib

def h(*parts):
    return hashlib.sha256("|".join(parts).encode()).hexdigest()[:6]

def build(dockerfile, files, cache):
    """Each instruction's cache key = hash(previous key, text, content of copied files)."""
    key, rebuilt = "base", []
    for instr in dockerfile:
        content = ""
        if instr.startswith("COPY"):
            src = instr.split()[1]
            content = "".join(files[f] for f in sorted(files) if src == "." or f == src)
        key = h(key, instr, content)
        if key not in cache:
            cache.add(key)
            rebuilt.append(instr)
    return rebuilt

bad  = ["FROM python:3.13-slim", "COPY . /app", "RUN pip install -r requirements.txt", "CMD python app.py"]
good = ["FROM python:3.13-slim", "COPY requirements.txt /app/", "RUN pip install -r requirements.txt", "COPY . /app", "CMD python app.py"]
files = {"requirements.txt": "flask==3.0\n", "app.py": "print('v1')\n"}

for name, df in (("copy-all-first", bad), ("deps-first", good)):
    cache = set()
    first = build(df, files, cache)
    files["app.py"] = "print('v2')\n"                       # only source code changes
    second = build(df, files, cache)
    files["app.py"] = "print('v1')\n"
    print(f"{name}: first build {len(first)} layers, after code change {len(second)} rebuilt -> {second}")

# Tags in the style of docker/metadata-action (simplified).
def tags(ref, sha, default_branch="main"):
    out = [f"sha-{sha[:7]}"]
    if ref.startswith("refs/tags/v"):
        v = ref.removeprefix("refs/tags/v")
        major, minor, _ = v.split(".")
        out += [v, f"{major}.{minor}", major, "latest"]
    elif ref == f"refs/heads/{default_branch}":
        out.append("main")
    elif ref.startswith("refs/heads/"):
        out.append(ref.removeprefix("refs/heads/").replace("/", "-"))
    return out
sha = "3f2a9c1d77e0b5"
for ref in ("refs/heads/main", "refs/heads/feature/login", "refs/tags/v1.4.2"):
    print(ref, "->", tags(ref, sha))
```

```text
copy-all-first: first build 4 layers, after code change 3 rebuilt -> ['COPY . /app', 'RUN pip install -r requirements.txt', 'CMD python app.py']
deps-first: first build 5 layers, after code change 2 rebuilt -> ['COPY . /app', 'CMD python app.py']
refs/heads/main -> ['sha-3f2a9c1', 'main']
refs/heads/feature/login -> ['sha-3f2a9c1', 'feature-login']
refs/tags/v1.4.2 -> ['sha-3f2a9c1', '1.4.2', '1.4', '1', 'latest']
```

### Разбор

- Кэш: после правки только `app.py` вариант `copy-all-first` пересобирает три слоя, включая долгую установку зависимостей, а `deps-first` — два (`COPY . /app` и `CMD`), потому что слой с `pip install` зависит лишь от `requirements.txt` и берётся из кэша. На реальном проекте это разница между секундами и минутами.
- Теги: каждая сборка получает неизменяемый тег `sha-<7 символов>`, по которому всегда можно найти исходный коммит. Ветка `main` добавляет подвижный тег `main`, функциональная ветка — безопасное имя `feature-login` (слеш заменён), а тег Git `v1.4.2` даёт `1.4.2`, `1.4`, `1` и `latest`. Подвижные теги удобны, но указывают на разные образы в разное время, поэтому развёртывание ссылается на `sha-…` или на дайджест.

## Когда что использовать

| Приём | Подходит | Не подходит, лучше |
|---|---|---|
| зависимости до кода в Dockerfile | любой проект с установкой пакетов | код и зависимости в одном файле без установки |
| тег `sha-…` | развёртывание и откат | демонстрация: достаточно `latest` |
| подвижный тег (`1`, `latest`) | потребители хотят «последнюю» версию | продакшен-развёртывание: нужна воспроизводимость |
| service container | тесты с БД или очередью | чисто юнит-тесты: подмены |

Сравнение: многоступенчатая сборка (multi-stage) уменьшает итоговый образ, а кэш слоёв ускоряет сборку; в CI кэш можно хранить в реестре или в кэше GitHub ([скорость конвейера](../17-performance-and-monorepos/basics.ru.md)). Безопасность образов — в [цепочке поставок](../15-supply-chain/basics.ru.md).

## Попробуйте сами

1. Измените `requirements.txt` в варианте `deps-first`. Сколько слоёв пересоберётся?
2. Какие теги получит `refs/tags/v2.0.0`?
3. Почему `latest` нельзя использовать для откатов?

<details>
<summary>Ответы</summary>

1. Четыре из пяти: изменился `COPY requirements.txt`, и кэш сброшен для него и всех последующих инструкций; `FROM` остаётся в кэше. Порядок слоёв — это порядок зависимости от изменений.
2. `sha-…`, `2.0.0`, `2.0`, `2` и `latest`.
3. `latest` движется: после нового выпуска он указывает на другой образ, и «вернуть последний рабочий» невозможно. Откат требует неизменяемого тега или дайджеста.

</details>

## Итоги

- Слои кэшируются по порядку: редко меняющееся кладут вниз, часто меняющееся — вверх.
- Образ получает неизменяемый тег с хэшем коммита и подвижные теги для удобства.
- Образ публикуется в реестр (GHCR) после успешных проверок.
- Service containers дают тестам настоящие БД и очереди.

**Дальше:** образ собран и опубликован; как задать минимальный уровень качества, ниже которого изменение не принимается — линтеры и пороги покрытия — в модуле [«Контроль качества»](../09-quality-gates/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Реестры и теги образов: [Docker: реестры и CI](../../../docker/modules/11-registries-and-ci/overview.ru.md)
- Права `GITHUB_TOKEN`: [06 · Секреты и окружения](../06-secrets-and-environments/advanced.ru.md#права-github_token)

## Источники

- [docker/build-push-action](https://github.com/docker/build-push-action)
- [docker/metadata-action](https://github.com/docker/metadata-action)
- [GitHub Docs: Publishing and installing a package with GitHub Actions](https://docs.github.com/en/packages/managing-github-packages-using-github-actions-workflows/publishing-and-installing-a-package-with-github-actions)
- [GitHub Docs: Creating PostgreSQL service containers](https://docs.github.com/en/actions/tutorials/use-containerized-services/create-postgresql-service-containers)
