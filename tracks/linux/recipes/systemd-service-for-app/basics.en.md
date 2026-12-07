---
title: "A systemd service for an application: basics"
lang: en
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

# A systemd service for an application: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Verified in a privileged Ubuntu 26.04 container running systemd. The application is a Python HTTP server listening on `127.0.0.1` only.

## The application

It runs in the foreground, prints logs unbuffered and exits on `SIGTERM`:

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

## A minimal unit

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

`daemon-reload` rereads the files, `enable --now` turns on autostart and starts.

## Restart after a failure

Kill the process and systemd brings up a new one:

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

## Related materials

- [Advanced theory](advanced.en.md)
- [11 · systemd](../../modules/11-systemd/overview.en.md)
- [08 · Users and groups](../../modules/08-users-and-groups/overview.en.md)
- [16 · Security](../../modules/16-security/overview.en.md)

## Sources

- [systemd.service(5)](https://www.freedesktop.org/software/systemd/man/latest/systemd.service.html)
- [systemd.exec(5)](https://www.freedesktop.org/software/systemd/man/latest/systemd.exec.html)
- [systemd.unit(5)](https://www.freedesktop.org/software/systemd/man/latest/systemd.unit.html)
- [systemd.resource-control(5)](https://www.freedesktop.org/software/systemd/man/latest/systemd.resource-control.html)
