---
title: "Ansible: expert"
lang: en
track: linux
kind: library
doc: expert
slug: ansible
part: 2
tags: [ansible, configuration-management, idempotency, ssh, automation, yaml]
versions: "ansible-core 2.20.1 (Ubuntu 26.04)"
status: draft
updated: 2026-12-14
---

# Ansible: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/examples/)

**Code:** [`examples/04-handlers.sh`](code/examples/04-handlers.sh), [`examples/05-type-gotchas.sh`](code/examples/05-type-gotchas.sh). The scripts create everything in a temporary folder and clean up after themselves, so paths may differ from the ones in the text; the behavior and output are the same.

## Under the hood

A playbook is parsed on the control machine: Jinja, `lookup` and host selection happen there. For every task and host an Ansible fork assembles the module with its arguments, sends it over SSH and runs it with the node's interpreter. `forks` hosts are served in parallel (5 by default). The `linear` strategy (default) waits until all hosts of the batch finish a task before starting the next; `free` lets each host go at its own pace. `pipelining`, SSH `ControlPersist` and disabled fact gathering speed up a run.

## Reference

### Commands

| Command | Purpose |
|---|---|
| `ansible` | one ad-hoc task |
| `ansible-playbook` | run a playbook |
| `ansible-inventory --list`, `--graph` | what Ansible sees |
| `ansible-doc name` | module documentation |
| `ansible-config dump --only-changed` | differences from default settings |
| `ansible-galaxy` | roles and collections |
| `ansible-vault` | encryption |
| `ansible-pull` | a node fetches the playbook from git itself |

### Run options

| Option | Effect |
|---|---|
| `-i` | inventory |
| `-l`, `--limit` | narrow the host list |
| `-t`, `--skip-tags` | tasks by tags |
| `-e` | variables with the highest precedence |
| `-C`, `--check`, `-D`, `--diff` | dry run and differences |
| `-b`, `-K` | escalate privileges and ask for the sudo password |
| `-f` | number of parallel forks |
| `--start-at-task`, `--step`, `--list-tasks` | debugging |
| `-v` … `-vvvv` | verbosity |

### Frequent modules

| Group | Modules of `ansible.builtin` |
|---|---|
| Files | `copy`, `template`, `file`, `lineinfile`, `blockinfile`, `unarchive`, `get_url` |
| Packages and services | `apt`, `dnf`, `package`, `service`, `systemd_service`, `cron` |
| Users | `user`, `group` |
| Commands | `command`, `shell`, `script`, `raw` |
| Control | `debug`, `assert`, `set_fact`, `include_tasks`, `import_tasks`, `meta`, `wait_for` |

### Task and play keywords

| Keyword | Meaning |
|---|---|
| `become`, `become_user` | on whose behalf to run |
| `delegate_to`, `run_once` | run on another host, once |
| `serial`, `max_fail_percentage` | batches and failure threshold |
| `until`, `retries`, `delay` | repeat until success |
| `async`, `poll` | long tasks in the background |
| `no_log` | do not print values |
| `tags: [never]`, `tags: [always]` | only on request; always |

`import_*` is processed when the playbook is parsed, `include_*` at run time: that is why `include_tasks` works with a loop and its inner tasks are not visible in `--list-tasks`.

## Gotchas

### command does not start a shell

```console
$ ansible web1 -a "echo hi > /tmp/x"
web1 | CHANGED | rc=0 >>
hi > /tmp/x
$ ansible web1 -m shell -a "echo hi > /tmp/x"
web1 | CHANGED | rc=0 >>
```

`command` passed `>` to `echo` as an ordinary argument. Redirection, pipes and substitutions work only in `shell`.

### command is always changed

Ansible does not know whether a command changed anything and reports `changed` every time. Set `changed_when` or `creates`.

### A handler is lost after a failure

`hf.yml`:

```yaml
- hosts: web1
  gather_facts: false
  tasks:
    - ansible.builtin.copy:
        content: "v{{ version }}\n"
        dest: /etc/app/version
        mode: "0644"
      notify: Apply
    - ansible.builtin.command: "false"
      when: break | default(false) | bool
  handlers:
    - name: Apply
      ansible.builtin.debug:
        msg: applied
```

```console
$ ansible-playbook hf.yml -e version=1 -e break=true
...
TASK [ansible.builtin.copy] ****************************************************
changed: [web1]

TASK [ansible.builtin.command] *************************************************
fatal: [web1]: FAILED! => {"changed": true, "cmd": ["false"], ...
...
$ ansible-playbook hf.yml -e version=1
...
TASK [ansible.builtin.copy] ****************************************************
ok: [web1]

TASK [ansible.builtin.command] *************************************************
skipping: [web1]

PLAY RECAP *********************************************************************
web1                       : ok=1    changed=0    unreachable=0    failed=0    skipped=1    rescued=0    ignored=0
```

The file changed, but the play failed before the end and the handler did not run. On the next run the file is already correct (`ok`), `notify` does not fire, and the application keeps the old configuration. Solutions: `--force-handlers`, `force_handlers: true`, or `meta: flush_handlers` right after the change.

### mode without quotes

