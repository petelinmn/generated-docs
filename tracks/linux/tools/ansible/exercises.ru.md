---
title: "Упражнения: Ansible"
lang: ru
track: linux
kind: library
doc: exercises
slug: ansible
part: 2
tags: [ansible, configuration-management, idempotency, ssh, automation, yaml]
versions: "ansible-core 2.20.1 (Ubuntu 26.04)"
status: draft
updated: 2026-12-14
---

# Упражнения: Ansible

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

> Решения в виде запускаемых скриптов: [`code/solutions/`](code/solutions/). Каждый печатает `OK` для выполненной проверки.

## 1. 🟢 Конфигурация на двух узлах

**Задача:** создайте каталог `/etc/app` и положите в него конфиг из шаблона с именем узла и портом.

**Ожидаемый результат:** первый запуск — `changed`, второй — `changed=0`.

<details><summary>Подсказка</summary>

Модули `file` и `template`, порт — переменная группы.

</details>

<details><summary>Решение</summary>

`inventory.ini`:

```ini
[web]
web1
web2

[web:vars]
http_port=8080
```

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

</details>

## 2. 🟡 Пользователи и отчёт

**Задача:** создайте пользователей `alice` и `bob` и выведите на `web1` число строк конфига и версию дистрибутива.

**Ожидаемый результат:** строка вида `web1: 3 lines, Ubuntu 26.04`.

<details><summary>Подсказка</summary>

`loop`, `register`, `changed_when: false`, `when`.

</details>

<details><summary>Решение</summary>

```yaml
- hosts: web
  vars:
    users: [alice, bob]
  tasks:
    - name: Ensure users
      ansible.builtin.user:
        name: "{{ item }}"
        shell: /bin/bash
      loop: "{{ users }}"

    - name: Check config
      ansible.builtin.command: grep -c . /etc/app/app.conf
      register: lines
      changed_when: false

    - name: Report on the first node
      ansible.builtin.debug:
        msg: "{{ inventory_hostname }}: {{ lines.stdout }} lines, {{ ansible_facts['distribution'] }} {{ ansible_facts['distribution_version'] }}"
      when: inventory_hostname == 'web1'
```

```console
$ ansible-playbook loop.yml
...
ok: [web1] => {
    "msg": "web1: 3 lines, Ubuntu 26.04"
}
skipping: [web2]
...
```

</details>

## 3. 🟡 Handler, который не теряется

**Задача:** измените `hf.yml` так, чтобы перезапуск выполнялся, даже если следующая задача упала.

**Ожидаемый результат:** `applied` выводится до ошибки.

<details><summary>Подсказка</summary>

`meta: flush_handlers`.

</details>

<details><summary>Решение</summary>

```yaml
- hosts: web1
  gather_facts: false
  tasks:
    - ansible.builtin.copy:
        content: "v{{ version }}\n"
        dest: /etc/app/version
        mode: "0644"
      notify: Apply
    - ansible.builtin.meta: flush_handlers
    - ansible.builtin.debug:
        msg: after flush
  handlers:
    - name: Apply
      ansible.builtin.debug:
        msg: applied
```

```console
$ ansible-playbook fl.yml -e version=3 | grep -E "TASK|HANDLER|msg"
TASK [ansible.builtin.copy] ****************************************************
TASK [ansible.builtin.meta] ****************************************************
RUNNING HANDLER [Apply] ********************************************************
    "msg": "applied"
TASK [ansible.builtin.debug] ***************************************************
    "msg": "after flush"
```

</details>

## 4. 🔴 Безопасная выкатка

**Задача:** выкатывайте версию по одному узлу и остановитесь, если проверка не прошла.

**Ожидаемый результат:** при «плохой» версии второй узел не меняется.

<details><summary>Подсказка</summary>

`serial`, `max_fail_percentage`, `failed_when`.

</details>

<details><summary>Решение</summary>

`roll.yml`:

```yaml
- hosts: web
  gather_facts: false
  serial: 1
  max_fail_percentage: 0
  tasks:
    - name: Deploy version
      ansible.builtin.copy:
        content: "{{ version }}\n"
        dest: /etc/app/release
        mode: "0644"

    - name: Verify the node
      ansible.builtin.command: grep -qx {{ version }} /etc/app/release
      changed_when: false
      failed_when: version == 'bad'     # simulate a failed health check
```

```console
$ ansible-playbook roll.yml -e version=bad
...
changed: [web1]
fatal: [web1]: FAILED! => {"changed": false, "cmd": ["grep", ...
...
$ ansible web -a "cat /etc/app/release"
web1 | CHANGED | rc=0 >>
bad
web2 | FAILED | rc=1 >>
cat: /etc/app/release: No such file or directory
```

</details>
