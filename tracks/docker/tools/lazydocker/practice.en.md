---
title: "Practicum: lazydocker"
lang: en
track: docker
kind: library
doc: practice
slug: lazydocker
part: 2
tags: [docker, lazydocker, tui, docker-compose, troubleshooting]
versions: "lazydocker 0.25.2 (docs only), Docker 29.6.1"
status: draft
updated: 2027-01-02
---

# Practicum: lazydocker

🌐 [Русский](practice.ru.md) · **English**

A small project of two services is viewed and controlled in lazydocker. Every action is paired with the Docker command that does the same, so the result can be checked.

> Run the blocks top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments: do not type them. Output is trimmed; identifiers, times and addresses will differ on another computer.

## Part 0. Preparation

lazydocker is installed on the computer in one of the ways below. It uses the current user's access to Docker and needs no separate server.

```bash
scoop install lazydocker                                     # Windows
brew install lazydocker                                      # macOS, Linux
go install github.com/jesseduffield/lazydocker@latest        # anywhere Go is installed
lazydocker --version
```

```bash
mkdir -p /tmp/dt-lazy && cd /tmp/dt-lazy
cat > compose.yaml <<'EOT'
name: learn-lazy
services:
  web:
    image: nginx:1.27-alpine
    ports:
      - "18151:80"
  worker:
    image: alpine:3.22
    command: ["sh", "-c", "i=0; while true; do i=$$((i+1)); echo job $$i done; sleep 1; done"]
    init: true
EOT
docker compose --progress quiet up -d --quiet-pull
docker compose ps --format 'table {{.Service}}\t{{.State}}\t{{.Image}}'
```

```text
SERVICE   STATE     IMAGE
web       running   nginx:1.27-alpine
worker    running   alpine:3.22
```

## Part 1. The first start

Started from a folder with `compose.yaml`, it also opens the services of that project.

```bash
cd /tmp/dt-lazy
lazydocker
```

1. Press `2` for the services; `web` and `worker` are there. 2. Press `3` for the containers outside the project. 3. `x` opens the list of actions of the current panel. 4. Press `q` to quit.

## Part 2. Logs

Select `worker` in the services panel: lines run on the logs tab at the right. The same in the terminal:

```bash
sleep 3
docker compose logs --no-log-prefix --tail 3 worker
```

```text
job 3 done
job 4 done
job 5 done
```

## Part 3. Stop and start

Select `worker`, press `s` and confirm the stop. Check the state in another terminal:

```bash
docker compose --progress quiet stop worker                  # the same as the s key
docker compose ps -a --format 'table {{.Service}}\t{{.State}}'
docker compose --progress quiet start worker                 # the same as the S key
docker compose ps -a --format 'table {{.Service}}\t{{.State}}'
```

```text
SERVICE   STATE
web       running
worker    exited
SERVICE   STATE
web       running
worker    running
```

**Check:** after `s` the service is `exited`, after `S` it is `running` again.

## Part 4. A shell in the container

The `E` key opens a shell in the selected container; leave it with `exit`.

```bash
docker compose exec -T web sh -c 'hostname; nginx -v 2>&1; ls /usr/share/nginx/html'
```

```text
c170e8e83ec8
nginx version: nginx/1.27.5
50x.html
index.html
```

## Part 5. Load

The stats tab of `web` shows CPU and memory graphs. Requests are needed to make the line move:

```bash
for i in $(seq 1 200); do curl -s -o /dev/null localhost:18151/; done; echo "200 requests sent"
docker compose logs --no-log-prefix web | grep -c 'GET / '
docker stats --no-stream --format 'table {{.Name}}\t{{.MemUsage}}' learn-lazy-web-1 learn-lazy-worker-1
```

```text
200 requests sent
200
NAME                  MEM USAGE / LIMIT
learn-lazy-web-1      18.15MiB / 31.18GiB
learn-lazy-worker-1   620KiB / 31.18GiB
```

## Part 6. A custom command

Commands from the settings file are called with the `c` key. The program prints the path of the file; edits apply after a restart.

```yaml
customCommands:
  containers:
    - name: who am i
      attach: false
      command: 'docker exec {{ .Container.ID }} id'
      serviceNames: []
```

It is easier to try the command in the terminal first, with a container name in place:

```bash
docker exec learn-lazy-web-1 id
```

```text
uid=0(root) gid=0(root) groups=0(root),0(root),1(bin),2(daemon),3(sys),4(adm),6(disk),10(wheel),11(floppy),20(dialout),26(tape),27(video)
```

## Cleaning up

The `d` key in lazydocker deletes the selected container, image or volume, so check what is selected. The sample project goes away with one command:

```bash
docker compose --progress quiet down
cd ~ && rm -rf /tmp/dt-lazy && echo removed
```

```text
removed
```

## Related materials

- [Overview](overview.en.md)
- [Basic theory](basics.en.md)
- [Advanced theory](advanced.en.md)
- [Expert theory](expert.en.md)
- [Exercises](exercises.en.md)
