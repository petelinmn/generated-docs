---
title: "Сеть: экспертная теория"
lang: ru
track: linux
kind: module
doc: expert
slug: 10-networking
part: 2
tags: [linux,networking,ip,ss,dns,curl,nftables,firewall,routing]
versions: "Ubuntu 26.04 LTS, iproute2 6.19, curl 8.18, nftables 1.1.6"
status: draft
updated: 2026-12-03
---

# Сеть: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Версии: iproute2 6.19, curl 8.18, nftables 1.1.6, BIND 9.20.

## Справочник

### iproute2

| Команда | Назначение |
|---|---|
| `ip -br addr`, `ip addr add/del АДРЕС/ПРЕФИКС dev ИФ` | адреса |
| `ip -br link`, `ip link set ИФ up/down` | интерфейсы |
| `ip route`, `ip route add/del СЕТЬ via ШЛЮЗ`, `ip route get АДРЕС` | маршруты |
| `ip neigh` | ARP/соседи |
| `ip netns` | сетевые пространства имён |
| `ss -ltnup`, `ss -tan state established`, `ss -s` | сокеты |

### Диагностика

| Инструмент | Что проверяет |
|---|---|
| `ping -c N -W СЕК` | ICMP-доступность |
| `getent hosts ИМЯ` | системное разрешение имени |
| `dig [+short] [@сервер] ИМЯ ТИП` | DNS напрямую |
| `curl -sS -o /dev/null -w '%{http_code}' --max-time N` | HTTP |
| `nc -zv -w N ХОСТ ПОРТ` | TCP-порт |
| `tracepath`/`traceroute`, `mtr` | путь до хоста |
| `tcpdump -i ИФ port N` | пакеты |

### Коды выхода curl

| Код | Смысл |
|---|---|
| 0 | успех |
| 6 | не удалось разрешить имя |
| 7 | не удалось подключиться |
| 22 | HTTP-ошибка при `--fail` |
| 28 | таймаут |
| 35, 60 | ошибки TLS |

### nftables

| Команда | Назначение |
|---|---|
| `nft list ruleset` | показать всё |
| `nft add table inet ИМЯ` | таблица |
| `nft add chain … '{ type filter hook input priority 0; policy drop; }'` | цепочка |
| `nft add rule … tcp dport 22 accept`, `ct state established,related accept` | правила |
| `nft flush ruleset` | удалить всё |
| `nft -f /etc/nftables.conf` | загрузить из файла |

### Файлы

| Файл | Назначение |
|---|---|
| `/etc/hosts` | статические имена |
| `/etc/resolv.conf` | DNS-серверы |
| `/etc/nsswitch.conf` | порядок источников |
| `/etc/netplan/*.yaml` | постоянная настройка сети в Ubuntu |
| `/etc/nftables.conf` | постоянные правила |
| `/proc/sys/net/…` (`sysctl`) | параметры сетевого стека |

## Внутреннее устройство

- **Стек:** приложение пишет в сокет, ядро выбирает маршрут, интерфейс и адрес источника (`src` в `ip route get`).
- **Порт `LISTEN`** — сокет, на который ядро принимает соединения; очередь входящих — `Send-Q` у `LISTEN` в `ss -l`.
- **Отказ** — ядро получателя ответило TCP RST (порт не слушается); **таймаут** — ответа нет.
- **netfilter** — механизм ядра, на хуках которого работают правила nftables (`prerouting`, `input`, `forward`, `output`, `postrouting`).
- **Контейнеры** получают своё сетевое пространство имён и виртуальный интерфейс (`eth0@if443` — пара veth), см. [Docker: сеть](../../../docker/modules/05-networking/expert.ru.md).

## Подвохи

### drop даёт таймаут, а не отказ

