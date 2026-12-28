---
title: "Сеть"
lang: ru
track: linux
kind: module
doc: overview
slug: 10-networking
part: 2
levels: [1, 2, 3, 4]
tags: [linux,networking,ip,ss,dns,curl,nftables,firewall,routing]
versions: "Ubuntu 26.04 LTS, iproute2 6.19, curl 8.18, nftables 1.1.6"
status: draft
updated: 2026-12-28
---

# Сеть

🌐 **Русский** · [English](overview.en.md)

> Почти любая проблема «не работает» на сервере сводится к четырём вопросам: есть ли адрес, есть ли маршрут, разрешается ли имя и слушает ли порт.

## Коротко

У интерфейса есть **адрес** (`ip addr`), у системы — **таблица маршрутов** (`ip route`), имена переводятся в адреса через `/etc/hosts` и **DNS** (`getent`, `dig`), а программы **слушают порты** (`ss -ltn`). Проверить связь можно `ping` (ICMP) и `curl` (HTTP), а фильтровать трафик — **nftables** (или его обёрткой `ufw`).

## Ключевые идеи

- **`ip`** из iproute2 заменил устаревшие `ifconfig` и `route`.
- **Маршрут по умолчанию** (`default via …`) отправляет всё, для чего нет точного маршрута.
- **Порядок разрешения имён** задаёт `/etc/nsswitch.conf`: обычно сначала `/etc/hosts`, затем DNS.
- **`ss -ltnp`** показывает, кто слушает TCP-порт.
- **`curl`** отличает ошибки по кодам выхода: 7 — соединение отклонено, 28 — таймаут.
- **Firewall** в современном Linux — nftables: таблицы, цепочки, правила.

## Минимальный пример

```console
$ ip -br addr
lo               UNKNOWN        127.0.0.1/8 ::1/128
eth0@if443       UP             172.17.0.2/16
```

Подробности — в [базовой теории](basics.ru.md).

## Когда нужно и когда нет

| Симптом | Куда смотреть |
|---|---|
| Нет связи вообще | `ip addr`, `ip route`, `ping` шлюза |
| Не открывается по имени, но открывается по IP | DNS: `getent hosts`, `dig`, `/etc/resolv.conf` |
| `Connection refused` | никто не слушает порт: `ss -ltn` |
| Таймаут | firewall или маршрут: `nft list ruleset`, `ip route get` |

- ❌ Не отключайте firewall целиком «чтобы заработало»: найдите конкретное правило.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [Практикум](practice.ru.md) | все команды модуля подряд с комментариями: от пустого терминала до очистки |
| [1. Базовая теория](basics.ru.md) | адреса, маршруты, DNS, `ping`, `curl` |
| [2. Продвинутая теория](advanced.ru.md) | `ss`, порты, nftables, маршрутизация |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn linux 10-networking level 5` |
| 6. Тесты | пока не создан — `/learn linux 10-networking level 6` |

## Связанные материалы

- Раньше: [09 · Bash-скрипты](../09-bash-scripting/overview.ru.md), [06 · Процессы и сигналы](../06-processes/overview.ru.md)
- Контейнеры: [Docker: сеть](../../../docker/modules/05-networking/overview.ru.md), [Kubernetes: Services](../../../kubernetes/modules/06-services/overview.ru.md)
- Дальше: [11 · systemd](../11-systemd/overview.ru.md), [12 · SSH](../12-ssh/overview.ru.md)
- [Рецепт: Nginx как reverse proxy](../../recipes/nginx-reverse-proxy/overview.ru.md)
- [Облака: сети](../../../cloud/modules/05-networking/overview.ru.md)
- [Инструмент: curl](../../tools/curl/overview.ru.md)
- [Инструмент: nginx](../../tools/nginx/overview.ru.md)
