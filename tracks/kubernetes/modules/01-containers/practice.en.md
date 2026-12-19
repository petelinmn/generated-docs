---
title: "Practicum: containers and Docker"
lang: en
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

# Practicum: containers and Docker

🌐 [Русский](practice.ru.md) · **English**

All the commands of the module are here in order: from an empty terminal to cleaning up. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the exercises are in [exercises](exercises.en.md).

> How to read: run the blocks top to bottom in one terminal. Lines after `#` are comments, do not type them. Output is trimmed; container IDs, digests and timings will differ on your machine.

## Part 0. Preparation

**Terminal.** Ubuntu in WSL or Git Bash, Docker Desktop running. The last part needs `kind` and the `learn` cluster (created in the [module 03 practicum](../03-local-cluster-and-kubectl/practice.en.md); without it, skip part 8). All files are created in a working folder by the commands below.

```bash
docker version --format 'client {{.Client.Version}} server {{.Server.Version}}'   # the server part must be there
mkdir -p /tmp/k8s01 && cd /tmp/k8s01     # all files below go here
```

```text
client 29.1.2 server 29.1.2
```

**Check:** the output has a server version. If you get `failed to connect to the docker API` instead, Docker Desktop is not running.

## Part 1. The application and two Dockerfiles

A tiny HTTP server in Go: it answers with a greeting from the `GREETING` variable and the host name. You do not need Go on your machine: the program is built inside Docker.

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

Two ways to build the same binary: in one stage (the compiler stays in the image) and in two (only the binary goes into the image).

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

**Check:** the multi-stage image is 40 times smaller. The first build downloads `golang:1.24-alpine` and takes about a minute.

## Part 2. Running, ports, variables, logs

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

One image, two containers: different host names (container IDs), and an environment variable changed the behaviour without a rebuild.

A container is an ordinary process, not a separate OS:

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

Stopping and removing:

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

**Check:** `Exited` means the container is stopped but exists until `docker rm`; while it exists, the name `h1` is taken.

## Part 3. Layers and cache

A rebuild without changes takes everything from the cache. The `grep` filter keeps the Dockerfile steps and the line after each of them:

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

Change the source: the steps before `COPY *.go` stay cached, everything after it runs again.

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

**Check:** the compilation was redone, `go.mod` was not. The final image has one layer with files: nothing from the `build` stage got into it.

`.dockerignore` removes files from the build context. The experiment goes in a separate folder:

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

**Check:** with `.dockerignore`, `.env` and `node_modules` did not get into the image. The context the client sends to the builder shrank from 5 MB to about a hundred bytes: see the `transferring context` line of the full output.

## Part 4. The write layer and volumes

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

A volume lives apart from the container:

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

**Check:** the first container is removed (`--rm`), and the second one read its file. Remove volumes by name: `docker volume prune` can take the data of other projects.

## Part 5. USER, ENTRYPOINT and CMD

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

`ENTRYPOINT` is the program, `CMD` its default arguments:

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

In Kubernetes `command` replaces `ENTRYPOINT`, and `args` replaces `CMD`.

## Part 6. PID 1 and SIGTERM

`sleep` installs no `SIGTERM` handler, and the kernel applies no default action to PID 1: the signal is ignored. The `-t 10` flag sets the wait before `SIGKILL` explicitly (10 seconds is Docker's default; Docker Desktop settings may change it).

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

With `--init` a tiny init runs in front of the program and forwards the signal:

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

The shell form with two commands leaves PID 1 to the shell (the build warns about it: `JSONArgsRecommended`):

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

**Check:** code 137 means killed by `SIGKILL`, 143 means it exited on `SIGTERM`. Kubernetes shows the same code 137 for a pod that did not fit into `terminationGracePeriodSeconds`.

## Part 7. Image gotchas: ARG and a deleted file

`ARG` is not visible at run time, but it stays in the image history:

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

A file deleted by the next instruction stays in the previous layer:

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

**Check:** the 50 MB layer is still there. Create and delete temporary files in one `RUN`, and pass secrets with `RUN --mount=type=secret` ([expert theory](expert.en.md#gotcha-arg-is-visible-in-image-history)).

## Part 8. A registry, digests and the image in the cluster

A local registry is a container too:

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

Kubernetes runs the same images. A kind cluster does not see the Docker images on your machine; they are loaded onto the node with `kind load`. Two images for the experiments: `hc:1.0` with a `HEALTHCHECK` that always fails and `g` with the tags `latest` and `1.0`.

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

- `hc` is `Ready` in Kubernetes although Docker considers it `unhealthy`: kubelet does not read `HEALTHCHECK`, health is set by probes in the manifest.
- `lt` with the `latest` tag got the `Always` policy and tries to pull `docker.io/library/g` although the image is already on the node; `pinned` with the same image and the tag `1.0` started.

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

**Check:** the `hello` pod answers with the pod name: it is the same image Docker ran in part 2.

## Cleaning up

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

Keep the `hello:multi` and `hello:single` images: `hello:multi` is used in the [module 03 practicum](../03-local-cluster-and-kubectl/practice.en.md). To remove them: `docker rmi hello:multi hello:single`.

## Related materials

- [Basics](basics.en.md), [advanced](advanced.en.md), [expert](expert.en.md), [exercises](exercises.en.md)
- Next practicum: [Kubernetes architecture](../02-architecture/practice.en.md)
