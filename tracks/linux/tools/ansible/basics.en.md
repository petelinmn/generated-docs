---
title: "Ansible: basics"
lang: en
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

# Ansible: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/examples/)

**Code:** [`examples/01-idempotency.sh`](code/examples/01-idempotency.sh), [`examples/02-adhoc-and-precedence.sh`](code/examples/02-adhoc-and-precedence.sh). The scripts create everything in a temporary folder and clean up after themselves, so paths may differ from the ones in the text; the behavior and output are the same.

The examples were run with ansible-core 2.20.1: an Ubuntu 26.04 control container and two nodes `web1` and `web2` with an SSH server and Python.

## How it works

```mermaid
flowchart LR
    C[control machine: playbook, inventory] -- SSH --> N1[web1: Python]
    C -- SSH --> N2[web2: Python]
```

For every task Ansible copies a small module program to the node, runs it and gets a JSON result back. Installation: `apt install ansible` or `pipx install --include-deps ansible`. The `ansible-core` package holds the engine and basic modules, the `ansible` package adds a set of collections on top.

## Inventory

`inventory.ini`:

```ini
[web]
web1
web2

[web:vars]
http_port=8080
```

Check connectivity and see how Ansible reads the hosts:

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

This `ping` is not ICMP: the module checks that it can log in over SSH and run Python. Project settings go into an `ansible.cfg` next to it:

```ini
[defaults]
inventory = inventory.ini
interpreter_python = auto_silent
```

## Ad-hoc commands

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

A **play** binds a group of hosts to a list of **tasks**. Every task calls one module. A name like `ansible.builtin.file` is fully qualified (FQCN): collection and module.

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

The second run:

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

Nothing changed and the handler did not run. This is idempotency.

## Look before changing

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

## Common mistakes

- ❌ `shell` with `mkdir`, `apt-get`, `useradd` → ✅ the `file`, `apt`, `user` modules: they are idempotent and support `--check`.
- ❌ Tabs or broken indentation in YAML.
- ❌ No `become: true` where root rights are needed.

## Related materials

- [Advanced](advanced.en.md)
- [12 · SSH](../../modules/12-ssh/overview.en.md)
- [08 · Users and groups](../../modules/08-users-and-groups/overview.en.md)

## Sources

- [Getting started](https://docs.ansible.com/projects/ansible/latest/getting_started/index.html)
- [Intro to inventory](https://docs.ansible.com/projects/ansible/latest/inventory_guide/intro_inventory.html)
- [Intro to playbooks](https://docs.ansible.com/projects/ansible/latest/playbook_guide/playbooks_intro.html)
- [ansible.builtin collection](https://docs.ansible.com/projects/ansible/latest/collections/ansible/builtin/index.html)