С правилом `tcp dport 18080 drop` `curl` ждал до `--max-time` и вернул 28, а не 7 (см. [продвинутую теорию](advanced.ru.md#nftables-firewall)). Для явного отказа используют `reject`.

### dig спрашивает не тот сервер

```console
$ dig +short localhost @127.0.0.1
;; communications error to 127.0.0.1#53: connection refused
;; communications error to 127.0.0.1#53: connection refused
```

`@сервер` задаёт DNS-сервер явно; на `127.0.0.1` DNS не запущен. При этом `getent hosts localhost` сработал через `/etc/hosts`: `dig` файл `/etc/hosts` не читает.

### `localhost` разрешился в IPv6

```console
$ getent hosts localhost
::1             localhost ip6-localhost ip6-loopback
```

Сервис, слушающий только `127.0.0.1`, может не отвечать клиенту, выбравшему `::1`.

### ping — не проверка сервиса

ICMP часто запрещён, а `ping` успешен и при упавшем приложении. Проверяйте нужный порт.

### Потеря доступа по SSH

Правило `policy drop` в цепочке `input` без разрешения SSH и `ct state established,related accept` отрежет текущую сессию. Порядок: разрешить SSH и установленные соединения, затем менять политику.

### Временные изменения

`ip addr add`, `ip route add` и `nft add` действуют до перезагрузки.

## Компромиссы и альтернативы

- **nftables или ufw/firewalld:** обёртки проще, nftables гибче.
- **`curl` или `wget`/`httpie`:** `curl` есть почти везде и даёт точные коды выхода.
- **`ss` или `netstat`/`lsof -i`:** `ss` быстрее и есть в iproute2.
- **Ручная настройка или сетевые менеджеры:** менеджеры сохраняют конфигурацию и переживают перезагрузку.

## Вопросы с собеседований

<details><summary>1. Чем `ip` лучше `ifconfig`?</summary>

`ip` из iproute2 — актуальный инструмент: адреса, маршруты, правила, namespaces; `ifconfig` из net-tools устарел и часто не установлен.

→ [Основы](basics.ru.md#адреса-и-интерфейсы)

</details>

<details><summary>2. Что такое маршрут по умолчанию?</summary>

Маршрут `default via шлюз`, по которому уходят пакеты без более точного маршрута.

→ [Основы](basics.ru.md#маршруты)

</details>

<details><summary>3. Как узнать, каким путём пойдёт пакет?</summary>

`ip route get адрес`.

→ [Основы](basics.ru.md#маршруты)

</details>

<details><summary>4. В каком порядке разрешаются имена?</summary>

По `/etc/nsswitch.conf`: обычно `files` (`/etc/hosts`), затем `dns` (`/etc/resolv.conf`).

→ [Основы](basics.ru.md#имена-и-dns)

</details>

<details><summary>5. Чем `getent hosts` отличается от `dig`?</summary>

`getent` идёт через системный резолвер (как программы, учитывая `/etc/hosts`), `dig` спрашивает DNS-сервер напрямую.

→ [Основы](basics.ru.md#имена-и-dns)

</details>

<details><summary>6. Как узнать, какой процесс слушает порт?</summary>

`ss -ltnp` (под root для чужих процессов).

→ [Продвинутый](advanced.ru.md#кто-слушает-порт-ss)

</details>

<details><summary>7. Чем `0.0.0.0:80` отличается от `127.0.0.1:80`?</summary>

Первый слушает на всех адресах, второй — только локально.

→ [Продвинутый](advanced.ru.md#кто-слушает-порт-ss)

</details>

<details><summary>8. Чем Connection refused отличается от таймаута?</summary>

Refused — хост ответил отказом (порт закрыт, `reject`); таймаут — ответа нет (потеря, `drop`).

→ [Продвинутый](advanced.ru.md#отказ-таймаут-и-проверка-порта)

</details>

<details><summary>9. Что означают коды `curl` 7 и 28?</summary>

7 — не удалось подключиться, 28 — истёк таймаут.

→ [Продвинутый](advanced.ru.md#nftables-firewall)

</details>

<details><summary>10. Из чего состоит конфигурация nftables?</summary>

Таблицы (семейство `inet`, `ip`…), цепочки с хуками (`input`, `forward`, `output`) и политикой, правила.

→ [Продвинутый](advanced.ru.md#nftables-firewall)

</details>

<details><summary>11. Как не потерять доступ при настройке firewall по SSH?</summary>

Сначала разрешить SSH, затем включать запрет по умолчанию; держать открытую сессию и/или таймер отката.

→ [Экспертный](expert.ru.md#подвохи)

</details>

<details><summary>12. Сохраняются ли изменения `ip addr add` после перезагрузки?</summary>

Нет; постоянная настройка — netplan, NetworkManager или systemd-networkd.

→ [Продвинутый](advanced.ru.md#временные-адреса-и-маршруты)

</details>

<details><summary>13. Почему `ping` не доказывает, что сервис работает?</summary>

ICMP может быть закрыт, а сервис — упасть при работающей сети; проверяйте нужный порт.

→ [Экспертный](expert.ru.md#подвохи)

</details>

<details><summary>14. Как проверить порт без `nc` и `curl`?</summary>

Встроенный в bash `/dev/tcp/хост/порт`: `exec 3<>/dev/tcp/host/port`.

→ [Продвинутый](advanced.ru.md#отказ-таймаут-и-проверка-порта)

</details>

## Связанные материалы

- Раньше: [основы](basics.ru.md), [продвинутая теория](advanced.ru.md)
- Контейнеры: [Docker: сеть](../../../docker/modules/05-networking/expert.ru.md), [Kubernetes: Services](../../../kubernetes/modules/06-services/overview.ru.md)

## Источники

- [ip(8) — man7](https://man7.org/linux/man-pages/man8/ip.8.html)
- [ss(8) — man7](https://man7.org/linux/man-pages/man8/ss.8.html)
- [curl: exit codes](https://curl.se/libcurl/c/libcurl-errors.html)
- [nftables wiki](https://wiki.nftables.org/wiki-nftables/index.php/Main_Page)
- [Netplan documentation](https://netplan.readthedocs.io/en/stable/)
