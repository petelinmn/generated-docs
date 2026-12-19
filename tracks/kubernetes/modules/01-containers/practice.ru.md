---
title: "Практикум: контейнеры и Docker"
lang: ru
track: kubernetes
kind: module
doc: practice
slug: 01-containers
part: 1
tags: [container, docker, image, dockerfile, multi-stage-build, registry, layers, practice]
versions: "Docker Engine 29.1.2 (BuildKit), kind v0.30, Kubernetes 1.34.0, kubectl 1.34.1"
status: draft
updated: 2026-12-19
---

# Практикум: контейнеры и Docker

🌐 **Русский** · [English](practice.en.md)

Здесь все команды модуля идут подряд: от пустого терминала до очистки. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, упражнения — в [упражнениях](exercises.ru.md).

> Как читать: выполняйте блоки сверху вниз в одном терминале. Строки после `#` — комментарии, их набирать не нужно. Вывод сокращён; идентификаторы контейнеров, digest и время у вас будут другими.

## Часть 0. Подготовка

**Терминал.** Ubuntu в WSL или Git Bash, запущенный Docker Desktop. Для последней части нужны `kind` и кластер `learn` (создаётся в [практикуме модуля 03](../03-local-cluster-and-kubectl/practice.ru.md); без него часть 8 можно пропустить). Все файлы создаются в рабочей папке командами ниже.

```bash
docker version --format 'client {{.Client.Version}} server {{.Server.Version}}'   # the server part must be there
mkdir -p /tmp/k8s01 && cd /tmp/k8s01     # all files below go here
```

```text
client 29.1.2 server 29.1.2
```

**Проверка:** в выводе есть версия сервера. Если вместо неё ошибка `failed to connect to the docker API` — Docker Desktop не запущен.

## Часть 1. Приложение и два Dockerfile

Крошечный HTTP-сервер на Go: отвечает приветствием из переменной `GREETING` и именем хоста. Go на компьютере не нужен: программа собирается внутри Docker.

```bash
cat > main.go <<'EOF'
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
EOF
printf 'module hello\n\ngo 1.24\n' > go.mod
```

Два способа собрать один и тот же бинарник: в одну стадию (компилятор остаётся в образе) и в две (в образ попадает только бинарник).

```bash
cat > Dockerfile.single <<'EOF'
FROM golang:1.24-alpine
WORKDIR /src
COPY . .
RUN go build -o /hello .
EXPOSE 8080
CMD ["/hello"]
EOF
cat > Dockerfile <<'EOF'
FROM golang:1.24-alpine AS build
WORKDIR /src
COPY go.mod ./
COPY *.go ./
RUN CGO_ENABLED=0 go build -o /hello .

FROM scratch
COPY --from=build /hello /hello
EXPOSE 8080
ENTRYPOINT ["/hello"]
EOF
docker build -t hello:single -f Dockerfile.single .   # -f: the Dockerfile, the dot: build context
docker build -t hello:multi .                         # Dockerfile is the default name
docker images hello --format 'table {{.Repository}}:{{.Tag}}\t{{.Size}}'
```

```text
REPOSITORY:TAG   SIZE
hello:multi      12.8MB
hello:single     516MB
```

**Проверка:** многостадийный образ в 40 раз меньше. Первая сборка скачивает `golang:1.24-alpine` и идёт около минуты.

## Часть 2. Запуск, порты, переменные, логи

```bash
docker run -d --name h1 -p 18080:8080 hello:multi                  # -d: background, -p host:container
docker run -d --name h2 -p 18081:8080 -e GREETING=Privet hello:multi
docker ps --filter name='^h[12]$' --format 'table {{.Names}}\t{{.Image}}\t{{.Status}}\t{{.Ports}}'
curl -s localhost:18080
curl -s localhost:18081
docker logs h1                                                     # the container's stdout
```

```text
NAMES     IMAGE         STATUS         PORTS
h2        hello:multi   Up 1 second    0.0.0.0:18081->8080/tcp, [::]:18081->8080/tcp
h1        hello:multi   Up 2 seconds   0.0.0.0:18080->8080/tcp, [::]:18080->8080/tcp
Hello from 1c66da3dd993
Privet from db0346deaadb
listening on :8080
```

Один образ, два контейнера: разные имена хостов (идентификаторы контейнеров), а переменная окружения поменяла поведение без пересборки.

