---
title: "Защита и безопасность ОС: базовая теория"
lang: ru
track: operating-systems
kind: module
doc: basics
slug: 11-security
part: 3
tags: [computer-science, operating-systems, access-control, least-privilege, sandbox, memory-protection]
versions: "Python 3.15"
status: draft
updated: 2026-12-24
---

# Защита и безопасность ОС: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [системные вызовы](../01-os-structure/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Ядро из [модуля 01](../01-os-structure/basics.ru.md) отделяет программы друг от друга, а контейнеры из [модуля 10](../10-virtualization/basics.ru.md) — целые системы. Остаётся вопрос, кому и что разрешено внутри одной системы. К концу модуля читатель умеет:

- читать права Unix и объяснять, какой класс пользователей применяется;
- строить проверку прав по ролям с запретом по умолчанию;
- не смешивать данные и команды и сбрасывать привилегии.

## Модель: пропуск с уровнями доступа

**Безопасность ОС** строится на вопросах: *кто* (идентификатор пользователя, UID), *что* хочет сделать (читать, писать, выполнять) и *разрешено ли*. В Unix у каждого файла есть владелец, группа и три набора прав — для владельца, группы и остальных; применяется **только один** подходящий класс: владелец, даже имея меньше прав, чем остальные, не получает их. Аналогия — пропуск: сначала определяют, кто вы, затем по таблице допусков — что можно. Модель **ролей** (role-based access control, RBAC) выдаёт права не людям, а ролям. Принцип **наименьших привилегий**: процесс получает ровно столько, сколько нужно, и по умолчанию всё запрещено. Привилегированный процесс (`root`, UID 0) обходит проверки, поэтому после старта права **сбрасывают**.

```mermaid
flowchart LR
  P["process: uid, gids"] --> K["kernel permission check"]
  F["file: owner, group, mode"] --> K
  K -->|"allow"| A["access"]
  K -->|"deny: EACCES"| D["error"]
```

## Подготовка

Сценарий запускается в контейнере Linux от `root`: `docker run --rm -v "$PWD:/w" -w /w python:3.13-slim python app.py`. Остальные примеры выполняются обычным Python.

## Зачем это нужно

Ошибка в одной программе не должна открывать всю машину.

## Права файлов Unix

Три класса — владелец, группа, остальные — и три права: чтение, запись, исполнение. Применяется только один класс.

```python
import stat

def allowed(mode, file_uid, file_gid, uid, gids, want):
    if uid == file_uid:
        bits = mode >> 6            # owner class only, even if others have more
    elif file_gid in gids:
        bits = mode >> 3
    else:
        bits = mode
    return bool(bits & {"r": 4, "w": 2, "x": 1}[want])

print(stat.filemode(0o100640))
print(allowed(0o640, 1000, 50, 1000, [], "w"), allowed(0o640, 1000, 50, 2000, [50], "r"),
      allowed(0o640, 1000, 50, 3000, [], "r"))
```

```text
-rw-r-----
True True False
```

## Роли

```python
roles = {"viewer": {"read"}, "editor": {"read", "write"}, "admin": {"read", "write", "delete"}}
users = {"ann": ["editor"], "bob": ["viewer"]}

def can(user, action):
    return any(action in roles[r] for r in users.get(user, []))      # default deny

print(can("ann", "write"), can("bob", "write"), can("eve", "read"))
```

```text
True False False
```

## Не смешивать данные и команды

```python
import subprocess, sys

user_input = "report.txt && echo INJECTED"
code = "import sys; print(len(sys.argv[1:]), sys.argv[1])"

safe = subprocess.run([sys.executable, "-c", code, user_input], capture_output=True, text=True)
print(safe.stdout.strip())          # one argument, nothing is interpreted

unsafe = subprocess.run(f"echo {user_input}", shell=True, capture_output=True, text=True)
print("INJECTED" in unsafe.stdout.split())
```

```text
1 report.txt && echo INJECTED
True
```

## Ошибки новичка

- ❌ `chmod 777` → ✅ выдать нужные права нужной группе.
- ❌ `shell=True` с вводом пользователя → ✅ список аргументов.
- ❌ Разрешать всё, что не запрещено → ✅ наоборот.

## Сценарий: права доступа и сброс привилегий

Процесс запущен от `root` внутри контейнера. Он создаёт файл, ограничивает права и порождает потомка, который отказывается от привилегий и становится пользователем `nobody`. Потомок пытается прочитать файл и вернуть себе root.

`app.py`:

```python
import os
import stat

SECRET = "/tmp/secret.txt"
fd = os.open(SECRET, os.O_CREAT | os.O_WRONLY, 0o666)    # requested mode: rw for everybody
os.close(fd)
print("created with umask 022 ->", stat.filemode(os.stat(SECRET).st_mode))
os.umask(0o077)
os.chmod(SECRET, 0o600)
with open(SECRET, "w") as f:
    f.write("top secret")
print("after chmod 600       ->", stat.filemode(os.stat(SECRET).st_mode), "| owner uid:", os.stat(SECRET).st_uid)
print("running as uid:", os.getuid(), flush=True)

pid = os.fork()
if pid == 0:
    os.setgid(65534)
    os.setuid(65534)                       # drop privileges: become the user "nobody"
    print("child uid after drop:", os.getuid(), flush=True)
    try:
        open(SECRET).read()
    except PermissionError as e:
        print("child cannot read the file:", e.errno, e.strerror, flush=True)
    try:
        os.setuid(0)                       # an unprivileged process cannot get root back
    except PermissionError as e:
        print("child cannot return to root:", e.errno, e.strerror, flush=True)
    os._exit(0)
os.waitpid(pid, 0)
print("parent (root) reads:", open(SECRET).read())
```

```text
created with umask 022 -> -rw-r--r--
after chmod 600       -> -rw------- | owner uid: 0
running as uid: 0
child uid after drop: 65534
child cannot read the file: 13 Permission denied
child cannot return to root: 1 Operation not permitted
parent (root) reads: top secret
```

### Разбор

- Файл создан запросом режима `666`, но получил `rw-r--r--`: из запрошенных прав маска создания `umask` (022) вычла права записи для группы и остальных. После `chmod 600` права `rw-------`, владелец — пользователь с номером 0 (root).
- Потомок после `setuid(65534)` стал `nobody` и получил отказ `EACCES` (13) при чтении файла: он не владелец, а у «остальных» прав нет. Порядок важен: сначала `setgid`, потом `setuid`, иначе после смены пользователя менять группу уже не будет права.
- Вернуть root вызовом `setuid(0)` нельзя: `EPERM` (1). Сброс привилегий односторонний; поэтому сервер открывает привилегированный порт или читает ключи от `root`, а затем понижает права и обрабатывает запросы от обычного пользователя.
- Родитель, оставшийся `root`, читает файл свободно: права проверяются по идентификатору пользователя процесса.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| файл для одного пользователя | `chmod 600` | `chmod 777` |
| общий файл группы | группа-владелец + `chmod 660` | права всем |
| разные права у людей в приложении | роли с запретом по умолчанию | список разрешённых имён в коде |
| запуск внешней команды | список аргументов без оболочки | `shell=True` со строкой пользователя |
| сервер, которому нужен привилегированный порт | открыть порт, затем сбросить привилегии | работа от `root` постоянно |

Сравнение с аналогами: Классические права Unix просты, но грубы: три класса. ACL и возможности (capabilities) в [Linux](../../../linux/overview.ru.md) уточняют их; в приложениях модель ролей и атрибутов описана в треках [безопасности приложений](../../../application-security/overview.ru.md) и [идентификации](../../../identity/overview.ru.md). Контейнеры ([модуль 10](../10-virtualization/basics.ru.md)) добавляют изоляцию, но процесс внутри часто работает от `root`: запускайте его от обычного пользователя. Инъекции команд подробно — в [безопасности приложений](../../../application-security/overview.ru.md).

## Попробуйте сами

1. Владелец файла с правами `0o640` пытается прочитать его. Какой набор прав применится?
2. Что получит процесс, вызвавший `setuid(0)` после сброса привилегий?
3. Чем безопасный запуск команды отличается от `shell=True`?

<details>
<summary>Ответы</summary>

1. Применяется только набор владельца (`rw-`), набор группы и остальных не учитывается (раздел «Права файлов Unix»).
2. Ошибку `EPERM`: сброс привилегий односторонний (сценарий).
3. Список аргументов передаётся программе как есть, без разбора оболочкой; в строке с `shell=True` символы вроде `&&` выполняются как команды (раздел «Не смешивайте данные и команды»).

</details>

## Итоги

- Права проверяет ядро по UID процесса и режиму файла; применяется один класс.
- `umask` вычитает права из запрошенных при создании файла.
- Роли и запрет по умолчанию — основа прикладной авторизации.
- Сброс привилегий односторонний: понижайте права сразу после привилегированных действий.
- Не смешивайте данные и команды: передавайте аргументы списком.

**Дальше:** на этом базовый курс по операционным системам закончен: следующий шаг — [продвинутая теория](advanced.ru.md) по этим же темам.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Linux](../../../linux/overview.ru.md)

## Источники

- [Linux man-pages: chmod(2)](https://man7.org/linux/man-pages/man2/chmod.2.html)
- [Python: subprocess — Security Considerations](https://docs.python.org/3/library/subprocess.html#security-considerations)
