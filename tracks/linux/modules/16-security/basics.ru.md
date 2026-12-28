---
title: "Безопасность: базовая теория"
lang: ru
track: linux
kind: module
doc: basics
slug: 16-security
part: 3
tags: [security, hardening, sudo, apparmor, selinux, fail2ban]
versions: "Ubuntu 26.04, sudo, fail2ban"
status: draft
updated: 2026-12-28
---

# Безопасность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Команды выполнялись от root в одноразовом контейнере Ubuntu 26.04. Не меняйте настройки входа на удалённом сервере, не держа открытой вторую сессию.

## О чём этот модуль

Сервер, доступный по сети, проверяют на прочность постоянно, и большинство взломов используют не хитрые уязвимости, а небрежности: файл с паролем, читаемый всеми, лишний открытый порт, забытая учётная запись. Модуль учит базовой гигиене: наименьшим привилегиям, аккуратному `sudo`, защите SSH и аудиту типичных небрежностей. Он опирается на [права доступа](../04-files-and-permissions/basics.ru.md), [пользователей](../08-users-and-groups/basics.ru.md), [сеть](../10-networking/basics.ru.md) и [SSH](../12-ssh/basics.ru.md).

К концу модуля читатель умеет:

- выдавать пользователям и службам минимум необходимых прав;
- ограничивать `sudo` конкретными командами;
- запрещать вход под root и по паролю в SSH;
- проверять систему на небрежные права, лишние SUID-файлы, лишних суперпользователей и открытые порты.

## Наименьшие привилегии

```console
$ useradd -m -s /bin/bash deploy
$ id deploy
uid=1001(deploy) gid=1001(deploy) groups=1001(deploy)
$ passwd -S deploy | awk '{print $1, $2}'
deploy L
$ su deploy -c 'cat /etc/shadow' ; echo "exit=$?"
cat: /etc/shadow: Permission denied
exit=1
```

Новый пользователь без пароля (`L` — заблокирован) и без доступа к чужим секретам. Для сервисов создавайте отдельных системных пользователей без оболочки.

## sudo

Правило разрешает ровно одну команду с конкретным аргументом:

```console
$ echo 'deploy ALL=(root) NOPASSWD: /usr/bin/ls /root' > /etc/sudoers.d/deploy
$ chmod 440 /etc/sudoers.d/deploy
$ visudo -cf /etc/sudoers.d/deploy
/etc/sudoers.d/deploy: parsed OK
$ su deploy -c 'sudo -n /usr/bin/ls /root && echo allowed'
allowed
$ su deploy -c 'sudo -n /usr/bin/cat /etc/shadow' 2>&1 | tail -1
sudo: I'm sorry deploy. I'm afraid I can't do that
$ sudo -l -U deploy | tail -2
User deploy may run the following commands on c6761c18b661:
    (root) NOPASSWD: /usr/bin/ls /root
```

Синтаксис: `кто где=(от_кого) что`. Файл проверяется до установки:

```console
$ echo 'deploy ALL=(root NOPASSWD ALL' > /tmp/bad
$ visudo -cf /tmp/bad 2>&1 | head -1
/tmp/bad:1:18: syntax error: expecting ')' but found 'N'
```

Ошибка в sudoers может лишить вас `sudo`, поэтому только `visudo`.

В Ubuntu 26.04 команда `sudo` по умолчанию — это `sudo-rs` (переписанная на Rust реализация; здесь версия 0.2.13), отсюда необычный текст отказа. Часть редких возможностей классического sudo в ней может отсутствовать.

## SSH и порты

Запретить root и пароли; `sshd -T` показывает действующие значения:

```console
$ mkdir -p /run/sshd && ssh-keygen -A > /dev/null
$ printf '%s\n' 'PermitRootLogin no' 'PasswordAuthentication no' 'X11Forwarding no' > /etc/ssh/sshd_config.d/10-hardening.conf
$ sshd -t && echo config-ok
config-ok
$ sshd -T | grep -E '^(permitrootlogin|passwordauthentication|x11forwarding|maxauthtries)'
maxauthtries 6
permitrootlogin no
passwordauthentication no
x11forwarding no
```

Проверьте, что реально слушает сеть: `ss -tulnp`. Всё лишнее отключите, остальное закройте файрволом (`ufw`, `nftables`).

## Аналогия: ключи от здания

Безопасность сервера похожа на связку ключей в офисе. Сотруднику выдают ключ только от его кабинета (наименьшие привилегии), а не мастер-ключ. Мастер-ключ в сейфе, и им пользуются по записи в журнале (`sudo`). Входную дверь запирают на замок, который нельзя подобрать перебором (ключи SSH вместо паролей), и не оставляют боковых дверей открытыми (лишние порты). Раз в месяц комендант обходит здание и проверяет, нет ли незапертых кабинетов и лишних ключей. Этот обход и есть аудит.

