---
title: "Ansible: базовая теория"
lang: ru
track: linux
kind: library
doc: basics
slug: ansible
part: 2
tags: [ansible, configuration-management, idempotency, ssh, automation, yaml]
versions: "ansible-core 2.20.1 (Ubuntu 26.04)"
status: draft
updated: 2026-12-14
---

# Ansible: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/examples/)

**Код:** [`examples/01-idempotency.sh`](code/examples/01-idempotency.sh), [`examples/02-adhoc-and-precedence.sh`](code/examples/02-adhoc-and-precedence.sh). Скрипты создают всё во временной папке и убирают за собой, поэтому пути в них могут отличаться от путей в тексте; поведение и вывод те же.

Примеры проверены на ansible-core 2.20.1: управляющий контейнер Ubuntu 26.04 и два узла `web1` и `web2` с SSH-сервером и Python.

## Как это работает

```mermaid
flowchart LR
    C[управляющая машина: playbook, inventory] -- SSH --> N1[web1: Python]
    C -- SSH --> N2[web2: Python]
```

Для каждой задачи Ansible копирует на узел небольшую программу-модуль, запускает её и получает результат в JSON. Установка: `apt install ansible` или `pipx install --include-deps ansible`. Пакет `ansible-core` содержит движок и базовые модули, пакет `ansible` добавляет к нему набор коллекций.

## Inventory

`inventory.ini`:

```ini
[web]
web1
web2

[web:vars]
http_port=8080
```

Проверить связь и узнать, как Ansible видит хосты:

```console
$ ansible-inventory --graph
@all:
  |--@ungrouped:
  |--@web:
  |  |--web1
  |  |--web2
$ ansible web -m ansible.builtin.ping
web1 | SUCCESS => {
    "ansible_facts": {
        "discovered_interpreter_python": "/usr/bin/python3.14"
    },
    "changed": false,
    "ping": "pong"
}
...
```

`ping` здесь — не ICMP: модуль проверяет, что можно войти по SSH и запустить Python. Настройки проекта кладут в `ansible.cfg` рядом:

```ini
[defaults]
inventory = inventory.ini
interpreter_python = auto_silent
```

## Ad-hoc команды

```bash
ansible web -a "uname -n"                                   # command module by default
ansible web -m ansible.builtin.apt -a "name=jq state=present" --become
```

## Playbook

`templates/app.conf.j2`:

```jinja
# managed by Ansible
host = {{ inventory_hostname }}
port = {{ http_port }}
```

`site.yml`:

```yaml
- name: Configure web nodes
  hosts: web
  tasks:
    - name: Create app directory
      ansible.builtin.file:
        path: /etc/app
        state: directory
        mode: "0755"

    - name: Render config
      ansible.builtin.template:
        src: app.conf.j2
        dest: /etc/app/app.conf
        mode: "0644"
      notify: Record restart

  handlers:
    - name: Record restart
      ansible.builtin.shell: date +%s >> /var/log/app-restarts
```

**Play** связывает группу хостов со списком **tasks**. Каждая задача вызывает один модуль. Имя вида `ansible.builtin.file` — полное (FQCN): коллекция и модуль.

```console
$ ansible-playbook site.yml

PLAY [Configure web nodes] *****************************************************

TASK [Gathering Facts] *********************************************************
ok: [web1]
ok: [web2]

TASK [Create app directory] ****************************************************
changed: [web2]
changed: [web1]

TASK [Render config] ***********************************************************
changed: [web1]
changed: [web2]

RUNNING HANDLER [Record restart] ***********************************************
changed: [web1]
changed: [web2]

PLAY RECAP *********************************************************************
web1                       : ok=4    changed=3    unreachable=0    failed=0    skipped=0    rescued=0    ignored=0
web2                       : ok=4    changed=3    unreachable=0    failed=0    skipped=0    rescued=0    ignored=0
```

Второй запуск:

```console
$ ansible-playbook site.yml

PLAY [Configure web nodes] *****************************************************

TASK [Gathering Facts] *********************************************************
ok: [web2]
ok: [web1]

TASK [Create app directory] ****************************************************
ok: [web1]
ok: [web2]

TASK [Render config] ***********************************************************
ok: [web2]
ok: [web1]

PLAY RECAP *********************************************************************
web1                       : ok=3    changed=0    unreachable=0    failed=0    skipped=0    rescued=0    ignored=0
web2                       : ok=3    changed=0    unreachable=0    failed=0    skipped=0    rescued=0    ignored=0
```

Ничего не изменилось, и handler не запускался. Это и есть идемпотентность.

## Посмотреть перед изменением

```bash
ansible-playbook site.yml --syntax-check
ansible-playbook site.yml --check --diff     # dry run with a diff
ansible-playbook site.yml --limit web1       # only one host
```

```console
$ ansible-playbook site.yml -e http_port=9090 --diff --limit web1
...
TASK [Render config] ***********************************************************
--- before: /etc/app/app.conf
+++ after: /root/.ansible/tmp/ansible-local-923kb908itd/tmp1gz8di3f/app.conf.j2
@@ -1,3 +1,3 @@
 # managed by Ansible
 host = web1
-port = 8080
+port = 9090

changed: [web1]
...
```

## Типичные ошибки

- ❌ `shell` с `mkdir`, `apt-get`, `useradd` → ✅ модули `file`, `apt`, `user`: они идемпотентны и поддерживают `--check`.
- ❌ Табуляция или сбитые отступы в YAML.
- ❌ Нет `become: true` там, где нужны права root.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [12 · SSH](../../modules/12-ssh/overview.ru.md)
- [08 · Пользователи и группы](../../modules/08-users-and-groups/overview.ru.md)

## Источники

- [Getting started](https://docs.ansible.com/projects/ansible/latest/getting_started/index.html)
- [Intro to inventory](https://docs.ansible.com/projects/ansible/latest/inventory_guide/intro_inventory.html)
- [Intro to playbooks](https://docs.ansible.com/projects/ansible/latest/playbook_guide/playbooks_intro.html)
- [ansible.builtin collection](https://docs.ansible.com/projects/ansible/latest/collections/ansible/builtin/index.html)