Контейнер — обычный процесс, а не отдельная ОС:

```bash
docker top h1                                                                    # the process as the host sees it
docker stats --no-stream --format "table {{.Name}}\t{{.MemUsage}}\t{{.PIDs}}" h1 h2
docker exec h1 sh                                                                # fails: scratch has no shell
```

```text
UID                 PID                 PPID                C                   STIME               TTY                 TIME                CMD
root                9151                9127                0                   16:41               ?                   00:00:00            /hello
NAME      MEM USAGE / LIMIT     PIDS
h1        1.469MiB / 31.18GiB   5
h2        1.531MiB / 31.18GiB   5
OCI runtime exec failed: exec failed: unable to start container process: exec: "sh": executable file not found in $PATH
```

Остановка и удаление:

```bash
docker stop h1 h2                                                       # SIGTERM; Go exits on its own
docker ps -a --filter name='^h[12]$' --format "table {{.Names}}\t{{.Status}}"
docker rm h1 h2
```

```text
NAMES     STATUS
h2        Exited (2) Less than a second ago
h1        Exited (2) Less than a second ago
```

**Проверка:** `Exited` — контейнер остановлен, но существует до `docker rm`; пока он есть, имя `h1` занято.

## Часть 3. Слои и кэш

Повторная сборка без изменений берёт всё из кэша. Фильтр `grep` оставляет шаги Dockerfile и строку после каждого из них:

```bash
docker build --progress=plain -t hello:multi . 2>&1 | grep -E -A1 --no-group-separator '^#[0-9]+ \[(build [2-5]|stage)'
```

```text
#6 [build 2/5] WORKDIR /src
#6 CACHED
#7 [build 3/5] COPY go.mod ./
#7 CACHED
#8 [build 4/5] COPY *.go ./
#8 CACHED
#9 [build 5/5] RUN CGO_ENABLED=0 go build -o /hello .
#9 CACHED
#10 [stage-1 1/1] COPY --from=build /hello /hello
#10 CACHED
```

Поменяйте исходник: шаги до `COPY *.go` останутся в кэше, всё после него выполнится заново.

```bash
echo "// cache test" >> main.go
docker build --progress=plain -t hello:multi . 2>&1 | grep -E -A1 --no-group-separator '^#[0-9]+ \[(build [2-5]|stage)'
docker history hello:multi --format 'table {{.CreatedBy}}\t{{.Size}}'   # layers of the final image
```

```text
#6 [build 2/5] WORKDIR /src
#6 CACHED
#7 [build 3/5] COPY go.mod ./
#7 CACHED
#8 [build 4/5] COPY *.go ./
#8 DONE 0.1s
#9 [build 5/5] RUN CGO_ENABLED=0 go build -o /hello .
#9 DONE 9.0s
#10 [stage-1 1/1] COPY --from=build /hello /hello
#10 DONE 0.1s
CREATED BY                      SIZE
ENTRYPOINT ["/hello"]           0B
EXPOSE [8080/tcp]               0B
COPY /hello /hello # buildkit   8.16MB
```

**Проверка:** компиляция пересобралась, `go.mod` — нет. В финальном образе один слой с файлами: всё из стадии `build` в него не попало.

`.dockerignore` убирает файлы из контекста сборки. Опыт в отдельной папке:

```bash
mkdir -p ctx && cd ctx
echo a > a.txt && echo SECRET=1 > .env && mkdir -p node_modules && head -c 5000000 /dev/urandom > node_modules/big
printf 'FROM alpine:3.22\nCOPY . /ctx\nRUN ls -A /ctx\n' > Dockerfile
docker build --no-cache --progress=plain -t t:ctx . 2>&1 | grep -E '^#[0-9]+ [0-9.]+ '   # the ls output
printf '.env\nnode_modules\n' > .dockerignore
docker build --no-cache --progress=plain -t t:ctx . 2>&1 | grep -E '^#[0-9]+ [0-9.]+ '
cd ..
```

```text
#7 0.353 .env
#7 0.353 Dockerfile
#7 0.353 a.txt
#7 0.353 node_modules
#7 0.352 .dockerignore
#7 0.352 Dockerfile
#7 0.352 a.txt
```

**Проверка:** с `.dockerignore` в образ не попали `.env` и `node_modules`. Контекст, который клиент отправляет сборщику, уменьшился с 5 МБ до сотни байт: это видно в строке `transferring context` полного вывода.

