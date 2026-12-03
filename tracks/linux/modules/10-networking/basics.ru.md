---
title: "Сеть: базовая теория"
lang: ru
track: linux
kind: module
doc: basics
slug: 10-networking
part: 2
tags: [linux,networking,ip,ss,dns,curl,nftables,firewall,routing]
versions: "Ubuntu 26.04 LTS, iproute2 6.19, curl 8.18, nftables 1.1.6"
status: draft
updated: 2026-12-03
---

# Сеть: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [основы shell](../03-shell-basics/basics.ru.md). Вывод получен в контейнере `ubuntu:26.04` (iproute2 6.19, iputils 20250605, curl 8.18, BIND `dig` 9.20, nftables 1.1.6, netcat-openbsd), запущенном с `--cap-add NET_ADMIN`. Адреса шлюза и контейнера в выводе заменены на `GW` и `IP` там, где они зависят от машины.

> ⚠️ Правила firewall и маршруты меняют сеть. Запускайте примеры в одноразовом контейнере: `docker run --rm -it --cap-add NET_ADMIN ubuntu:26.04 bash`, затем `apt-get update && apt-get install -y iproute2 iputils-ping curl dnsutils netcat-openbsd nftables`. На реальном сервере по SSH неверное правило firewall может отрезать вам доступ.

## Адреса и интерфейсы

```console
$ ip -br addr
lo               UNKNOWN        127.0.0.1/8 ::1/128
eth0@if443       UP             172.17.0.2/16
$ ip -br link
lo               UNKNOWN        00:00:00:00:00:00 <LOOPBACK,UP,LOWER_UP>
eth0@if443       UP             8e:97:de:fe:bd:b2 <BROADCAST,MULTICAST,UP,LOWER_UP>
```

- `lo` — петлевой интерфейс (`127.0.0.1`), `eth0` — сетевой интерфейс контейнера.
- `/16` — длина префикса сети (маска): адреса `172.17.0.0–172.17.255.255` в одной сети.
- `ip -br` — краткий вывод; полный — `ip addr show`.

## Маршруты

```console
$ ip route
default via GW dev eth0
172.17.0.0/16 dev eth0 proto kernel scope link src IP
$ ip route get 8.8.8.8
8.8.8.8 via GW dev eth0 src IP
```

Пакеты в свою сеть `172.17.0.0/16` идут напрямую, всё остальное — на шлюз по умолчанию. `ip route get` показывает, каким путём пойдёт пакет к конкретному адресу.

## Имена и DNS

```console
$ cat /etc/nsswitch.conf | grep ^hosts
hosts:          files dns
$ getent hosts localhost
::1             localhost ip6-localhost ip6-loopback
$ getent hosts nosuchhost.invalid; echo exit=$?
exit=2
$ dig +noall +answer example.com A | awk '{print $1, $3, $4}'
example.com. IN A
example.com. IN A
```

- Сначала `/etc/hosts` (`files`), затем DNS-серверы из `/etc/resolv.conf`.
- `getent hosts` проверяет имя так же, как обычные программы; `dig` спрашивает DNS напрямую. У `example.com` в момент проверки было две записи `A`; сами адреса скрыты, они меняются.

## Проверка связи: ping и curl

```console
$ ping -c1 -W1 10.255.255.1 | tail -3 | head -2
--- 10.255.255.1 ping statistics ---
1 packets transmitted, 0 received, 100% packet loss, time 0ms
$ curl -s localhost:18080
hi
$ curl -s -o /dev/null -w "%{http_code} %{size_download}\n" localhost:18080
200 3
$ curl -s --max-time 2 localhost:18999; echo exit=$?
exit=7
```

- `ping -c1 -W1` — один пакет и секунда ожидания. Потери 100% — нет ответа (хост недоступен или ICMP фильтруется).
- `curl -w` печатает код ответа и размер; `--max-time` ограничивает ожидание.
- Код 7 — соединение не удалось (здесь — отклонено: на порту 18999 никто не слушает).

Тестовый HTTP-сервер на порту 18080 для этих примеров:

```bash
( while true; do printf 'HTTP/1.1 200 OK\r\nContent-Type: text/plain\r\nContent-Length: 3\r\nConnection: close\r\n\r\nhi\n' | nc -l -p 18080 -q1 >/dev/null 2>&1; done ) &
```

## Типичные ошибки новичков

- ❌ `ifconfig` и `netstat` → ✅ `ip` и `ss` (старые инструменты в минимальных системах часто не установлены).
- ❌ Проверять DNS через `ping` → ✅ `getent hosts`, `dig`.
- ❌ Делать выводы по `ping`: ICMP часто закрыт → ✅ проверять нужный порт (`curl`, `nc -z`).
- ❌ Править `/etc/resolv.conf` вручную на системе с systemd-resolved → ✅ настройки через сетевой менеджер.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Контейнеры: [Docker: сеть](../../../docker/modules/05-networking/basics.ru.md)

## Источники

- [ip(8) — man7](https://man7.org/linux/man-pages/man8/ip.8.html)
- [ip-route(8) — man7](https://man7.org/linux/man-pages/man8/ip-route.8.html)
- [nsswitch.conf(5) — man7](https://man7.org/linux/man-pages/man5/nsswitch.conf.5.html)
- [curl man page](https://curl.se/docs/manpage.html)
