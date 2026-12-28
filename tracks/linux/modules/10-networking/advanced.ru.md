---
title: "Сеть: продвинутая теория"
lang: ru
track: linux
kind: module
doc: advanced
slug: 10-networking
part: 2
tags: [linux,networking,ip,ss,dns,curl,nftables,firewall,routing]
versions: "Ubuntu 26.04 LTS, iproute2 6.19, curl 8.18, nftables 1.1.6"
status: draft
updated: 2026-12-28
---

# Сеть: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [основы](basics.ru.md). Вывод — из реальных запусков.

## Кто слушает порт: ss

```console
$ ss -ltn | grep 18080
LISTEN 0      1            0.0.0.0:18080      0.0.0.0:*
$ ss -ltnp | grep 18080
LISTEN 0      1            0.0.0.0:18080      0.0.0.0:*    users:(("nc",pid=N,fd=N))
$ ss -s | head -2
Total: 2
TCP:   574 (estab 0, closed 573, orphaned 0, timewait 5)
```

- Флаги: `-l` слушающие, `-t` TCP, `-u` UDP, `-n` без разрешения имён, `-p` процесс (для чужих процессов нужен root).
- `0.0.0.0:18080` — слушает на всех адресах; `127.0.0.1:…` — только локально (снаружи недоступно).
- `ss -s` — сводка; числа зависят от машины.

## Отказ, таймаут и проверка порта

```console
$ nc -zv -w1 127.0.0.1 18999 2>&1; echo exit=$?
nc: connect to 127.0.0.1 port 18999 (tcp) failed: Connection refused
exit=1
$ bash -c "exec 3<>/dev/tcp/127.0.0.1/18999"; echo exit=$?
bash: connect: Connection refused
bash: line 1: /dev/tcp/127.0.0.1/18999: Connection refused
exit=1
```

- **Connection refused** — до хоста дошли, но порт закрыт (никто не слушает или правило `reject`).
- **Таймаут** — ответа нет вовсе: пакет потерян или отброшен (`drop`) firewall'ом.
- `/dev/tcp/хост/порт` — встроенная возможность bash, удобна, если нет `nc` и `curl`.

## nftables: firewall

```console
$ nft list ruleset; echo exit=$?
exit=0
$ nft add table inet filter
$ nft add chain inet filter input '{ type filter hook input priority 0; policy accept; }'
$ nft add rule inet filter input tcp dport 18080 drop
$ nft list ruleset
table inet filter {
	chain input {
		type filter hook input priority filter; policy accept;
		tcp dport 18080 drop
	}
}
$ curl -s --max-time 2 localhost:18080; echo exit=$?
exit=28
$ nft flush ruleset; curl -s --max-time 2 localhost:18080
hi
```

- **Таблица** (`inet` — IPv4 и IPv6 вместе) содержит **цепочки**, цепочка с `hook input` видит входящие пакеты, `policy` — действие по умолчанию.
- Правило `drop` молча отбрасывает пакеты, поэтому `curl` получил **таймаут** (код 28), а не отказ.
- `nft flush ruleset` удаляет все правила. Правила, добавленные командами, живут до перезагрузки; постоянные лежат в `/etc/nftables.conf`.
- `ufw` (Ubuntu) и `firewalld` (Fedora/RHEL) — обёртки, которые создают правила nftables за вас.

## Временные адреса и маршруты

```console
$ ip addr add 10.99.0.1/24 dev lo; ip -br addr show lo; ip addr del 10.99.0.1/24 dev lo; ip -br addr show lo
lo               UNKNOWN        127.0.0.1/8 10.99.0.1/24 ::1/128
lo               UNKNOWN        127.0.0.1/8 ::1/128
$ ip route add 10.77.0.0/16 via 127.0.0.1 dev lo; ip route show | grep 10.77; ip route del 10.77.0.0/16
10.77.0.0/16 via 127.0.0.1 dev lo
```

Изменения через `ip` не сохраняются после перезагрузки; постоянная настройка делается через netplan (Ubuntu), NetworkManager или systemd-networkd.

## Лучшие практики

- Диагностируйте по слоям: интерфейс → маршрут → DNS → порт → приложение.
- Слушайте на `127.0.0.1`, если сервису не нужен внешний доступ.
- В firewall по умолчанию запрещайте входящие и открывайте нужное; на удалённом сервере сначала разрешите SSH.
- Для проверки HTTP используйте `curl -sS -o /dev/null -w '%{http_code}'` и коды выхода.

## Частые ошибки

- ❌ Путать «refused» и «timeout» → ✅ refused — порт закрыт, timeout — пакеты теряются или отбрасываются.
- ❌ Сервис слушает `127.0.0.1`, а к нему ходят снаружи → ✅ `ss -ltn` покажет адрес.
- ❌ Применить правило `drop` для SSH на удалённом сервере → ✅ сначала правило `accept` для SSH.
- ❌ Ждать, что `ip addr add` переживёт перезагрузку → ✅ постоянная конфигурация.

## Связанные материалы

- Раньше: [основы](basics.ru.md)
- Дальше: [экспертная теория](expert.ru.md)

## Источники

- [ss(8) — man7](https://man7.org/linux/man-pages/man8/ss.8.html)
- [nft(8) — nftables wiki](https://wiki.nftables.org/wiki-nftables/index.php/Main_Page)
- [nftables: Quick reference in 10 minutes](https://wiki.nftables.org/wiki-nftables/index.php/Quick_reference-nftables_in_10_minutes)
- [Ubuntu Server: firewall (ufw)](https://documentation.ubuntu.com/server/how-to/security/firewalls/)
- [Bash: Redirections (/dev/tcp)](https://www.gnu.org/software/bash/manual/html_node/Redirections.html)
