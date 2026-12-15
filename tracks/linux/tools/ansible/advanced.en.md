---
title: "Ansible: advanced"
lang: en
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

# Ansible: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/examples/)

**Code:** [`examples/02-adhoc-and-precedence.sh`](code/examples/02-adhoc-and-precedence.sh), [`examples/03-loop-and-register.sh`](code/examples/03-loop-and-register.sh), [`examples/04-handlers.sh`](code/examples/04-handlers.sh), [`examples/06-rolling-update.sh`](code/examples/06-rolling-update.sh). The scripts create everything in a temporary folder and clean up after themselves, so paths may differ from the ones in the text; the behavior and output are the same.

## Loops, results, conditions, facts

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

- `loop` repeats a task for every element, the variable is `item`.
- `register` saves the result (`stdout`, `rc`, `changed`).
- `when` is a Jinja expression without `{{ }}`.
- `ansible_facts` are details about the node collected by the `setup` module at the start of a play. If you do not need them, `gather_facts: false` speeds up the run.
- `changed_when: false` marks a check task that changes nothing.

## Variables and precedence

```console
$ # group_vars/all.yml, group_vars/web.yml and host_vars/web2.yml all define `color`
$ ansible-playbook p.yml | grep msg
    "msg": "from-group_vars-web"
    "msg": "from-host_vars"
$ ansible-playbook p.yml -e color=from-extra | grep msg
    "msg": "from-extra"
    "msg": "from-extra"
```

A simplified order from weakest to strongest: role `defaults` → `group_vars/all` → the group's `group_vars` → `host_vars` → play `vars` → `set_fact` and `register` → `-e`. Anything passed with `-e` always wins.

## Errors: block, rescue, always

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

By default a host on which a task failed drops out of the rest of the run while the others continue. `failed_when` defines your own failure condition, `ignore_errors: true` skips the failure, `any_errors_fatal: true` stops everyone.

## Roles

A role is a standard structure for reuse:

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

Default values go into `defaults/main.yml` (easy to override), values that should not be changed into `vars/main.yml`.

## Secrets: Ansible Vault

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

Without the password the run stops with `Attempting to decrypt but no vault secrets found`. Do not commit the password file; set `no_log: true` on tasks that print secrets.

## Rolling updates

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

`serial: 1` processes nodes one at a time, `max_fail_percentage: 0` aborts the play on the very first failure — the second node stayed untouched.

## Best practices

- A name for every task and play.
- Modules instead of `shell`; if `shell` is unavoidable, use `creates`, `removes` or `changed_when`.
- Secrets in a vault, environments as separate inventories.
- Check playbooks in CI: `--syntax-check` and `ansible-lint`.
- Pin dependencies in `requirements.yml` (`ansible-galaxy collection install -r requirements.yml`).

## Related materials

- [Expert](expert.en.md)
- [14 · Scheduling tasks](../../modules/14-scheduling-tasks/overview.en.md)
- [Deployment strategies](../../../cicd/modules/11-deployment-strategies/overview.en.md)

## Sources

- [Using variables](https://docs.ansible.com/projects/ansible/latest/playbook_guide/playbooks_variables.html)
- [Error handling](https://docs.ansible.com/projects/ansible/latest/playbook_guide/playbooks_error_handling.html)
- [Roles](https://docs.ansible.com/projects/ansible/latest/playbook_guide/playbooks_reuse_roles.html)
- [Ansible Vault](https://docs.ansible.com/projects/ansible/latest/vault_guide/index.html)
- [Controlling playbook execution](https://docs.ansible.com/projects/ansible/latest/playbook_guide/playbooks_strategies.html)