## Часть 4. Слой для записи и volume

```bash
docker run -d --name h3 hello:single
MSYS_NO_PATHCONV=1 docker exec h3 sh -c 'echo hi > /tmp/x'    # hello:single has a shell
docker diff h3                                                # A: added, C: changed
docker rm -f h3                                               # the write layer is gone with it
```

```text
C /tmp
A /tmp/x
```

Volume живёт отдельно от контейнера:

```bash
docker volume create learn-v1
MSYS_NO_PATHCONV=1 docker run --rm -v learn-v1:/data alpine:3.22 sh -c 'echo persisted > /data/f'
MSYS_NO_PATHCONV=1 docker run --rm -v learn-v1:/data alpine:3.22 cat /data/f    # another container
docker volume rm learn-v1
```

```text
learn-v1
persisted
learn-v1
```

**Проверка:** первый контейнер удалён (`--rm`), а второй прочитал его файл. Удаляйте тома по имени: `docker volume prune` может забрать данные других проектов.

## Часть 5. USER, ENTRYPOINT и CMD

```bash
mkdir -p user cmd
printf 'FROM alpine:3.22\nRUN adduser -D app\nUSER app\nCMD ["id"]\n' > user/Dockerfile
docker build -q -t t:user user
docker run --rm t:user              # an unprivileged user
docker run --rm alpine:3.22 id      # the same base without USER: root
```

```text
uid=1000(app) gid=1000(app) groups=1000(app)
uid=0(root) gid=0(root) groups=0(root),0(root),1(bin),2(daemon),3(sys),4(adm),6(disk),10(wheel),11(floppy),20(dialout),26(tape),27(video)
```

`ENTRYPOINT` — программа, `CMD` — её аргументы по умолчанию:

```bash
printf 'FROM alpine:3.22\nENTRYPOINT ["echo", "entry"]\nCMD ["default-arg"]\n' > cmd/Dockerfile
docker build -q -t t:cmd cmd
docker run --rm t:cmd                              # ENTRYPOINT + CMD
docker run --rm t:cmd custom-arg                   # arguments replace CMD
docker run --rm --entrypoint echo t:cmd replaced   # --entrypoint replaces ENTRYPOINT, CMD is dropped
docker image inspect t:cmd --format 'entrypoint={{json .Config.Entrypoint}} cmd={{json .Config.Cmd}}'
```

```text
entry default-arg
entry custom-arg
replaced
entrypoint=["echo","entry"] cmd=["default-arg"]
```

В Kubernetes `command` заменяет `ENTRYPOINT`, а `args` — `CMD`.

## Часть 6. PID 1 и SIGTERM

`sleep` не ставит обработчик `SIGTERM`, а ядро не применяет к PID 1 действие по умолчанию: сигнал игнорируется. Флаг `-t 10` задаёт ожидание до `SIGKILL` явно (10 секунд — значение по умолчанию Docker; в Docker Desktop оно может быть изменено настройками).

```bash
mkdir -p pid1
printf 'FROM alpine:3.22\nCMD ["sleep", "300"]\n' > pid1/Dockerfile.exec
printf 'FROM alpine:3.22\nCMD sleep 300; echo done\n' > pid1/Dockerfile.shell2
docker build -q -t t:exec -f pid1/Dockerfile.exec pid1
docker run -d --name ps2 t:exec
docker exec ps2 ps -o pid,args          # sleep is PID 1
time docker stop -t 10 ps2              # waits the full 10 s, then SIGKILL
```

```text
PID   COMMAND
    1 sleep 300
    7 ps -o pid,args
ps2

real	0m10.812s
```

С `--init` перед программой стоит крошечный init, который пересылает сигнал:

```bash
docker run -d --init --name p3 t:exec
docker exec p3 ps -o pid,args
time docker stop -t 10 p3
docker inspect ps2 p3 --format '{{.Name}} exit={{.State.ExitCode}}'   # 137 = 128+9, 143 = 128+15
```

```text
PID   COMMAND
    1 /sbin/docker-init -- sleep 300
    7 sleep 300
    8 ps -o pid,args
p3

real	0m0.822s
/ps2 exit=137
/p3 exit=143
```

Форма shell с двумя командами оставляет PID 1 за оболочкой (сборка предупреждает об этом: `JSONArgsRecommended`):

