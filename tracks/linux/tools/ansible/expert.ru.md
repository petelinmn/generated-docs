---
title: "Ansible: экспертная теория"
lang: ru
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

# Ansible: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/examples/)

**Код:** [`examples/04-handlers.sh`](code/examples/04-handlers.sh), [`examples/05-type-gotchas.sh`](code/examples/05-type-gotchas.sh). Скрипты создают всё во временной папке и убирают за собой, поэтому пути в них могут отличаться от путей в тексте; поведение и вывод те же.

## Под капотом

Playbook разбирается на управляющей машине: там выполняются Jinja, `lookup` и выбор хостов. Для каждой задачи и хоста форк Ansible собирает модуль с аргументами, передаёт его по SSH и запускает интерпретатором узла. Параллельно обслуживаются `forks` хостов (по умолчанию 5). Стратегия `linear` (по умолчанию) ждёт, пока все хосты пакета закончат задачу, и только потом начинает следующую; `free` позволяет каждому идти в своём темпе. Ускоряют запуск `pipelining`, `ControlPersist` у SSH и отключение сбора фактов.

## Справочник

### Команды

| Команда | Назначение |
|---|---|
| `ansible` | одна задача ad-hoc |
| `ansible-playbook` | запуск playbook |
| `ansible-inventory --list`, `--graph` | что видит Ansible |
| `ansible-doc имя` | документация модуля |
| `ansible-config dump --only-changed` | отличия от настроек по умолчанию |
| `ansible-galaxy` | роли и коллекции |
| `ansible-vault` | шифрование |
| `ansible-pull` | узел сам забирает playbook из git |

### Ключи запуска

| Ключ | Действие |
|---|---|
| `-i` | inventory |
| `-l`, `--limit` | сузить список хостов |
| `-t`, `--skip-tags` | задачи по тегам |
| `-e` | переменные с высшим приоритетом |
| `-C`, `--check`, `-D`, `--diff` | пробный запуск и различия |
| `-b`, `-K` | повысить права и спросить пароль sudo |
| `-f` | число параллельных форков |
| `--start-at-task`, `--step`, `--list-tasks` | отладка |
| `-v` … `-vvvv` | подробность |

### Частые модули

| Группа | Модули из `ansible.builtin` |
|---|---|
| Файлы | `copy`, `template`, `file`, `lineinfile`, `blockinfile`, `unarchive`, `get_url` |
| Пакеты и сервисы | `apt`, `dnf`, `package`, `service`, `systemd_service`, `cron` |
| Пользователи | `user`, `group` |
| Команды | `command`, `shell`, `script`, `raw` |
| Управление | `debug`, `assert`, `set_fact`, `include_tasks`, `import_tasks`, `meta`, `wait_for` |

### Ключевые слова задач и play

| Ключевое слово | Смысл |
|---|---|
| `become`, `become_user` | от чьего имени выполнять |
| `delegate_to`, `run_once` | выполнить на другом хосте, один раз |
| `serial`, `max_fail_percentage` | пакеты и порог отказов |
| `until`, `retries`, `delay` | повторять до успеха |
| `async`, `poll` | долгие задачи в фоне |
| `no_log` | не выводить значения |
| `tags: [never]`, `tags: [always]` | только по запросу; всегда |

`import_*` обрабатывается при разборе playbook, `include_*` — во время выполнения: поэтому `include_tasks` можно использовать с циклом, а его внутренние задачи не видны в `--list-tasks`.

## Подвохи

### command не запускает shell

```console
$ ansible web1 -a "echo hi > /tmp/x"
web1 | CHANGED | rc=0 >>
hi > /tmp/x
$ ansible web1 -m shell -a "echo hi > /tmp/x"
web1 | CHANGED | rc=0 >>
```

`command` передал `>` программе `echo` как обычный аргумент. Перенаправления, пайпы и подстановки работают только в `shell`.

### command всегда changed

Ansible не знает, изменила ли команда что-нибудь, и сообщает `changed` каждый раз. Задайте `changed_when` или `creates`.

### Handler теряется после ошибки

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

Файл изменился, но play упал до конца и handler не выполнился. При повторном запуске файл уже правильный (`ok`), `notify` не срабатывает, и приложение остаётся со старой конфигурацией. Решения: `--force-handlers`, `force_handlers: true` или `meta: flush_handlers` сразу после изменения.

### mode без кавычек

```console
$ # one task uses mode: "0644", the other mode: 644
$ ansible web1 -a "stat -c \"%a %n\" /tmp/mode-str /tmp/mode-int"
web1 | CHANGED | rc=0 >>
644 /tmp/mode-str
1204 /tmp/mode-int
```

`644` — десятичное число, в восьмеричной записи это `1204`. Пишите `"0644"`.

### -e передаёт строки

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

`key=value` даёт строку `"false"`; в 2.19 и новее условие от строки — ошибка (раньше непустая строка считалась истиной). Передавайте JSON или используйте фильтр `| bool`.

### Опечатка в имени группы не ошибка

