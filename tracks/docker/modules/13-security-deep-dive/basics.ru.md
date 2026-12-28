---
title: "Безопасность Docker: основы углублённого курса"
lang: ru
track: docker
kind: module
doc: basics
slug: 13-security-deep-dive
part: 3
tags: [docker,security,seccomp,no-new-privileges,pids-limit,least-privilege,docker-socket,threat-model]
versions: "Docker Engine 29.6 (Docker Desktop, WSL2)"
status: draft
updated: 2026-12-28
---

# Безопасность Docker: основы углублённого курса

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [модуль 08](../08-image-optimization-and-security/advanced.ru.md). Вывод — из реальных запусков (Docker Desktop, WSL2).

## О чём этот модуль

[Модуль 12](../12-internals/basics.ru.md) показал, что контейнер — процесс на общем ядре, а [модуль 08](../08-image-optimization-and-security/basics.ru.md) — отдельные меры защиты. Здесь они собираются в единую картину: какие угрозы реальны для сервиса магазина и какие настройки запуска им противостоят. К концу модуля читатель умеет:

- назвать основные угрозы контейнеру и меры против каждой;
- запустить контейнер с набором ограничений и проверить, что они действуют;
- объяснить, что делают `no-new-privileges`, seccomp и `--pids-limit`;
- объяснить, почему `--privileged` отменяет защиту.

## Модель: несколько барьеров друг за другом

**Модель угроз (threat model)** — перечень того, от чего защищаются. Для контейнера это взлом самого приложения, выход за пределы контейнера через ядро, вредоносный образ, исчерпание ресурсов соседом и утечка секретов. Ни одна мера не закрывает всё, поэтому защита — это **эшелонированная оборона (defense in depth)**: если злоумышленник прошёл один барьер, следующий его останавливает. **seccomp** — фильтр системных вызовов ядра: Docker по умолчанию блокирует опасные. **`no-new-privileges`** запрещает процессу и его потомкам получать права выше текущих (например, через программы с битом setuid). **`--pids-limit`** ограничивает число процессов.

Аналогия: банк защищает деньги не одним замком, а дверью, охраной, сейфом и сигнализацией.

```mermaid
flowchart TD
  A[attacker in the app process] --> B1[not root: --user]
  B1 --> B2[no capabilities: --cap-drop ALL]
  B2 --> B3[read-only file system]
  B3 --> B4[no-new-privileges + seccomp]
  B4 --> B5[pids and memory limits]
  B5 --> H[host and neighbors are protected]
```

## Модель угроз

| Угроза | Основные меры |
|---|---|
| Взломанное приложение внутри контейнера | не root, `--cap-drop ALL`, `--read-only`, `no-new-privileges` |
| Выход из контейнера через ядро | актуальное ядро, seccomp, sandbox-рантайм |
| Вредоносный или уязвимый образ | проверенные источники, закрепление по дайджесту, сканирование |
| Исчерпание ресурсов соседом | `--memory`, `--cpus`, `--pids-limit` |
| Утечка секретов | секреты сборки и запуска, не `ENV` |

## no-new-privileges и seccomp

```console
$ docker run --rm alpine:3.20 grep NoNewPrivs /proc/self/status
NoNewPrivs:	0
$ docker run --rm --security-opt no-new-privileges alpine:3.20 grep NoNewPrivs /proc/self/status
NoNewPrivs:	1
$ docker run --rm alpine:3.20 grep Seccomp: /proc/self/status
Seccomp:	2
```

- `NoNewPrivs` равен `0`, пока не включён `--security-opt no-new-privileges`; после этого процесс и его потомки не могут получить больше прав (например, через setuid-программы).
- `Seccomp: 2` означает, что к процессу применён фильтр системных вызовов: у Docker есть профиль по умолчанию, блокирующий опасные вызовы.

## Лимит процессов

```console
$ docker run --rm --pids-limit 20 alpine:3.20 sh -c 'for i in $(seq 1 40); do sleep 2 & done; wait' 2>&1 | grep -c -i "resource temporarily"
1
```

С `--pids-limit 20` оболочка не смогла породить 40 процессов: появились сообщения `Resource temporarily unavailable`. Лимит защищает хост от «форк-бомбы» в контейнере.

## Сценарий: одни и те же действия «атакующего» в трёх конфигурациях

Скрипт `inside.sh` выполняется внутри контейнера (передаётся через stdin) и пробует пять действий: запись в `/etc`, смену владельца файла, монтирование, чтение `NoNewPrivs` и запуск 40 процессов. Скрипт `attack.sh` запускает его в обычном, «закалённом» и привилегированном контейнере. `--privileged` показан только для сравнения и никогда не используется в продакшене.

`inside.sh`:

```bash
# Runs inside the container (fed through stdin).
check() {  # label, then the command; prints ok or blocked with the reason
  label=$1; shift
  if out=$("$@" 2>&1); then echo "  $label ok"; else echo "  $label blocked: $(echo "$out" | head -1 | sed 's/^[a-z]*: //')"; fi
}
check "write /etc/pwned:  " sh -c 'echo x > /etc/pwned'
check "chown a file:      " sh -c 'touch /tmp/f && chown 1:1 /tmp/f'
check "mount a tmpfs:     " mount -t tmpfs none /mnt
echo "  NoNewPrivs:        $(grep NoNewPrivs /proc/self/status | cut -f2)"
if sh -c 'for i in $(seq 1 40); do sleep 1 & done; wait' 2>&1 | grep -q "can't fork"; then echo "  40 processes:      blocked (can't fork)"; else echo "  40 processes:      ok"; fi
```

