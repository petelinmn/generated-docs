---
title: "Реестры и CI: основы"
lang: ru
track: docker
kind: module
doc: basics
slug: 11-registries-and-ci
part: 2
tags: [docker,registry,image-tags,semver,build-cache,ci,github-actions,ghcr]
versions: "Docker Engine 29.6, Buildx, Distribution registry 2"
status: draft
updated: 2026-12-28
---

# Реестры и CI: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [модуль 02](../02-images-and-registries/basics.ru.md). Вывод — из реальных запусков с локальным реестром `registry:2` на порту 15000.

## О чём этот модуль

В [модуле 02](../02-images-and-registries/basics.ru.md) образ был опубликован в локальный реестр вручную. Магазин выпускает версии регулярно, и публикацию выполняет конвейер непрерывной интеграции ([CI/CD](../../../cicd/overview.ru.md)): каждая версия должна получить предсказуемые теги, а выпущенную версию нельзя подменить. К концу модуля читатель умеет:

- присвоить образу несколько тегов за одну сборку и опубликовать их все;
- применять схему тегов «версия, минор, мажор, коммит, latest»;
- проверить через HTTP-API реестра, какие теги есть;
- запретить перезапись выпущенного тега.

## Модель: теги — указатели на один образ

Реестр хранит образ как **манифест** — описание слоёв — и тег как указатель на манифест. У одного образа может быть много тегов, а перенести тег на другой манифест можно в любой момент. Схема тегов отвечает на вопросы «какая именно сборка» (тег коммита и полная версия) и «какая последняя в линии» (плавающие `1`, `1.0`, `latest`). Конвейер вычисляет теги из номера версии и хэша коммита, собирает образ один раз и публикует все теги.

Аналогия: образ — товар на складе, теги — бирки на нём. Бирка «1.0.0» — серийный номер партии, который не меняют; бирка «latest» — «новинка», её переносят на каждую новую партию.

```mermaid
flowchart LR
  G[git tag 1.0.1 + commit e4f5a6b] --> CI[CI: build once]
  CI --> T1[1.0.1]
  CI --> T2[1.0 and 1: floating]
  CI --> T3[sha-e4f5a6b]
  CI --> T4[latest: floating]
  T1 --> M[(one manifest, one digest)]
  T2 --> M
  T3 --> M
  T4 --> M
  M --> R[(registry)]
```

## Несколько тегов у одного образа

```console
$ docker build -t localhost:15000/learn/app:1.0.0 -t localhost:15000/learn/app:1 -t localhost:15000/learn/app:latest .
$ docker push --all-tags localhost:15000/learn/app
$ curl -s http://localhost:15000/v2/learn/app/tags/list
{"name":"learn/app","tags":["latest","1.0.0","1"]}
$ curl -sI -H "Accept: application/vnd.oci.image.index.v1+json, …" http://localhost:15000/v2/learn/app/manifests/1.0.0   # Docker-Content-Digest
sha256:50b37e2178bb...
1.0.0 and latest: same digest
```

- Один `docker build` может присвоить образу несколько тегов (`-t` несколько раз), а `docker push --all-tags` отправляет все.
- Типичная схема: полная версия (`1.0.0`), мажорная (`1`) и плавающий `latest`; в CI дополнительно — хеш коммита для точной трассировки.
- Реестр хранит теги как указатели на манифест: у `1.0.0` и `latest` совпал дайджест (`Docker-Content-Digest`), потому что это один образ.
- Каталог тегов доступен через HTTP API реестра: `GET /v2/<имя>/tags/list`.

## Правила тегирования

| Тег | Смысл | Изменяемость |
|---|---|---|
| `1.0.0` | точный релиз | не перезаписывать |
| `1`, `1.0` | плавающая мажорная/минорная | обновляется с релизами |
| `latest` | последний релиз по соглашению | плавающий |
| `<sha>` | коммит | неизменяемый |

## Сценарий: шаг выпуска версии

`Dockerfile` записывает номер версии в файл образа (`ARG VERSION`). Скрипт `release.sh` выполняет то, что делал бы конвейер: функция `tags_for` вычисляет теги из версии и хэша коммита, функция `release` отказывается перезаписывать существующий выпуск, иначе собирает образ и публикует все теги в локальный реестр. Команды `curl` обращаются к HTTP-API реестра:

```dockerfile
FROM alpine:3.20
ARG VERSION=dev
RUN echo "$VERSION" > /version
CMD ["cat", "/version"]
```

`release.sh`:

```bash
#!/usr/bin/env bash
# A release step as CI would run it: compute tags, refuse to overwrite an exact release, push.
set -u
export MSYS_NO_PATHCONV=1
REG=localhost:15000
IMG=$REG/learn/shop
docker rm -f learn-reg >/dev/null 2>&1
docker run -d --name learn-reg -p 15000:5000 registry:2 >/dev/null
sleep 2

tags_for() {  # version sha -> full, minor, major, sha, latest
  local v=$1 sha=$2
  echo "$v ${v%.*} ${v%%.*} sha-$sha latest"
}
exists() { curl -s -o /dev/null -w '%{http_code}' -I -H 'Accept: application/vnd.oci.image.index.v1+json, application/vnd.docker.distribution.manifest.v2+json, application/vnd.oci.image.manifest.v1+json' "http://localhost:15000/v2/learn/shop/manifests/$1"; }
release() {
  local v=$1 sha=$2
  if [ "$(exists "$v")" = 200 ]; then echo "release $v: REFUSED, tag $v already exists"; return; fi
  local args=() t
  for t in $(tags_for "$v" "$sha"); do args+=(-t "$IMG:$t"); done
  docker build -q --build-arg VERSION="$v" "${args[@]}" ctx >/dev/null
  docker push -q --all-tags "$IMG" >/dev/null
  echo "release $v: pushed $(tags_for "$v" "$sha")"
}
release 1.0.0 a1b2c3d
release 1.0.1 e4f5a6b
release 1.0.0 deadbee
echo "tags in registry: $(curl -s http://localhost:15000/v2/learn/shop/tags/list | sed 's/.*\[//; s/\].*//; s/"//g' | tr ',' '\n' | sort | tr '\n' ' ')"
echo "latest runs:      $(docker run --rm $IMG:latest)"
echo "major 1 runs:     $(docker run --rm $IMG:1)"
echo "1.0.0 runs:       $(docker run --rm $IMG:1.0.0)"
docker rm -f learn-reg >/dev/null
docker images "$IMG" -q | sort -u | xargs -r docker rmi -f >/dev/null 2>&1
```

```text
release 1.0.0: pushed 1.0.0 1.0 1 sha-a1b2c3d latest
release 1.0.1: pushed 1.0.1 1.0 1 sha-e4f5a6b latest
release 1.0.0: REFUSED, tag 1.0.0 already exists
tags in registry: 1 1.0 1.0.0 1.0.1 latest sha-a1b2c3d sha-e4f5a6b 
latest runs:      1.0.1
major 1 runs:     1.0.1
1.0.0 runs:       1.0.0
```

### Разбор

- Первый выпуск `1.0.0` получил пять тегов: `1.0.0`, `1.0`, `1`, `sha-a1b2c3d`, `latest`; выпуск `1.0.1` перенёс `1.0`, `1` и `latest` на новую сборку и добавил свои `1.0.1` и `sha-e4f5a6b`.
- Повторный выпуск `1.0.0` отклонён проверкой: HEAD-запрос к манифесту вернул 200, тег уже существует. Так выпущенные версии остаются неизменными.
- Список тегов реестра содержит семь имён, `1.0.0` и `1.0.1` остались раздельными.
- `latest` и `1` запускают версию `1.0.1`, а `1.0.0` по-прежнему даёт `1.0.0`: плавающие теги перенесены, точный тег нет. Откат — это развёртывание `1.0.0` или его дайджеста.

## Когда что использовать

| Среда | Тег для развёртывания | Почему |
|---|---|---|
| продакшен | точная версия или дайджест | воспроизводимость, откат |
| тестовая среда | `sha-<коммит>` | видно, какой коммит проверяется |
| разработка | `latest` или мажорный тег | быстрые обновления |
| отладка инцидента | тег коммита | точная трассировка сборки |

| Подход | Подходит | Не подходит, лучше |
|---|---|---|
| один образ — много тегов | сборка один раз, продвижение между средами | пересборка для каждой среды: образы будут разными |
| перезапись `latest` | для разработки | продакшен |
| облачный реестр (Docker Hub, GHCR) | общий доступ, права, сканирование | локальный реестр без TLS — только для опытов |

Сравнение с аналогами: схема совпадает с семантическим версионированием пакетов (npm, NuGet), но у образа тег можно переписать, поэтому запрет перезаписи — договорённость конвейера или настройка реестра. Сборку и публикацию в GitHub Actions разбирает [трек CI/CD](../../../cicd/overview.ru.md).

## Попробуйте сами

1. Выпустите `2.0.0`. Какие теги переедут, а какие останутся прежними?
2. Что произойдёт, если выпустить `1.1.0`: куда укажет тег `1`?
3. Зачем нужен тег `sha-<коммит>`, если есть полная версия?

<details>
<summary>Ответы</summary>

1. По функции `tags_for` получатся `2.0.0`, `2.0`, `2`, `sha-…` и `latest`: переедет только `latest`, а `1` и `1.0` остаются на `1.0.1`.
2. На `1.1.0`: мажорный тег плавающий и указывает на последний выпуск линии 1, а `1.0` остаётся на `1.0.1`.
3. Версию могут выпустить с разных коммитов (например, пересобрав после правки), а хэш коммита однозначно связывает образ с исходным кодом.

</details>

## Типичные ошибки новичков

- ❌ Развёртывать по `latest` → ✅ точный тег или дайджест.
- ❌ Перезаписывать `1.0.0` другим содержимым → ✅ новый тег на каждый релиз.
- ❌ Забыть отправить все теги → ✅ `--all-tags` или явный `push` каждого.

## Итоги

- Один образ получает несколько тегов за одну сборку; `docker push --all-tags` публикует их все.
- Схема: полная версия, минор, мажор, тег коммита и `latest`; плавающие теги переносятся с выпусками.
- Теги выпусков не перезаписывают: конвейер проверяет, что тега ещё нет.
- Развёртывание в продакшене идёт по точной версии или дайджесту.
- Список тегов виден через HTTP-API реестра: `/v2/<имя>/tags/list`.

**Дальше:** как устроен Docker внутри — клиент, демон, containerd и runc — в [модуле 12](../12-internals/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [02 · Образы и реестры](../02-images-and-registries/basics.ru.md)

## Источники

- [docker image push — Docker Docs](https://docs.docker.com/reference/cli/docker/image/push/)
- [Distribution registry — Docker Docs](https://docs.docker.com/registry/)
- [OCI Distribution Specification](https://github.com/opencontainers/distribution-spec/blob/main/spec.md)
