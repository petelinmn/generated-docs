---
title: "Контейнеры и Docker: базовая теория"
lang: ru
track: kubernetes
kind: module
doc: basics
slug: 01-containers
part: 1
tags: [container, docker, image, dockerfile, registry, layers, volume]
versions: "Docker Engine 29.6.1 (BuildKit), Go 1.24 для примеров"
status: draft
updated: 2026-12-16
---

# Контейнеры и Docker: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/examples/) · [6. Тесты](code/tests/)

**Пререквизиты:** [трек Linux](../../../linux/overview.ru.md) (процессы, файловая система) · **Время:** ~2 ч

**Практикум:** все команды по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md). Здесь команды только упоминаются.

Все команды выполнены на Docker Engine 29.6.1. Команды `docker` в Windows запускают в WSL2 или в PowerShell с Docker Desktop.

## Зачем это нужно

Приложение зависит от рантайма, библиотек и настроек окружения. «У меня работает» часто значит «у меня стоит другая версия». Контейнер упаковывает приложение вместе с его файловой системой, так что оно запускается одинаково на ноутбуке, в CI и на сервере. В отличие от виртуальной машины, контейнер не несёт собственного ядра: это процесс хоста, которому ядро показывает отдельную файловую систему, сеть и список процессов. Поэтому он стартует за доли секунды и весит мегабайты.

## Образ и контейнер

- **Образ (image)** — неизменяемый шаблон: файлы приложения плюс метаданные (команда запуска, переменные окружения, порты).
- **Контейнер (container)** — запущенный экземпляр образа. Из одного образа можно запустить много контейнеров.

Аналогия из программирования: образ — класс, контейнер — объект.

## Как запускать примеры

Весь код модуля лежит в папке `code/`. Под каждой ссылкой на код есть блок **«Запуск»**: из какой папки, какие команды и что должно получиться. Подготовка делается один раз на каждый новый терминал.

| Что нужно | Как проверить | Зачем |
|---|---|---|
| Docker Desktop (запущен) | `docker version` — есть раздел `Server` | все примеры модуля |
| Git Bash или Ubuntu в WSL | `bash --version` | команды записаны для bash |
| kind и kubectl | `kind version`, `kubectl version --client` | только примеры с подами (06, 07) |
| Go | `go version` | не обязателен: программа собирается внутри Docker |

Откройте терминал в корне репозитория и выполните:

```bash
cd tracks/kubernetes/modules/01-containers/code/examples
# Git Bash on Windows only: keeps paths like /data from turning into C:/Program Files/Git/data
export MSYS_NO_PATHCONV=1
```

**Если вы в PowerShell.** Команды `docker`, `kubectl` и `kind` работают так же. Отличаются только вспомогательные:

| В bash | В PowerShell |
|---|---|
| `curl -s localhost:18080` | `curl.exe -s localhost:18080` |
| `time docker stop h1` | `Measure-Command { docker stop h1 }` |
| `... \| grep abc` | `... \| Select-String abc` |
| `export MSYS_NO_PATHCONV=1` | не нужно |