`attack.sh`:

```bash
#!/usr/bin/env bash
# The same "attacker" actions (inside.sh) run in three container configurations.
set -u
export MSYS_NO_PATHCONV=1
HARD="--user 10001 --read-only --tmpfs /tmp --cap-drop ALL --security-opt no-new-privileges --pids-limit 20 --memory 64m"
run() { echo "$1:"; shift; docker run --rm -i "$@" alpine:3.20 sh -s < inside.sh 2>&1; }
run "default container" --tmpfs /tmp
run "hardened container" $HARD
run "privileged container (never in production)" --privileged --tmpfs /tmp
```

```text
default container:
  write /etc/pwned:   ok
  chown a file:       ok
  mount a tmpfs:      blocked: permission denied (are you root?)
  NoNewPrivs:        0
  40 processes:      ok
hardened container:
  write /etc/pwned:   blocked: can't create /etc/pwned: Read-only file system
  chown a file:       blocked: /tmp/f: Operation not permitted
  mount a tmpfs:      blocked: permission denied (are you root?)
  NoNewPrivs:        1
  40 processes:      blocked (can't fork)
privileged container (never in production):
  write /etc/pwned:   ok
  chown a file:       ok
  mount a tmpfs:      ok
  NoNewPrivs:        0
  40 processes:      ok
```

### Разбор

- Обычный контейнер позволяет записать файл в `/etc`, сменить владельца и запустить сорок процессов; монтирование заблокировано, потому что у Docker по умолчанию нет права `CAP_SYS_ADMIN`.
- «Закалённый» контейнер блокирует каждое действие: файловая система только для чтения, права отняты (`Operation not permitted`), `NoNewPrivs` равен 1, а 40 процессов упираются в `--pids-limit 20` (`can't fork`).
- Привилегированный контейнер разрешает всё, включая монтирование: `--privileged` снимает ограничения, и из такого контейнера можно управлять хостом.
- Меры независимы: каждая закрывает свой путь, поэтому их применяют вместе.

## Когда что использовать

| Угроза | Мера | Не подходит, лучше |
|---|---|---|
| взлом приложения | не root, `--cap-drop ALL`, `--read-only`, `no-new-privileges` | `--privileged` «чтобы заработало» |
| выход через ядро | свежее ядро, seccomp по умолчанию, песочница | отключать seccomp из-за мелкой ошибки: разрешить один вызов |
| вредоносный образ | доверенные источники, дайджест, сканирование | `latest` из неизвестного реестра |
| исчерпание ресурсов | `--memory`, `--cpus`, `--pids-limit` | отсутствие лимитов |
| утечка секретов | секреты сборки и запуска | `ENV` и аргументы сборки |

Сравнение с аналогами: в Kubernetes те же барьеры — `securityContext`, Pod Security Standards и NetworkPolicy ([трек Kubernetes](../../../kubernetes/overview.ru.md)); общие принципы — в треках [безопасности инфраструктуры](../../../infrastructure-security/overview.ru.md) и [безопасности приложений](../../../application-security/overview.ru.md).

## Попробуйте сами

1. Запустите обычный контейнер с `--cap-add SYS_ADMIN` и выполните `mount -t tmpfs none /mnt`. Что получится?
2. Повысьте `--pids-limit` до 100 и повторите запуск сорока процессов. Что изменится?
3. Почему мер несколько, если `--read-only` уже запрещает запись?

<details>
<summary>Ответы</summary>

1. Монтирование проходит (проверено запуском: `mounted`): добавленное право `SYS_ADMIN` открывает то, что Docker по умолчанию закрывает; такие права добавляют только осознанно.
2. Все сорок процессов запускаются (проверено: `all-forked`): лимит больше нужного.
3. `--read-only` не мешает смене владельца, запуску процессов и использованию сети; каждая мера закрывает свой класс действий.

</details>

## Типичные ошибки новичков

- ❌ Считать, что достаточно одного флага → ✅ несколько барьеров вместе.
- ❌ Оставлять профили безопасности «по умолчанию» отключёнными из-за мелкой проблемы → ✅ найдите конкретный вызов и разрешите только его.
- ❌ Не ставить лимиты → ✅ память, CPU, процессы.

## Итоги

- Угрозы контейнеру: взлом приложения, выход через ядро, вредоносный образ, исчерпание ресурсов, утечка секретов.
- Защита многоуровневая: не root, `--cap-drop ALL`, `--read-only`, `no-new-privileges`, лимиты.
- seccomp по умолчанию блокирует опасные системные вызовы; отключать его целиком не нужно.
- `--pids-limit` защищает хост от fork-бомбы.
- `--privileged` и лишние `--cap-add` отменяют защиту.

**Дальше:** что делать, когда контейнер всё равно не работает, — в [модуле 14](../14-troubleshooting/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [08 · Оптимизация и безопасность образов](../08-image-optimization-and-security/basics.ru.md)

## Источники

- [Docker security — Docker Docs](https://docs.docker.com/engine/security/)
- [Seccomp security profiles — Docker Docs](https://docs.docker.com/engine/security/seccomp/)
- [no_new_privs — документация ядра Linux](https://docs.kernel.org/userspace-api/no_new_privs.html)