```console
$ # one task uses mode: "0644", the other mode: 644
$ ansible web1 -a "stat -c \"%a %n\" /tmp/mode-str /tmp/mode-int"
web1 | CHANGED | rc=0 >>
644 /tmp/mode-str
1204 /tmp/mode-int
```

`644` is a decimal number, in octal it is `1204`. Write `"0644"`.

### -e passes strings

```console
$ # task: debug, when: feature
$ ansible-playbook b.yml -e feature=false
...
[ERROR]: Task failed: Conditional result (True) was derived from value of type 'str' at "<CLI option '-e'>". Conditionals must have a boolean result.
...
$ ansible-playbook b.yml -e '{"feature": false}'
...
skipping: [web1]
...
```

`key=value` gives the string `"false"`; in 2.19 and newer a condition on a string is an error (before, a non-empty string counted as true). Pass JSON or use the `| bool` filter.

### A typo in a group name is not an error

```console
$ ansible nosuchgroup -m ansible.builtin.ping
[WARNING]: Could not match supplied host pattern, ignoring: nosuchgroup
[WARNING]: No hosts matched, nothing to do
```

In CI such a “successful” run did nothing.

### run_once together with serial

`run_once` applies to a batch: with `serial: 1` the task runs once on every node. For “once for everything” use a separate play or `when: inventory_hostname == ansible_play_hosts_all[0]`.

## Trade-offs and alternatives

| Approach | Strength | Price |
|---|---|---|
| Ansible | agentless, readable YAML | slower on thousands of nodes, no state: what you delete from a playbook is not removed by itself |
| Puppet, Chef | an agent keeps restoring the state | own infrastructure and language |
| Terraform | keeps state, removes the extra | configuring the inside of a VM is not its job |
| Immutable images and containers | no live servers to repair | need builds and orchestration |

## Interview questions

**1. What does agentless mean?**

<details><summary>Answer</summary>

There is no permanent Ansible service on the nodes: SSH and Python are needed, modules are copied for the duration of a task.

</details>

**2. What is idempotency and how do you check it?**

<details><summary>Answer</summary>

A repeated run does not change the system. The second run must give `changed=0`.

</details>

**3. How do command, shell and raw differ?**

<details><summary>Answer</summary>

`command` runs a program without a shell, `shell` through a shell, `raw` sends a string over SSH without a module and needs no Python.

</details>

**4. When do handlers run?**

<details><summary>Answer</summary>

At the end of the play's task section (or on `flush_handlers`), once, even if notified several times.

</details>

**5. How do role defaults differ from role vars?**

<details><summary>Answer</summary>

By precedence: `defaults` is the lowest and meant to be overridden, `vars` beats the inventory.

</details>

**6. How does include_tasks differ from import_tasks?**

<details><summary>Answer</summary>

`import_tasks` is substituted at parse time, `include_tasks` at run time and supports loops.

</details>

**7. Trick: check passed but the real run failed. How can that happen?**

<details><summary>Answer</summary>

In check mode `command` and `shell` are not executed, and later tasks may depend on changes that did not happen in the dry run.

</details>

**8. How do you update servers without downtime?**

<details><summary>Answer</summary>

`serial`, removing a node from the balancer with `delegate_to`, a health check with `until`, bringing it back and stopping on failure (`max_fail_percentage`).

</details>

**9. How do you store secrets?**

<details><summary>Answer</summary>

Ansible Vault or an external store via a lookup; `no_log: true` for tasks where the value could appear in the output.

</details>

**10. A run on 200 nodes is slow. What do you do?**

<details><summary>Answer</summary>

Too few `forks`, the `linear` strategy waits for the slowest, needless fact gathering and new SSH connections. Raise `forks`, enable pipelining and ControlPersist, drop unneeded facts.

</details>

**11. What happens to the other hosts when a task fails on one?**

<details><summary>Answer</summary>

They continue; the failed one drops out. `any_errors_fatal` or `max_fail_percentage` change that.

</details>

**12. How does Ansible differ from a bash script over SSH?**

<details><summary>Answer</summary>

Declarative idempotent modules, an inventory with groups and variables, parallelism, dry run and diffs.

</details>

## Cheat sheet

```bash
ansible-inventory --graph
ansible web -m ansible.builtin.ping
ansible-playbook site.yml --check --diff --limit web1
ansible-playbook site.yml -t config -e '{"debug": true}'
ansible-doc ansible.builtin.template
```

## Related materials

- [Quiz](quiz.en.md)
- [12 · SSH](../../modules/12-ssh/overview.en.md)
- [SSH hardening](../../recipes/ssh-hardening/overview.en.md)
- [GitOps: another way of converging to a state](../../../cicd/modules/13-gitops/overview.en.md)

## Sources

- [Precedence rules](https://docs.ansible.com/projects/ansible/latest/reference_appendices/general_precedence.html)
- [Playbook keywords](https://docs.ansible.com/projects/ansible/latest/reference_appendices/playbooks_keywords.html)
- [Handlers](https://docs.ansible.com/projects/ansible/latest/playbook_guide/playbooks_handlers.html)
- [Re-using Ansible artifacts](https://docs.ansible.com/projects/ansible/latest/playbook_guide/playbooks_reuse.html)
- [Porting guide for ansible-core 2.19](https://docs.ansible.com/projects/ansible/latest/porting_guides/porting_guide_core_2.19.html)