| Пример | Что показывает | Где разобран |
|---|---|---|
| `01-hello` | сборка, запуск, размер образа | здесь и в [продвинутой теории](advanced.ru.md#multi-stage-сборка) |
| `02-non-root` | пользователь процесса | [продвинутая](advanced.ru.md#не-запускать-от-root) |
| `03-entrypoint-cmd` | `ENTRYPOINT` и `CMD` | [продвинутая](advanced.ru.md#entrypoint-и-cmd) |
| `04-pid1` | остановка и `SIGTERM` | [продвинутая](advanced.ru.md#pid-1-и-sigterm) |
| `05-arg-vs-env` | `ARG`, `ENV` и утечка секрета | [экспертная](expert.ru.md#подвох-arg-виден-в-истории-образа) |
| `06-healthcheck-ignored` | `HEALTHCHECK` в Kubernetes | [экспертная](expert.ru.md#подвох-healthcheck-в-kubernetes-не-работает) |
| `07-latest-in-kubernetes` | тег `latest` | [экспертная](expert.ru.md#подвох-latest-в-kubernetes) |

Все проверки модуля сразу запускаются из папки `code/` командой `bats tests` (нужен [bats](https://bats-core.readthedocs.io/); тесты, для которых нет Docker или кластера, пропускаются).

## Тестовое приложение

**Код:** [`examples/01-hello/main.go`](code/examples/01-hello/main.go)

**Запуск** (из `code/examples/`):

```bash
docker build -t hello:multi 01-hello
docker run --rm -p 18080:8080 hello:multi      # the terminal is busy with the server
# in a second terminal:
curl -s localhost:18080                         # Hello from <container id>
```

Остановить сервер — `Ctrl+C`; флаг `--rm` удалит контейнер сам. Без Docker, только с Go: `cd 01-hello && go run .`, адрес `localhost:8080`, вместо идентификатора контейнера в ответе будет имя компьютера.

Для всех примеров модуля берём крошечный HTTP-сервер на Go. Язык не важен: нужен единственный исполняемый файл.

```go
package main

import (
	"fmt"
	"net/http"
	"os"
)

func main() {
	greeting := os.Getenv("GREETING")
	if greeting == "" {
		greeting = "Hello"
	}
	http.HandleFunc("/", func(w http.ResponseWriter, r *http.Request) {
		host, _ := os.Hostname()
		fmt.Fprintf(w, "%s from %s\n", greeting, host)
	})
	fmt.Println("listening on :8080")
	http.ListenAndServe(":8080", nil)
}
```

Сервер читает приветствие из переменной окружения `GREETING` и отвечает именем хоста. В контейнере имя хоста — идентификатор контейнера, по нему удобно видеть, какой экземпляр ответил. В папке рядом лежит `go.mod` с содержимым `module hello` и `go 1.24`.

## Dockerfile

**Код:** [`examples/01-hello/Dockerfile.single`](code/examples/01-hello/Dockerfile.single)

**Запуск** (из `code/examples/`):

```bash
docker build -t hello:single -f 01-hello/Dockerfile.single 01-hello
docker images hello:single                      # about 516MB
```

Последний аргумент `01-hello` — контекст сборки: папка, файлы из которой доступны инструкции `COPY`. Флаг `-f` указывает Dockerfile отдельно от контекста.

Dockerfile — текстовый рецепт сборки образа. Простейший вариант:

```dockerfile
FROM golang:1.24-alpine
WORKDIR /src
COPY . .
RUN go build -o /hello .
EXPOSE 8080
CMD ["/hello"]
```

| Инструкция | Что делает |
|---|---|
| `FROM` | базовый образ, с которого начинается сборка |
| `WORKDIR` | рабочая папка для следующих инструкций |
| `COPY` | копирует файлы из контекста сборки в образ |
| `RUN` | выполняет команду при сборке; результат становится слоем |
| `EXPOSE` | документирует порт; порт сам по себе не публикуется |
| `CMD` | команда по умолчанию при запуске контейнера |

## Сборка и запуск

```bash
docker build -t hello:single -f 01-hello/Dockerfile.single 01-hello
docker build -t hello:multi 01-hello
docker run -d --name h1 -p 18080:8080 hello:multi
docker run -d --name h2 -p 18081:8080 -e GREETING=Privet hello:multi
```

`-t` задаёт имя и тег, `-f` — файл Dockerfile (по умолчанию `Dockerfile`), `-d` запускает в фоне, `--name` даёт контейнеру имя, `-p хост:контейнер` публикует порт. Основные команды управления:

| Команда | Что делает |
|---|---|
| `docker ps` | запущенные контейнеры; `-a` — вместе с остановленными |
| `docker logs h1` | stdout и stderr контейнера; `-f` — следить за выводом |
| `docker exec -it <имя> sh` | оболочка внутри запущенного контейнера (нужен `sh` в образе) |
| `docker stop h1` | остановить: `SIGTERM`, затем `SIGKILL` |
| `docker rm h1` | удалить остановленный контейнер |

Не удаляйте пока `h1` и `h2`: они нужны в примерах ниже, команды уборки идут в конце раздела.

Образ `hello:multi` собран на `scratch`: в нём нет даже `sh`, и `docker exec h1 sh` завершится ошибкой (см. [подвохи](expert.ru.md#подвох-в-образе-на-scratch-нет-shell)). В `hello:single` оболочка есть.

`docker ps` показывает оба контейнера и опубликованные порты (вывод сокращён до нужных колонок):

```bash
docker ps --format 'table {{.Names}}\t{{.Image}}\t{{.Status}}\t{{.Ports}}'
```

```text
NAMES     IMAGE         STATUS         PORTS
h2        hello:multi   Up 2 seconds   0.0.0.0:18081->8080/tcp, [::]:18081->8080/tcp
h1        hello:multi   Up 2 seconds   0.0.0.0:18080->8080/tcp, [::]:18080->8080/tcp
```

Контейнер стоит почти ничего: это один процесс, а не отдельная операционная система.

```bash
docker stats --no-stream --format "table {{.Name}}\t{{.MemUsage}}\t{{.PIDs}}" h1 h2
docker top h1          # the process as the Docker host sees it
```

```text
NAME      MEM USAGE / LIMIT     PIDS
h1        1.289MiB / 31.22GiB   5
h2        1.43MiB / 31.22GiB    5

UID    PID      PPID     C    STIME    TTY    TIME        CMD
root   145756   145733   0    17:48    ?      00:00:00    /hello
```

Около мегабайта памяти на экземпляр. `PIDS` — число потоков рантайма Go. `docker top` показывает, что `/hello` — обычный процесс Linux со своим PID на хосте (на Windows хост — это виртуальная машина Docker Desktop). Внутри контейнера тот же процесс имеет PID 1.

Результат запроса к двум контейнерам из одного образа:

```text
$ curl -s localhost:18080
Hello from 74d74856967e
$ curl -s localhost:18081
Privet from 53b97f96b876
```

Второй контейнер запущен с `-e GREETING=Privet`: переменная окружения меняет поведение без пересборки образа. Хосты разные: это два разных контейнера.

Логи читаются из stdout:

```text
$ docker logs h1
listening on :8080
```

Контейнер — это процесс, пока он жив, контейнер «запущен». Когда главный процесс завершился, контейнер остановился.

**Уборка** после раздела (пока контейнеры есть, имена `h1` и `h2` заняты):

```bash
docker stop h1 h2
docker ps -a --format "table {{.Names}}\t{{.Status}}"    # Exited (2): stopped, but not removed
docker rm h1 h2
```

## Слои и кэш

Каждая инструкция `RUN`, `COPY` или `ADD` создаёт слой — набор изменений файловой системы. Образ — стопка слоёв. Docker (BuildKit) запоминает результат каждого шага и при повторной сборке пропускает неизменившиеся. Как только шаг изменился, все следующие выполняются заново.

Многостадийный Dockerfile из примера (`FROM … AS build`, затем `FROM scratch`) собирается так. Повторная сборка без изменений:

```text
#9 [build 4/5] COPY *.go ./
#9 CACHED
#8 [build 5/5] RUN CGO_ENABLED=0 go build -o /hello .
#8 CACHED
```

После правки `main.go`:

```text
#8 [build 2/5] WORKDIR /src
#8 CACHED
#9 [build 3/5] COPY go.mod ./
#9 CACHED
#10 [build 4/5] COPY *.go ./
#11 [build 5/5] RUN CGO_ENABLED=0 go build -o /hello .
#12 [stage-1 1/1] COPY --from=build /hello /hello
```

Шаги до `COPY *.go` взяты из кэша, начиная с изменённого файла всё выполнено заново. Поэтому редко меняющееся (зависимости) копируют раньше часто меняющегося (исходники). Подробнее — в [продвинутой теории](advanced.ru.md#кэш-слоёв-и-dockerignore).

**Запуск** (из `code/examples/`): повторите опыт на копии, чтобы не менять исходники.

```bash
mkdir -p ../tmp-run && cp -r 01-hello/. ../tmp-run/
docker build -t hello:cache ../tmp-run
echo "// cache test" >> ../tmp-run/main.go
docker build --progress=plain -t hello:cache ../tmp-run   # look for CACHED and DONE
rm -rf ../tmp-run
```

Во второй сборке пересобираются только копирование исходников и всё, что после него:

```text
#8 [build 2/5] WORKDIR /src
#8 CACHED
#9 [build 3/5] COPY go.mod ./
#9 CACHED
#10 [build 4/5] COPY *.go ./
#10 DONE 0.0s
#11 [build 5/5] RUN CGO_ENABLED=0 go build -o /hello .
#11 DONE 5.7s
#12 [stage-1 1/1] COPY --from=build /hello /hello
#12 DONE 0.0s
```

Компиляция занимает почти всё время (5,7 с), остальные шаги — доли секунды.

## Данные: слой для записи и volume

Контейнер пишет в тонкий слой поверх образа. Он удаляется вместе с контейнером:

```text
$ docker exec h3 sh -c 'echo hi > /tmp/x'
$ docker diff h3
C /tmp
A /tmp/x
```

`A` — файл добавлен, `C` — папка изменена. Чтобы данные пережили контейнер, используют **volume** — папку, которой управляет Docker вне слоя контейнера:

```text
$ docker volume create v1
$ docker run --rm -v v1:/data alpine:3.22 sh -c 'echo persisted > /data/f'
$ docker run --rm -v v1:/data alpine:3.22 cat /data/f
persisted
```

Первый контейнер удалён, данные прочитал уже второй. В Kubernetes ту же роль играют тома и PersistentVolume.

**Запуск** (из любой папки; в Git Bash нужен `export MSYS_NO_PATHCONV=1`):

```bash
docker run -d --name h3 hello:single
docker exec h3 sh -c 'echo hi > /tmp/x'
docker diff h3
docker rm -f h3

docker volume create learn-v1
docker run --rm -v learn-v1:/data alpine:3.22 sh -c 'echo persisted > /data/f'
docker run --rm -v learn-v1:/data alpine:3.22 cat /data/f     # persisted
docker volume rm learn-v1
```

Удаляйте тома по имени: `docker volume prune` и `docker system prune --volumes` могут забрать и данные других ваших проектов.

## Реестр и имя образа

Реестр (registry) — сервис хранения образов: Docker Hub, GitHub Container Registry, облачные реестры. Полное имя образа:

```text
localhost:15000 / team/hello : 1.0
 реестр          репозиторий   тег
```

Если реестр не указан, подразумевается Docker Hub, если тег не указан — `latest`. Локальный реестр для опытов запускается одной командой (`docker run -d -p 15000:5000 registry:2`):

```text
$ docker tag hello:multi localhost:15000/team/hello:1.0
$ docker push localhost:15000/team/hello:1.0
1.0: digest: sha256:f3b18a09f5f30b7befd534594e3dc3e6a27b215e42c262233e7c9b115273a60e size: 855
$ curl -s localhost:15000/v2/_catalog
{"repositories":["team/hello"]}
$ curl -s localhost:15000/v2/team/hello/tags/list
{"name":"team/hello","tags":["1.0"]}
```

`docker pull` скачивает образ из реестра. Kubernetes делает то же на каждой ноде, когда запускает под.

**Запуск** (из `code/examples/`, образ `hello:multi` уже собран):

```bash
docker run -d --name learn-registry -p 15000:5000 registry:2
docker tag hello:multi localhost:15000/team/hello:1.0
docker push localhost:15000/team/hello:1.0
curl -s localhost:15000/v2/_catalog
curl -s localhost:15000/v2/team/hello/tags/list
docker rm -f learn-registry                  # the pushed images are gone with it
docker rmi localhost:15000/team/hello:1.0
```

Digest в выводе `docker push` у вас будет другим: он зависит от содержимого и метаданных вашей сборки.

## Ошибки новичка

- ❌ Писать данные внутрь контейнера → ✅ выносить их в volume (в Kubernetes — в PersistentVolume): слой для записи пропадает вместе с контейнером.
- ❌ Запускать два процесса в одном контейнере «как в виртуалке» → ✅ один контейнер — один основной процесс, остальные в других контейнерах.
- ❌ Ждать, что `EXPOSE 8080` откроет порт → ✅ порт публикуется только флагом `-p` (в Kubernetes — через Service).
- ❌ Использовать тег `latest` → ✅ фиксировать версию: `latest` не говорит, какая версия внутри, и в Kubernetes меняет политику загрузки (см. [подвохи](expert.ru.md#подвох-latest-в-kubernetes)).
- ❌ Копировать в образ всё подряд, включая `.env` и `node_modules` → ✅ добавить `.dockerignore` ([продвинутая теория](advanced.ru.md#кэш-слоёв-и-dockerignore)).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — multi-stage, не-root, `PID 1`
- Следующий модуль: [02 · Архитектура Kubernetes](../02-architecture/overview.ru.md)
- Фундамент: [трек Linux](../../../linux/overview.ru.md) — процессы, namespaces и cgroups
- Из тестов на C#: [Testcontainers](../../../csharp/libraries/testcontainers/overview.ru.md)

## Источники

- [Dockerfile reference](https://docs.docker.com/reference/dockerfile/)
- [Docker build: кэш](https://docs.docker.com/build/cache/)
- [docker run](https://docs.docker.com/reference/cli/docker/container/run/)
- [Volumes](https://docs.docker.com/engine/storage/volumes/)
- [Registry: деплой](https://distribution.github.io/distribution/about/deploying/)
