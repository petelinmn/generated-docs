---
title: "systemd-сервис для приложения: базовая теория"
lang: ru
track: linux
kind: recipe
doc: basics
slug: systemd-service-for-app
part: 2
tags: [systemd, service, deployment, journald]
versions: "Ubuntu 26.04, systemd, Python 3"
status: draft
updated: 2026-12-07
---

# systemd-сервис для приложения: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Проверено в привилегированном контейнере Ubuntu 26.04 с systemd. Приложение — HTTP-сервер на Python, который слушает только `127.0.0.1`.

## Приложение

Оно работает на переднем плане, печатает логи без буферизации и завершается по `SIGTERM`:

`/opt/hello/app.py`:

```python
import http.server, os, signal, sys

PORT = int(os.environ.get("APP_PORT", "8000"))

class Handler(http.server.BaseHTTPRequestHandler):
    def do_GET(self):
        body = (os.environ.get("GREETING", "hello") + "\n").encode()
        self.send_response(200)
        self.send_header("Content-Length", str(len(body)))
        self.end_headers()
        self.wfile.write(body)

    def log_message(self, fmt, *args):
        print("request " + fmt % args, flush=True)

def stop(signum, frame):
    print("stopping cleanly", flush=True)
    sys.exit(0)

signal.signal(signal.SIGTERM, stop)
print(f"listening on {PORT}", flush=True)
http.server.HTTPServer(("127.0.0.1", PORT), Handler).serve_forever()
```

## Минимальный unit

`/etc/systemd/system/hello.service`:

```ini
[Unit]
Description=Hello app
After=network.target

[Service]
ExecStart=/usr/bin/python3 /opt/hello/app.py
Restart=on-failure

[Install]
WantedBy=multi-user.target
```

```console
$ systemctl daemon-reload
$ systemctl enable --now hello.service 2>&1 | sed 's/→.*/→ …/'
Created symlink '/etc/systemd/system/multi-user.target.wants/hello.service' → …
$ sleep 1
$ systemctl is-active hello; systemctl is-enabled hello
active
enabled
$ curl -s 127.0.0.1:8000
hello
$ journalctl -u hello -o cat --no-pager | tail -3
Started hello.service - Hello app.
listening on 8000
request "GET / HTTP/1.1" 200 -
```

`daemon-reload` перечитывает файлы, `enable --now` включает автозапуск и стартует.

## Перезапуск после сбоя

Убьём процесс — systemd поднимет новый:

```console
$ old=$(systemctl show hello -p MainPID --value)
$ kill -9 $old
$ sleep 2
$ new=$(systemctl show hello -p MainPID --value)
$ [ "$old" != "$new" ] && echo "restarted with a new PID"
restarted with a new PID
$ systemctl show hello -p NRestarts
NRestarts=1
```

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [11 · systemd](../../modules/11-systemd/overview.ru.md)
- [08 · Пользователи и группы](../../modules/08-users-and-groups/overview.ru.md)
- [16 · Безопасность](../../modules/16-security/overview.ru.md)

## Источники

- [systemd.service(5)](https://www.freedesktop.org/software/systemd/man/latest/systemd.service.html)
- [systemd.exec(5)](https://www.freedesktop.org/software/systemd/man/latest/systemd.exec.html)
- [systemd.unit(5)](https://www.freedesktop.org/software/systemd/man/latest/systemd.unit.html)
- [systemd.resource-control(5)](https://www.freedesktop.org/software/systemd/man/latest/systemd.resource-control.html)
