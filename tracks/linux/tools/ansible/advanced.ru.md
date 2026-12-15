---
title: "Ansible: продвинутая теория"
lang: ru
track: linux
kind: library
doc: advanced
slug: ansible
part: 2
tags: [ansible, configuration-management, idempotency, ssh, automation, yaml]
versions: "ansible-core 2.20.1 (Ubuntu 26.04)"
status: draft
updated: 2026-12-14
---

# Ansible: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/examples/)

**Код:** [`examples/02-adhoc-and-precedence.sh`](code/examples/02-adhoc-and-precedence.sh), [`examples/03-loop-and-register.sh`](code/examples/03-loop-and-register.sh), [`examples/04-handlers.sh`](code/examples/04-handlers.sh), [`examples/06-rolling-update.sh`](code/examples/06-rolling-update.sh). Скрипты создают всё во временной папке и убирают за собой, поэтому пути в них могут отличаться от путей в тексте; поведение и вывод те же.

## Циклы, результаты, условия, факты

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

- `loop` повторяет задачу для каждого элемента, переменная — `item`.
- `register` сохраняет результат (`stdout`, `rc`, `changed`).
- `when` — выражение Jinja без `{{ }}`.
- `ansible_facts` — сведения об узле, собранные модулем `setup` в начале play. Если они не нужны, `gather_facts: false` ускоряет запуск.
- `changed_when: false` помечает задачу-проверку, которая ничего не меняет.

## Переменные и приоритет

```console
$ # group_vars/all.yml, group_vars/web.yml and host_vars/web2.yml all define `color`
$ ansible-playbook p.yml | grep msg
    "msg": "from-group_vars-web"
    "msg": "from-host_vars"
$ ansible-playbook p.yml -e color=from-extra | grep msg
    "msg": "from-extra"
    "msg": "from-extra"
```

Упрощённый порядок от слабого к сильному: `defaults` роли → `group_vars/all` → `group_vars` группы → `host_vars` → `vars` play → `set_fact` и `register` → `-e`. Всё, что передано через `-e`, выигрывает всегда.

## Ошибки: block, rescue, always

```yaml
- block:
    - name: Risky step
      ansible.builtin.command: /opt/app/migrate
  rescue:
    - name: Roll back
      ansible.builtin.command: /opt/app/rollback
  always:
    - ansible.builtin.debug:
        msg: finished
```

По умолчанию хост, на котором задача упала, выбывает из оставшейся части прогона, остальные продолжают. `failed_when` задаёт своё условие ошибки, `ignore_errors: true` пропускает её, `any_errors_fatal: true` останавливает всех.

## Роли

Роль — стандартная структура для повторного использования:

```console
$ ansible-galaxy role init roles/motd
- Role roles/motd was created successfully
$ ls roles/motd
README.md
defaults
files
handlers
meta
tasks
templates
tests
vars
```

`roles/motd/tasks/main.yml`:

```yaml
- name: Write motd
  ansible.builtin.copy:
    content: "{{ motd_text }}\n"
    dest: /etc/motd
    mode: "0644"
```

```yaml
- hosts: web
  gather_facts: false
  roles:
    - role: motd
```

Значения по умолчанию кладут в `defaults/main.yml` (их легко переопределить), в `vars/main.yml` — то, что менять не должны.

## Секреты: Ansible Vault

```console
$ ansible-vault encrypt --vault-password-file .vault_pass secret.yml
$ head -n 2 secret.yml
$ANSIBLE_VAULT;1.1;AES256
32363439366665363833626265353461633132313061393335323238303164623630306637366262
$ ansible-vault view --vault-password-file .vault_pass secret.yml
db_password: s3cret
$ ansible-playbook v.yml --vault-password-file .vault_pass | grep msg
    "msg": "length 6"
```

Без пароля запуск останавливается с `Attempting to decrypt but no vault secrets found`. Файл с паролем не коммитят; у задач, выводящих секреты, ставят `no_log: true`.

## Поэтапная выкатка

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

`serial: 1` обрабатывает узлы по одному, `max_fail_percentage: 0` прерывает play при первой же ошибке — второй узел остался нетронутым.

## Лучшие практики

- Имя у каждой задачи и play.
- Модули вместо `shell`; если без `shell` никак — `creates`, `removes` или `changed_when`.
- Секреты в vault, окружения — отдельными inventory.
- Проверяйте playbook в CI: `--syntax-check` и `ansible-lint`.
- Зависимости фиксируйте в `requirements.yml` (`ansible-galaxy collection install -r requirements.yml`).

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [14 · Планирование задач](../../modules/14-scheduling-tasks/overview.ru.md)
- [Стратегии развёртывания](../../../cicd/modules/11-deployment-strategies/overview.ru.md)

## Источники

- [Using variables](https://docs.ansible.com/projects/ansible/latest/playbook_guide/playbooks_variables.html)
- [Error handling](https://docs.ansible.com/projects/ansible/latest/playbook_guide/playbooks_error_handling.html)
- [Roles](https://docs.ansible.com/projects/ansible/latest/playbook_guide/playbooks_reuse_roles.html)
- [Ansible Vault](https://docs.ansible.com/projects/ansible/latest/vault_guide/index.html)
- [Controlling playbook execution](https://docs.ansible.com/projects/ansible/latest/playbook_guide/playbooks_strategies.html)
