---
title: "nginx: basics"
lang: en
track: linux
kind: library
doc: basics
slug: nginx
part: 2
tags: [nginx, web-server, reverse-proxy, load-balancing, caching, tls]
versions: "nginx 1.28.3 (Ubuntu 26.04), 1.30"
status: draft
updated: 2026-12-14
---

# nginx: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/examples/)

**Code:** [`examples/01-static-site.sh`](code/examples/01-static-site.sh). The scripts create everything in a temporary folder and clean up after themselves, so paths may differ from the ones in the text; the behavior and output are the same.

The examples were run in an Ubuntu 26.04 container (`apt install nginx`, version 1.28.3). The site lives in `/srv/site`, the default site `/etc/nginx/sites-enabled/default` is removed.

## How it works

```mermaid
flowchart LR
    C[Client] --> W[worker]
    M[master: reads the configuration] -. controls .-> W
    W --> F[(files)]
    W --> A[application]
```

The **master** runs as root: it opens ports, reads the configuration, starts and stops workers. A **worker** runs as an unprivileged user and serves connections. The usual `worker_processes auto` means one per core.

## Configuration

The main file is `/etc/nginx/nginx.conf`. It consists of **directives** (`listen 8080;`) and **blocks** (`server { … }`):

| Block | What it configures |
|---|---|
| top level (main) | user, number of workers, modules |
| `events` | connections per worker |
| `http` | everything about HTTP shared by sites |
| `server` | one virtual server |
| `location` | handling of a group of paths |

In the Ubuntu package `nginx.conf` includes the files from `/etc/nginx/conf.d/*.conf` and `/etc/nginx/sites-enabled/*`. A separate site goes there.

## A static site

```nginx
server {
    listen 8080;
    root /srv/site;

    location / {
        try_files $uri $uri/ =404;
    }
}
```

`root` sets the directory, `try_files` tries the options in turn: the file at the request path, then a directory with that name, otherwise code 404.

```console
$ curl -s http://127.0.0.1:8080/
<h1>home</h1>
$ curl -s -o /dev/null -w "%{http_code}\n" http://127.0.0.1:8080/nope
404
$ tail -n 1 /var/log/nginx/access.log
127.0.0.1 - - [14/Dec/2026:19:09:14 +0000] "GET /nope HTTP/1.1" 404 162 "-" "curl/8.18.0"
$ ps -C nginx -o user,cmd | head -3
USER     CMD
root     nginx: master process nginx
www-data nginx: worker process
```

## Checking and applying

```bash
nginx -t            # check the syntax and referenced files
nginx -s reload     # apply without dropping connections
nginx -T            # print the whole effective configuration
```

A broken configuration is not applied on `reload`: the previous one keeps working.

```console
$ nginx -t
2026/12/14 19:09:14 [emerg] 67#67: unexpected "}" in /etc/nginx/conf.d/bad.conf:1
nginx: configuration file /etc/nginx/nginx.conf test failed
$ nginx -s reload
2026/12/14 19:09:14 [emerg] 68#68: unexpected "}" in /etc/nginx/conf.d/bad.conf:1
$ curl -s http://127.0.0.1:8080/
<h1>home</h1>
```

This is safe but treacherous: `systemctl reload nginx` may not show the error, and you will think the changes are live. Always run `nginx -t` first.

## Logs

- `/var/log/nginx/access.log` — one line per request: address, time, request, code, size, client.
- `/var/log/nginx/error.log` — reasons for errors: missing file, unreachable application, configuration error.

Got a 404, 502 or 403? Read `error.log` first.

## Common mistakes

- ❌ A missing `;` or `}` → `nginx -t` names the file and the line.
- ❌ 403 on static files → the `www-data` user cannot read the file or enter one of the directories on the path.
- ❌ A file was changed and no `reload` followed.

## Related materials

- [Advanced](advanced.en.md)
- [04 · Files and permissions](../../modules/04-files-and-permissions/overview.en.md)
- [11 · systemd](../../modules/11-systemd/overview.en.md)

## Sources

- [Beginner's Guide](https://nginx.org/en/docs/beginners_guide.html)
- [Controlling nginx](https://nginx.org/en/docs/control.html)
- [Command-line parameters](https://nginx.org/en/docs/switches.html)