```bash
docker build -t t:shell2 -f pid1/Dockerfile.shell2 pid1 2>&1 | grep -i warn
docker run -d --name p4 t:shell2
docker exec p4 ps -o pid,args
docker rm -f ps2 p3 p4
```

```text
1 warning found (use docker --debug to expand):
PID   COMMAND
    1 /bin/sh -c sleep 300; echo done
    7 sleep 300
    8 ps -o pid,args
```

**Проверка:** код 137 — убит `SIGKILL`, 143 — завершился по `SIGTERM`. Тот же код 137 Kubernetes покажет у пода, который не уложился в `terminationGracePeriodSeconds`.

## Часть 7. Подвохи образа: ARG и удалённый файл

`ARG` не виден при запуске, но остаётся в истории образа:

```bash
mkdir -p argenv garbage
cat > argenv/Dockerfile <<'EOF'
FROM alpine:3.22
ARG TOKEN
ENV MODE=prod
RUN echo "build sees TOKEN=$TOKEN"
CMD ["sh", "-c", "echo run: TOKEN=[$TOKEN] MODE=[$MODE]"]
EOF
docker build -q --build-arg TOKEN=abc -t t:arg argenv
docker run --rm t:arg
docker history t:arg --no-trunc --format '{{.CreatedBy}}' | grep TOKEN=abc    # the "secret" leaked
```

```text
run: TOKEN=[] MODE=[prod]
RUN |1 TOKEN=abc /bin/sh -c echo "build sees TOKEN=$TOKEN" # buildkit
ARG TOKEN=abc
```

Файл, удалённый следующей инструкцией, остаётся в предыдущем слое:

```bash
cat > garbage/Dockerfile <<'EOF'
FROM alpine:3.22
RUN head -c 50000000 /dev/urandom > /big
RUN rm /big
EOF
docker build -q -t t:garbage garbage
docker history t:garbage --format 'table {{.CreatedBy}}\t{{.Size}}' | head -3
```

```text
CREATED BY                                      SIZE
RUN /bin/sh -c rm /big # buildkit               4.1kB
RUN /bin/sh -c head -c 50000000 /dev/urandom…   50MB
```