```mermaid
flowchart LR
    A["аудит"] --> B["права файлов"]
    A --> C["SUID"]
    A --> D["UID 0"]
    A --> E["порты"]
    B & C & D & E --> F["исправление"]
    F --> G["повторная проверка"]
```

## Сценарий: аудит неряшливого сервера

На учебном сервере (одноразовый контейнер Ubuntu 26.04 с `iproute2` и `netcat-openbsd`) намеренно допущены четыре небрежности: файл `/srv/shop/.env` с паролем доступен на запись всем (`666`); копия `cp` получила бит SUID; кроме `root`, есть второй пользователь с UID 0 (`toor`); служба слушает порт 9999 на всех интерфейсах. Сначала проверяется, что видит обычный пользователь `intern`, затем выполняется аудит, затем исправления:

```bash
apt-get update -qq >/dev/null 2>&1; apt-get install -y -qq iproute2 netcat-openbsd >/dev/null 2>&1
mkdir -p /srv/shop; cd /srv/shop
# a deliberately sloppy server
echo 'DB_PASSWORD=secret' > /srv/shop/.env; chmod 666 /srv/shop/.env
useradd -m -s /bin/bash intern
cp /bin/cp /usr/local/bin/mycp; chmod u+s /usr/local/bin/mycp
echo 'toor:x:0:0::/root:/bin/bash' >> /etc/passwd
(nc -l -p 9999 -k > /dev/null &) ; sleep 1

echo "=== before: what an ordinary user can read"; su intern -c 'cat /srv/shop/.env'
echo "=== audit"
echo "--- world-writable files in /srv"
find /srv -type f -perm -o+w -printf '%m %p\n'
echo "--- SUID files outside the standard set"
find / -xdev -type f -perm -4000 2>/dev/null | grep -v -E '^/(usr/bin|bin|usr/lib|usr/sbin)/' 
echo "--- accounts with UID 0"
awk -F: '$3==0 {print $1}' /etc/passwd
echo "--- listeners on all interfaces"
ss -ltnH | awk '{print $4}' | grep -E '^(0\.0\.0\.0|\*|\[::\]):' 

echo "=== fix"
chmod 600 /srv/shop/.env; stat -c '%a %U %n' /srv/shop/.env
chmod u-s /usr/local/bin/mycp; find /usr/local/bin -perm -4000 | wc -l
sed -i '/^toor:/d' /etc/passwd; awk -F: '$3==0 {print $1}' /etc/passwd
su intern -c 'cat /srv/shop/.env' 2>&1; echo "exit=$?"
```

```text
=== before: what an ordinary user can read
DB_PASSWORD=secret
=== audit
--- world-writable files in /srv
666 /srv/shop/.env
--- SUID files outside the standard set
/usr/local/bin/mycp
--- accounts with UID 0
root
toor
--- listeners on all interfaces
0.0.0.0:9999
=== fix
600 root /srv/shop/.env
0
root
cat: /srv/shop/.env: Permission denied
exit=1
```

### Разбор

- Обычный пользователь `intern` прочитал `.env` и увидел пароль: права `666` разрешают чтение и запись всем. Секреты должны быть доступны только владельцу и службе, `600` или `640`.
- `find /srv -type f -perm -o+w` ищет файлы, доступные на запись «прочим» (`-o+w`), и показывает `666 /srv/shop/.env`. Любой локальный пользователь мог бы не только прочитать, но и подменить файл.
- Файлы с битом SUID выполняются с правами владельца, то есть root. Поиск `-perm -4000` вне стандартных каталогов нашёл `/usr/local/bin/mycp`: SUID-копия `cp` позволяет любому пользователю читать и перезаписывать файлы от имени root. Любой неожиданный SUID-файл — повод для тревоги.
- Учётная запись с UID 0 равна root независимо от имени: `awk -F: '$3==0'` нашёл вторую, `toor`. Такая запись — классическая «чёрная дверь».
- `ss -ltnH` показывает слушающие сокеты; адрес `0.0.0.0:9999` означает доступность с любого интерфейса, в отличие от `127.0.0.1` ([сеть](../10-networking/basics.ru.md)). Ненужную службу отключают или привязывают к loopback, остальное закрывают файрволом.
- После исправлений (`chmod 600`, `chmod u-s`, удаление `toor`) файл читает только владелец: `intern` получает `Permission denied`, SUID-файлов вне стандартных каталогов нет, UID 0 только у `root`.

## Три слоя защиты

Безопасность строится слоями, чтобы ошибка в одном не открывала всё. Первый слой — идентификация: кто входит (ключи SSH, отсутствие общих учётных записей, блокировка неиспользуемых пользователей). Второй — авторизация: что разрешено вошедшему (права файлов, `sudo`, группы). Третий — ограничение последствий: если служба всё же взломана, она работает без root, видит только свои файлы и слушает только нужный порт. Аудит из сценария проверяет все три слоя: `toor` и `.env` относятся к первым двум, SUID и открытый порт — к третьему.

