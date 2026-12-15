---
title: "Усиление хоста Linux: базовая теория"
lang: ru
track: infrastructure-security
kind: module
doc: basics
slug: 02-host-hardening
part: 1
tags: [hardening, linux, ssh, sshd, auditd, sysctl, cis-benchmark, file-permissions, unattended-upgrades, sudo]
versions: "Ubuntu 24.04 (WSL2, kernel 6.6), OpenSSH 10.3, Python 3.14"
status: draft
updated: 2026-12-15
---

# Усиление хоста Linux: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Linux](../../../linux/overview.ru.md), [основы безопасности инфраструктуры](../01-fundamentals/basics.ru.md) · **Время:** ~2 ч

Команды ниже запущены в Ubuntu 24.04 (WSL2, ядро 6.6) без прав root; проверен их фактический вывод.

## Права на файлы и ключи

Маска `umask` задаёт права новых файлов. Закрытые ключи и секреты должны быть доступны только владельцу.

```bash
umask 022; touch plain; (umask 077; touch private)
stat -c '%a %n' plain private
mkdir -p .ssh && chmod 700 .ssh && ssh-keygen -q -t ed25519 -N '' -C 'demo' -f .ssh/id_ed25519
stat -c '%a %n' .ssh .ssh/id_ed25519 .ssh/id_ed25519.pub
```

```text
644 plain
600 private
700 .ssh
600 .ssh/id_ed25519
644 .ssh/id_ed25519.pub
```

`umask 077` даёт `600` для файла; закрытый ключ SSH — `600`, каталог `.ssh` — `700`. Если права на закрытый ключ шире, клиент SSH отказывается его использовать.

## SSH: только ключи

Ключ Ed25519 создаётся без пароля только для примера; в реальной жизни закрытый ключ защищают паролем или держат на аппаратном токене. Отпечаток (fingerprint) проверяют при первом подключении.

```text
256 demo (ED25519)
```

Рекомендуемые параметры `sshd_config`: вход root запрещён, пароли отключены, лимит попыток, список разрешённых пользователей. Параметры проверяются скриптом. Проверено запуском (Python 3.14): правило «первое значение побеждает» и поиск отклонений.

```python
def parse(text):
    cfg = {}
    for line in text.splitlines():
        line = line.split("#", 1)[0].strip()
        if not line: continue
        key, _, val = line.partition(" ")
        cfg.setdefault(key.lower(), val.strip())            # sshd uses the FIRST value it sees
    return cfg

def audit(text):
    cfg, problems = parse(text), []
    for k, (want, why) in RULES.items():
        got = cfg.get(k)
        if got is None: problems.append(f"{k}: not set (depends on the default) - {why}")
        elif k == "maxauthtries":
            if int(got) > int(want): problems.append(f"{k}: {got} > {want} - {why}")
        elif got.lower() != want: problems.append(f"{k}: {got} (want {want}) - {why}")
    return problems
```

```text
weak:
  permitrootlogin: yes (want no) - no direct root login
  passwordauthentication: yes (want no) - keys only
  pubkeyauthentication: not set (depends on the default) - key authentication on
  maxauthtries: 6 > 3 - limit guesses per connection
  x11forwarding: yes (want no) - no needless forwarding
  permitemptypasswords: not set (depends on the default) - no empty passwords
strong: no findings
first value wins: yes
```

Показано: в «слабой» конфигурации `PermitRootLogin yes` стоит раньше `no` и побеждает (sshd берёт первое полученное значение); в «сильной» отклонений нет.

## Параметры ядра

Некоторые защиты включаются через `sysctl`. Проверено чтением значений:

```bash
for k in kernel.randomize_va_space kernel.kptr_restrict kernel.dmesg_restrict net.ipv4.tcp_syncookies fs.protected_symlinks; do printf '%s = ' "$k"; sysctl -n "$k"; done
```

```text
kernel.randomize_va_space = 2
kernel.kptr_restrict = 1
kernel.dmesg_restrict = 0
net.ipv4.tcp_syncookies = 1
fs.protected_symlinks = 1
```

- `kernel.randomize_va_space = 2` — полный ASLR (случайное размещение адресов);
- `kernel.kptr_restrict = 1` — адреса ядра скрыты от обычных пользователей;
- `kernel.dmesg_restrict = 0` — журнал ядра доступен всем: ужесточают до `1`;
- `net.ipv4.tcp_syncookies = 1` — защита от SYN-флуда;
- `fs.protected_symlinks = 1` — защита от атак через символические ссылки в общих каталогах.

## Программы с setuid

Бит setuid запускает программу с правами владельца (обычно root): это повышение привилегий по замыслу, поэтому их перечень нужно знать и сокращать.

```bash
find /usr/bin /bin -xdev -perm -4000 -type f | sort | head -5
```

```text
/usr/bin/chfn
/usr/bin/chsh
/usr/bin/fusermount3
/usr/bin/gpasswd
/usr/bin/mount
```

## Обновления, `auditd`, брандмауэр

- **Обновления.** Автоматическая установка исправлений безопасности (в Ubuntu — `unattended-upgrades`) и плановые перезагрузки для обновления ядра.
- **`auditd`.** Подсистема аудита ядра записывает выбранные события (изменение файлов, вызовы `sudo`, изменение времени).
- **Брандмауэр.** По умолчанию запрещено всё входящее, открыты только нужные порты ([сетевая безопасность](../03-network-security/basics.ru.md)).

> ⚠️ Проверить: команды `auditctl`, `unattended-upgrades`, `ufw`/`nftables` и разбор `sshd -T` не запускались: в тестовой среде (WSL2 без прав root) нет `sshd`, `auditd` и межсетевого экрана. Формат правил `auditd` и параметры sshd сверьте с `man auditctl` и `man sshd_config`.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- [OpenSSH: sshd_config(5)](https://man.openbsd.org/sshd_config)
- [CIS Benchmarks](https://www.cisecurity.org/cis-benchmarks)
- [Ubuntu Server: Automatic updates](https://documentation.ubuntu.com/server/how-to/software/automatic-updates/)
- [Linux kernel: sysctl documentation](https://docs.kernel.org/admin-guide/sysctl/index.html)
- [auditctl(8)](https://man7.org/linux/man-pages/man8/auditctl.8.html)