**Проверка:** слой на 50 МБ на месте. Создавать и удалять временные файлы нужно в одном `RUN`, а секреты передавать через `RUN --mount=type=secret` ([экспертная теория](expert.ru.md#подвох-arg-виден-в-истории-образа)).

## Часть 8. Реестр, digest и образ в кластере

Локальный реестр — тоже контейнер:

```bash
docker run -d --name learn-registry -p 15000:5000 registry:2
docker tag hello:multi localhost:15000/team/hello:1.0     # full name: registry/repository:tag
docker push localhost:15000/team/hello:1.0 2>&1 | tail -1
curl -s localhost:15000/v2/_catalog
curl -s localhost:15000/v2/team/hello/tags/list
docker image inspect alpine:3.22 --format '{{index .RepoDigests 0}}'   # tag -> immutable digest
```

```text
1.0: digest: sha256:efc89c25fecd92a9bc7a80a43ff56480cb24270ec61db0afe4935dddebd0da31 size: 855
{"repositories":["team/hello"]}
{"name":"team/hello","tags":["1.0"]}
alpine@sha256:49340b346798875b5592e5d420241f2f9cfba5f47e62ebb1446a1b34734e898f
```

```bash
docker rm -f learn-registry                  # the pushed image is gone with it
docker rmi localhost:15000/team/hello:1.0
```

Kubernetes запускает те же образы. Кластер kind не видит образы Docker на компьютере, их загружают на ноду командой `kind load`. Два образа для опытов: `hc:1.0` с заведомо падающим `HEALTHCHECK` и `g` с тегами `latest` и `1.0`.

```bash
kubectl config use-context kind-learn
kubectl create namespace learn-01
mkdir -p hc && printf 'FROM alpine:3.22\nHEALTHCHECK --interval=2s --timeout=1s --retries=1 CMD false\nCMD ["sleep", "300"]\n' > hc/Dockerfile
docker build -q -t hc:1.0 hc
docker run -d --name hc hc:1.0 && sleep 6
docker inspect hc --format '{{.State.Health.Status}}'     # Docker runs HEALTHCHECK
docker rm -f hc
printf 'FROM alpine:3.22\nCMD ["sleep", "300"]\n' | docker build -q -t g:latest -t g:1.0 -
kind load docker-image hello:multi hc:1.0 g:latest g:1.0 --name learn
```

```text
namespace/learn-01 created
unhealthy
Image: "hello:multi" with ID "sha256:efc8..." not yet present on node "learn-control-plane", loading...
Image: "hc:1.0" with ID "sha256:5733..." not yet present on node "learn-control-plane", loading...
Image: "g:latest" with ID "sha256:eb2f..." not yet present on node "learn-control-plane", loading...
Image: "g:1.0" with ID "sha256:eb2f..." not yet present on node "learn-control-plane", loading...
```

```bash
cat > pods.yaml <<'EOF'
apiVersion: v1
kind: Pod
metadata: {name: hello}
spec:
  containers:
    - name: app
      image: hello:multi
      imagePullPolicy: IfNotPresent
      env:
        - {name: GREETING, value: Hi}
---
apiVersion: v1
kind: Pod
metadata: {name: hc}
spec:
  terminationGracePeriodSeconds: 1
  containers:
    - {name: app, image: "hc:1.0", imagePullPolicy: IfNotPresent}
---
apiVersion: v1
kind: Pod
metadata: {name: lt}
spec:
  terminationGracePeriodSeconds: 1
  containers:
    - {name: app, image: "g:latest"}
---
apiVersion: v1
kind: Pod
metadata: {name: pinned}
spec:
  terminationGracePeriodSeconds: 1
  containers:
    - {name: app, image: "g:1.0"}
EOF
kubectl -n learn-01 apply -f pods.yaml
kubectl -n learn-01 wait --for=condition=Ready pod/hello pod/hc pod/pinned --timeout=60s
kubectl -n learn-01 get pods
kubectl -n learn-01 get pods -o custom-columns='NAME:.metadata.name,IMAGE:.spec.containers[0].image,PULL:.spec.containers[0].imagePullPolicy'
```

```text
NAME     READY   STATUS         RESTARTS   AGE
hc       1/1     Running        0          13s
hello    1/1     Running        0          13s
lt       0/1     ErrImagePull   0          13s
pinned   1/1     Running        0          13s
NAME     IMAGE         PULL
hc       hc:1.0        IfNotPresent
hello    hello:multi   IfNotPresent
lt       g:latest      Always
pinned   g:1.0         IfNotPresent
```

- `hc` в Kubernetes `Ready`, хотя Docker считает его `unhealthy`: kubelet не читает `HEALTHCHECK`, здоровье задают пробы в манифесте.
- `lt` с тегом `latest` получил политику `Always` и пытается скачать `docker.io/library/g`, хотя образ уже на ноде; `pinned` с тем же образом и тегом `1.0` запустился.

```bash
kubectl -n learn-01 describe pod lt | grep -E 'Failed to pull' | head -1
kubectl -n learn-01 port-forward pod/hello 18090:8080 >/dev/null & sleep 2   # reach the pod from the laptop
curl -s localhost:18090
kill %1                                                                    # stop port-forward
```

```text
  Warning  Failed     15s   kubelet            Failed to pull image "g:latest": failed to pull and unpack image "docker.io/library/g:latest": failed to resolve reference "docker.io/library/g:latest": pull access denied, repository does not exist or may require authorization: server message: insufficient_scope: authorization failed
Hi from hello
```

**Проверка:** под `hello` отвечает именем пода — это тот же образ, что запускал Docker в части 2.

## Убрать за собой

```bash
kubectl delete namespace learn-01                          # all pods of the module
docker rmi t:user t:cmd t:exec t:shell2 t:arg t:garbage t:ctx hc:1.0 g:latest g:1.0
cd ~ && rm -rf /tmp/k8s01
kubectl get namespace learn-01                             # expect: NotFound
```

```text
namespace "learn-01" deleted
Error from server (NotFound): namespaces "learn-01" not found
```

Образы `hello:multi` и `hello:single` оставьте: `hello:multi` нужен в [практикуме модуля 03](../03-local-cluster-and-kubectl/practice.ru.md). Удалить их — `docker rmi hello:multi hello:single`.

## Связанные материалы

- [Базовая теория](basics.ru.md), [продвинутая](advanced.ru.md), [экспертная](expert.ru.md), [упражнения](exercises.ru.md)
- Следующий практикум: [архитектура Kubernetes](../02-architecture/practice.ru.md)