```console
$ ansible nosuchgroup -m ansible.builtin.ping
[WARNING]: Could not match supplied host pattern, ignoring: nosuchgroup
[WARNING]: No hosts matched, nothing to do
```

В CI такой «успешный» прогон ничего не сделал.

### run_once вместе с serial

`run_once` действует на пакет: при `serial: 1` задача выполнится на каждом узле по разу. Для «один раз на всё» используйте отдельный play или `when: inventory_hostname == ansible_play_hosts_all[0]`.

## Компромиссы и альтернативы

| Подход | Сильная сторона | Цена |
|---|---|---|
| Ansible | без агента, читаемый YAML | медленнее на тысячах узлов, нет состояния: удалённое из playbook само не удалится |
| Puppet, Chef | агент постоянно возвращает состояние | своя инфраструктура и язык |
| Terraform | хранит состояние, удаляет лишнее | настройка внутри VM не его задача |
| Неизменяемые образы и контейнеры | не нужно чинить живые серверы | нужна сборка и оркестрация |

## Вопросы с собеседований

**1. Что значит agentless?**

<details><summary>Ответ</summary>

На узлах нет постоянной службы Ansible: нужны SSH и Python, модули копируются на время задачи.

</details>

**2. Что такое идемпотентность и как её проверить?**

<details><summary>Ответ</summary>

Повторный запуск не меняет систему. Второй прогон должен дать `changed=0`.

</details>

**3. Чем command отличается от shell и raw?**

<details><summary>Ответ</summary>

`command` запускает программу без оболочки, `shell` — через оболочку, `raw` отправляет строку по SSH без модуля и не требует Python.

</details>

**4. Когда выполняются handlers?**

<details><summary>Ответ</summary>

В конце секции задач play (или при `flush_handlers`), один раз, даже если уведомлений было несколько.

</details>

**5. Чем defaults роли отличается от vars роли?**

<details><summary>Ответ</summary>

Приоритетом: `defaults` самый низкий и предназначен для переопределения, `vars` перебивает inventory.

</details>

**6. Чем include_tasks отличается от import_tasks?**

<details><summary>Ответ</summary>

`import_tasks` подставляется при разборе, `include_tasks` — при выполнении и поддерживает циклы.

</details>

**7. Подвох: check прошёл, а настоящий запуск упал. Почему так бывает?**

<details><summary>Ответ</summary>

В check mode не выполняются `command` и `shell`, а следующие задачи могут зависеть от изменений, которых в пробном прогоне не произошло.

</details>

**8. Как обновить серверы без простоя?**

<details><summary>Ответ</summary>

`serial`, снятие узла с балансировщика через `delegate_to`, проверка здоровья через `until`, возврат и остановка при ошибке (`max_fail_percentage`).

</details>

**9. Как хранить секреты?**

<details><summary>Ответ</summary>

Ansible Vault или внешнее хранилище через lookup; `no_log: true` для задач, где значение может попасть в вывод.

</details>

**10. Почему прогон на 200 узлов идёт медленно и что сделать?**

<details><summary>Ответ</summary>

Мало `forks`, стратегия `linear` ждёт самых медленных, лишний сбор фактов и новые SSH-соединения. Увеличить `forks`, включить pipelining и ControlPersist, отключить лишние факты.

</details>

**11. Что произойдёт с остальными хостами, если на одном задача упала?**

<details><summary>Ответ</summary>

Они продолжат; упавший выбывает. Поменять это можно через `any_errors_fatal` или `max_fail_percentage`.

</details>

**12. Чем Ansible отличается от bash-скрипта по SSH?**

<details><summary>Ответ</summary>

Декларативные идемпотентные модули, inventory с группами и переменными, параллельность, пробный запуск и различия.

</details>

## Шпаргалка

```bash
ansible-inventory --graph
ansible web -m ansible.builtin.ping
ansible-playbook site.yml --check --diff --limit web1
ansible-playbook site.yml -t config -e '{"debug": true}'
ansible-doc ansible.builtin.template
```

## Связанные материалы

- [Квиз](quiz.ru.md)
- [12 · SSH](../../modules/12-ssh/overview.ru.md)
- [Hardening SSH](../../recipes/ssh-hardening/overview.ru.md)
- [GitOps: другая модель приведения к состоянию](../../../cicd/modules/13-gitops/overview.ru.md)

## Источники

- [Precedence rules](https://docs.ansible.com/projects/ansible/latest/reference_appendices/general_precedence.html)
- [Playbook keywords](https://docs.ansible.com/projects/ansible/latest/reference_appendices/playbooks_keywords.html)
- [Handlers](https://docs.ansible.com/projects/ansible/latest/playbook_guide/playbooks_handlers.html)
- [Re-using Ansible artifacts](https://docs.ansible.com/projects/ansible/latest/playbook_guide/playbooks_reuse.html)
- [Porting guide for ansible-core 2.19](https://docs.ansible.com/projects/ansible/latest/porting_guides/porting_guide_core_2.19.html)
