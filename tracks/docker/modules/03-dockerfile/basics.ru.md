---
title: "Dockerfile: основы"
lang: ru
track: docker
kind: module
doc: basics
slug: 03-dockerfile
part: 1
tags: [docker,dockerfile,build-cache,entrypoint,cmd,dockerignore,pid1]
versions: "Docker Engine 29.6, BuildKit, Dockerfile syntax 1"
status: draft
updated: 2026-12-28
---

# Dockerfile: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [модуль 02](../02-images-and-registries/basics.ru.md). Вывод — из реальных сборок (Docker Engine 29.6, BuildKit). Рабочая папка содержит `app.py`, `requirements.txt` и `Dockerfile`; `app.py` печатает свои аргументы.

## О чём этот модуль

[Модуль 02](../02-images-and-registries/basics.ru.md) объяснил, что образ состоит из слоёв и имеет имя. Образ магазина надо уметь собирать повторяемо, из описания в файле, а не вручную через `docker commit`. К концу модуля читатель умеет:

- написать `Dockerfile` из пяти-семи инструкций и собрать по нему образ;
- объяснить, как работает кэш слоёв и почему порядок инструкций влияет на скорость сборки;
- различать `ENTRYPOINT` и `CMD` и менять аргументы запуска;
- понять, что такое контекст сборки.

## Модель: рецепт, который выполняется сверху вниз

**Dockerfile** — текстовый файл с инструкциями сборки. Каждая инструкция, меняющая файлы (`RUN`, `COPY`), создаёт слой. **Контекст сборки (build context)** — папка, которую `docker build` передаёт сборщику: из неё берёт файлы `COPY`. **Кэш слоёв** — повторное использование слоя, если инструкция и всё, что в неё входит (например, содержимое копируемых файлов), не изменились с прошлой сборки; после первого изменённого шага кэш для всех следующих шагов сбрасывается.

Аналогия: сборка — рецепт с готовыми полуфабрикатами. Если не изменился ни один из первых шагов, их результат берут с полки, и готовка начинается с первого изменённого шага. Поэтому то, что меняется редко (зависимости), ставят в начало, а то, что меняется часто (код), — в конец.

```mermaid
flowchart TD
  F[FROM alpine:3.20] --> W[WORKDIR /app]
  W --> C1[COPY deps.txt]
  C1 --> R[RUN install dependencies]
  R --> C2[COPY app.sh]
  C2 --> E[ENTRYPOINT and CMD]
  C2 -.->|code changed: only this step and below are rebuilt| E
```

## Первая сборка

```dockerfile
FROM python:3.12-alpine
WORKDIR /app
COPY requirements.txt .
RUN echo "installing dependencies" && cat requirements.txt
COPY app.py .
ENTRYPOINT ["python", "app.py"]
CMD ["--default"]
```

| Инструкция | Что делает |
|---|---|
| `FROM` | базовый образ, с него начинается сборка |
| `WORKDIR` | рабочая папка для следующих инструкций и для контейнера |
| `COPY источник цель` | копирует файлы из контекста сборки в образ |
| `RUN` | выполняет команду во время сборки и сохраняет результат слоем |
| `ENTRYPOINT` | что запускать при старте контейнера |
| `CMD` | аргументы по умолчанию для `ENTRYPOINT` (или команда, если его нет) |

Сборка: `docker build -t learn/app:1 .` — точка означает **контекст сборки** (текущую папку).

## Кэш слоёв

```console
$ docker build -t learn/app:1 .   # first build
[3/5] COPY requirements.txt .                  rebuilt
[4/5] RUN echo "installing dependencies" && ca rebuilt
[5/5] COPY app.py .                            rebuilt
$ (edit app.py) && docker build -t learn/app:2 .
[3/5] COPY requirements.txt .                  CACHED
[4/5] RUN echo "installing dependencies" && ca CACHED
[5/5] COPY app.py .                            rebuilt
```

После правки только `app.py` шаги `COPY requirements.txt` и `RUN` взяты из кэша (`CACHED`), пересобран только `COPY app.py`. Если бы `COPY . .` стоял *до* `RUN`, любая правка кода сбрасывала бы кэш установки зависимостей. Правило: сначала копируйте файлы зависимостей и устанавливайте их, затем копируйте код.

## ENTRYPOINT и CMD

```console
$ docker run --rm learn/app:2
app started with args: ['--default']
changed
$ docker run --rm learn/app:2 --custom 42   # args replace CMD, ENTRYPOINT stays
app started with args: ['--custom', '42']
changed
$ docker run --rm --entrypoint echo learn/app:2 override   # replaces ENTRYPOINT
override
```

- Аргументы после имени образа **заменяют `CMD`**, а `ENTRYPOINT` остаётся.
- Заменить `ENTRYPOINT` можно только флагом `--entrypoint`.
- Типичная схема: `ENTRYPOINT` — программа, `CMD` — аргументы по умолчанию.

## Сценарий: порядок инструкций и кэш

В папке `ctx` лежат `deps.txt` (список зависимостей), `app.sh` (код приложения магазина) и два Dockerfile. В `good.Dockerfile` сначала копируется `deps.txt`, затем идёт `RUN`, потом копируется код; в `bad.Dockerfile` весь контекст копируется одной командой `COPY . .` до `RUN`. Скрипт собирает оба варианта, меняет только код и собирает снова. Первая сборка идёт с `--no-cache`, чтобы результат не зависел от прошлых запусков:

`good.Dockerfile`:

```dockerfile
FROM alpine:3.20
WORKDIR /app
COPY deps.txt .
RUN echo "installing dependencies" && cat deps.txt
COPY app.sh .
ENTRYPOINT ["sh", "app.sh"]
CMD ["--default"]
```

`bad.Dockerfile`:

```dockerfile
FROM alpine:3.20
WORKDIR /app
COPY . .
RUN echo "installing dependencies" && cat deps.txt
ENTRYPOINT ["sh", "app.sh"]
CMD ["--default"]
```

`build.sh`:

```bash
#!/usr/bin/env bash
# Compare two Dockerfiles: after a code-only change, is the dependency step reused?
set -u
cd ctx
echo 'echo "shop api started with args: $*"' > app.sh      # version 1 of the code

build() {  # $1 variant, $2 tag, $3 extra flag; prints whether the RUN step came from the cache
  local log n
  log=$(docker build --progress=plain ${3:-} -f "$1.Dockerfile" -t "learn/shop-$1:$2" . 2>&1)
  n=$(echo "$log" | grep -E '^#[0-9]+ \[.*RUN echo' | head -1 | sed -E 's/^#([0-9]+).*/\1/')
  if echo "$log" | grep -qE "^#$n CACHED"; then echo "$1 build $2: RUN step CACHED"; else echo "$1 build $2: RUN step executed"; fi
}
for v in good bad; do build $v 1 --no-cache; done
echo 'echo "shop api started with args: $* (v2)"' > app.sh; echo "# $RANDOM$RANDOM" >> app.sh   # change only the code (the comment makes the file unique)
for v in good bad; do build $v 2; done
echo "run: $(docker run --rm learn/shop-good:2)"
echo "run: $(docker run --rm learn/shop-good:2 --custom 42)"
echo "override: $(docker run --rm --entrypoint echo learn/shop-good:2 override)"
docker rmi learn/shop-good:1 learn/shop-good:2 learn/shop-bad:1 learn/shop-bad:2 >/dev/null
```

```text
good build 1: RUN step executed
bad build 1: RUN step executed
good build 2: RUN step CACHED
bad build 2: RUN step executed
run: shop api started with args: --default (v2)
run: shop api started with args: --custom 42 (v2)
override: override
```

### Разбор

- Обе первые сборки выполняют шаг `RUN` (`--no-cache`).
- После правки только `app.sh` у `good` шаг `RUN` берётся из кэша (`CACHED`): `deps.txt` не менялся, а код копируется позже.
- У `bad` шаг `RUN` выполняется снова: `COPY . .` захватил изменившийся `app.sh`, слой изменился, и кэш сбросился для всех следующих шагов. В реальном проекте на этом месте стояла бы установка зависимостей на минуты.
- Запуск без аргументов даёт `--default` — значение `CMD`; аргументы после имени образа заменяют `CMD`, а `ENTRYPOINT` (`sh app.sh`) остаётся; `--entrypoint` заменяет сам `ENTRYPOINT`.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| повторяемая сборка образа | `Dockerfile` | `docker commit`: нельзя воспроизвести |
| программа с аргументами по умолчанию | `ENTRYPOINT` + `CMD` | только `CMD`, если пользователь должен легко подменять команду целиком |
| зависимости, которые меняются редко | копировать файл зависимостей до кода | `COPY . .` в начале |
| маленький итоговый образ | многоэтапная сборка ([модуль 07](../07-multi-stage-and-buildkit/basics.ru.md)) | один этап с компилятором |

Сравнение с аналогами: `Dockerfile` — декларативный, но выполняется по порядку; похожую роль играют сборщики без Docker (Buildpacks, Jib), которые строят образ из исходников без файла. Скрипт `build.sh` тоже работает со слоями и кэшем, но не повторяем между машинами так же просто.

## Попробуйте сами

1. Добавьте в конец `good.Dockerfile` вторую строку `CMD ["--second"]`. Какие аргументы получит приложение без параметров?
2. Измените `deps.txt` и пересоберите `good`. Какие шаги выполнятся заново?
3. Что случится, если запустить `docker build -f good.Dockerfile -t x` без точки?

<details>
<summary>Ответы</summary>

1. `--second`: если `CMD` указан несколько раз, действует последний (проверено запуском).
2. `COPY deps.txt`, затем `RUN` и `COPY app.sh`: кэш сбрасывается с первого изменившегося шага, и все следующие тоже выполняются заново.
3. Docker сообщит, что требуется контекст сборки (`docker buildx build` requires 1 argument): точка — обязательный аргумент.

</details>

## Типичные ошибки новичков

- ❌ `COPY . .` до установки зависимостей → ✅ сначала файл зависимостей, потом код.
- ❌ Много `RUN` на каждую мелочь → ✅ объединяйте связанные команды через `&&`.
- ❌ Путать `ENTRYPOINT` и `CMD` → ✅ программа и её аргументы по умолчанию.
- ❌ Забыть точку в `docker build` → ✅ нужен контекст сборки.

## Итоги

- `Dockerfile` описывает сборку образа повторяемо; инструкции `RUN` и `COPY` создают слои.
- Кэш слоёв пропускает неизменившиеся шаги; после первого изменённого шага все следующие выполняются заново.
- Сначала копируют редко меняющееся (файл зависимостей), потом часто меняющееся (код).
- `ENTRYPOINT` — программа, `CMD` — её аргументы по умолчанию; аргументы после имени образа заменяют `CMD`.
- Точка в `docker build` — контекст сборки: папка, из которой берутся файлы.

**Дальше:** контейнер забывает данные при удалении. Как их сохранить, — в [модуле 04](../04-volumes-and-data/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [02 · Образы и реестры](../02-images-and-registries/basics.ru.md)

## Источники

- [Dockerfile reference — Docker Docs](https://docs.docker.com/reference/dockerfile/)
- [Build cache — Docker Docs](https://docs.docker.com/build/cache/)
- [Best practices for Dockerfiles — Docker Docs](https://docs.docker.com/build/building/best-practices/)