Обновления закрывают известные уязвимости и потому важнее любой настройки: пакеты безопасности ставятся регулярно, лучше автоматически ([пакеты](../07-packages/basics.ru.md)). Файрвол по умолчанию запрещает входящие соединения и разрешает только нужные порты. Журналы входов (`/var/log/auth.log` или `journalctl -u ssh`) показывают попытки подбора пароля; если вход по паролю выключен, такие попытки безвредны, но по ним видно, что сервер уже сканируют.

## Где хранить секреты

Пароли и ключи не кладут в репозиторий, в образ контейнера и в файлы с открытыми правами. Минимум: файл `.env` вне репозитория с правами `600`, владелец — пользователь службы; лучше — менеджер секретов или переменные, которые передаёт оркестратор. Файл с секретом попадает в резервные копии и логи, поэтому права проверяют и у копий. Если секрет всё же был доступен посторонним, его считают скомпрометированным и меняют, а не только закрывают права: прежнее значение могли прочитать. В сценарии пароль из `.env` читал обычный пользователь, значит, после исправления прав его следовало бы ещё и заменить.

## Порядок безопасных изменений

Изменения защиты, которые могут отрезать доступ, делают в таком порядке: открыть вторую сессию, внести правку, проверить конфигурацию (`sshd -t`, `visudo -cf`), применить, проверить вход новой сессией и только потом закрыть старую. Так ошибка в `sshd_config` или `sudoers` не превращается в потерю сервера. Каждое изменение записывают: что, зачем и как откатить.

## Когда что использовать

| Задача | Решение | Почему |
|---|---|---|
| служба должна работать без прав root | отдельный системный пользователь | ограничивает ущерб при взломе |
| администратору нужна одна команда от root | правило в `/etc/sudoers.d/` через `visudo` | минимум прав и журнал |
| защитить удалённый вход | ключи, `PermitRootLogin no`, `PasswordAuthentication no` | нет перебора паролей |
| закрыть лишние порты | отключить службу, привязать к loopback, файрвол | меньше поверхность атаки |
| найти небрежности | аудит `find`, `awk`, `ss` | быстро и без установки |
| ограничить процесс сильнее прав | AppArmor, capabilities, seccomp | ([продвинутая теория](advanced.ru.md)) |

Сравнение: ручной аудит годится для небольшого сервера и для понимания механики. Для парка машин берут автоматические сканеры и политики (например, CIS Benchmarks) и управление конфигурацией, чтобы небрежность не появлялась заново. В контейнерах те же идеи выражают `securityContext` и [Pod Security](../../../kubernetes/modules/17-security/basics.ru.md) в Kubernetes.

## Попробуйте сами

1. Чем опасен SUID-файл `cp` в `/usr/local/bin`?
2. Почему пользователь `toor` с UID 0 так же опасен, как `root`?
3. Что показывает адрес `127.0.0.1:9999` вместо `0.0.0.0:9999` в `ss`?

<details>
<summary>Ответы</summary>

1. Бит SUID заставляет программу работать с правами владельца файла, то есть root. Копирующая программа с таким битом читает и перезаписывает любые файлы системы от имени root для любого пользователя.
2. Ядро проверяет числовой UID, а не имя. Любой вход под `toor` даёт те же права, что и под `root`.
3. Служба слушает только петлевой интерфейс: подключиться к ней можно с самого сервера, но не по сети ([сеть](../10-networking/basics.ru.md)).

</details>

## Итоги

- Принцип наименьших привилегий: у каждого пользователя и службы только нужные права, у служб отдельные системные пользователи.
- `sudo` ограничивают конкретными командами в `/etc/sudoers.d/`, а файлы правят только через `visudo`.
- SSH защищают отказом от входа под root и по паролю (`sshd -T` показывает действующие значения).
- Аудит небрежностей: файлы с правами для всех, лишние SUID, лишние UID 0, слушающие на всех интерфейсах порты.
- Исправление и повторная проверка замыкают цикл; автоматизация нужна, когда машин много.

**Дальше:** права и порты ограничивают процесс снаружи, а изоляцию изнутри создают ядро и контейнеры. [Модуль 17](../17-namespaces-and-cgroups/basics.ru.md) показывает namespaces и cgroups.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [04 · Файлы и права](../../modules/04-files-and-permissions/overview.ru.md)
- [08 · Пользователи и группы](../../modules/08-users-and-groups/overview.ru.md)
- [12 · SSH](../../modules/12-ssh/overview.ru.md)
- [10 · Сеть](../../modules/10-networking/overview.ru.md)

## Источники

- [sudoers manual](https://www.sudo.ws/docs/man/sudoers.man/)
- [sshd_config(5)](https://man.openbsd.org/sshd_config)
- [capabilities(7)](https://man7.org/linux/man-pages/man7/capabilities.7.html)
- [AppArmor in Ubuntu Server](https://documentation.ubuntu.com/server/how-to/security/apparmor/)
- [SELinux notebook](https://github.com/SELinuxProject/selinux-notebook)
- [fail2ban](https://github.com/fail2ban/fail2ban)
