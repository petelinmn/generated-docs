---
title: "Quiz: Ansible"
lang: en
track: linux
kind: library
doc: quiz
slug: ansible
part: 2
tags: [ansible, configuration-management, idempotency, ssh, automation, yaml]
versions: "ansible-core 2.20.1 (Ubuntu 26.04)"
status: draft
updated: 2026-12-14
---

# Quiz: Ansible

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What must a managed node have?

- A) An Ansible agent
- B) SSH and Python
- C) Docker
- D) Nothing

<details><summary>Answer</summary>

**B.** There is no agent; without Python only `raw` works.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does the second run of a correct playbook show?

- A) The same `changed`
- B) `changed=0`
- C) An “already exists” error
- D) No output

<details><summary>Answer</summary>

**B.** This is idempotency.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 When does a handler run?

- A) Always at the end
- B) Right after the task
- C) At the end of the play, if the task with `notify` changed something
- D) Only with `--force`

<details><summary>Answer</summary>

**C.**
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What is `--check --diff` for?

<details><summary>Answer</summary>

A dry run: shows what would change without changing anything.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 `group_vars/web.yml`, `host_vars/web2.yml` and `-e` set the same variable. What wins on web2?

- A) `group_vars`
- B) `host_vars`
- C) `-e`
- D) It is an error

<details><summary>Answer</summary>

**C.** `-e` has the highest precedence; without it `host_vars` would win.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What do `serial: 1` and `max_fail_percentage: 0` do?

<details><summary>Answer</summary>

Nodes are processed one at a time; the first failure aborts the play and the other nodes stay untouched.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Select the correct statements about roles

- [ ] A) `defaults/main.yml` is easy to override from the inventory
- [ ] B) Role tasks live in `tasks/main.yml`
- [ ] C) A role can be used in one playbook only
- [ ] D) Role templates live in `templates/`

<details><summary>Answer</summary>

**A, B, D.**
→ [Advanced](advanced.en.md)

</details>

## 8. 🔴 What does the command print?

`ansible web1 -a "echo hi > /tmp/x"`

<details><summary>Answer</summary>

`hi > /tmp/x`: the `command` module uses no shell, the file is not created.
→ [Expert](expert.en.md)

</details>

## 9. 🔴 Find the bug

```yaml
- ansible.builtin.copy:
    src: app.conf
    dest: /etc/app/app.conf
    mode: 644
```

<details><summary>Answer</summary>

`644` is a decimal number, the permissions become `1204`. Use `mode: "0644"`.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 The config was updated, the next task failed, the playbook was run again — and the service still uses the old configuration. Why?

<details><summary>Key points of a good answer</summary>

- in the first run the handler did not execute because of the failure;
- in the second the task returned `ok`, so `notify` did not fire;
- fixed by `force_handlers` or `meta: flush_handlers`.

</details>

## 11. 🔴 Why is `-e debug=false` with `when: debug` dangerous?

<details><summary>Answer</summary>

The value is a string. In ansible-core 2.19+ it is the error “Conditionals must have a boolean result”, before that the task would have run. Use `-e '{"debug": false}'` or `| bool`.
→ [Expert](expert.en.md)

</details>
