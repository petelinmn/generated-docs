---
title: "Ansible"
lang: ru
track: linux
kind: library
doc: overview
slug: ansible
part: 2
levels: [1, 2, 3, 4, 5]
tags: [ansible, configuration-management, idempotency, ssh, automation, yaml]
versions: "ansible-core 2.20.1 (Ubuntu 26.04)"
status: draft
updated: 2026-12-14
---

# Ansible

🌐 **Русский** · [English](overview.en.md)

> Инструмент: Ansible — настройка серверов и выкатка приложений по описанию в YAML.

## Коротко

**Ansible** приводит машины к описанному состоянию: пакеты установлены, файлы на месте, сервисы запущены. Он работает с управляющей машины по SSH; на управляемых узлах агент не нужен, достаточно Python. Описание — **playbook** на YAML, список хостов — **inventory**.

## Ключевые идеи

- Задача описывает желаемое состояние, а не команду: «каталог существует», а не `mkdir`.
- **Идемпотентность:** повторный запуск ничего не меняет и сообщает `changed=0`.
- Модули (`file`, `template`, `apt`, `user`) умеют сравнивать текущее состояние с нужным.
- **Handler** выполняется в конце play и только если задача что-то изменила.
- `--check --diff` показывает будущие изменения, не внося их.
- Переменные задаются на многих уровнях; у них строгий приоритет.

## Минимальный пример

`inventory.ini`:

```ini
[web]
web1
web2

[web:vars]
http_port=8080
```

```console
$ ansible web -a "uname -n"
web2 | CHANGED | rc=0 >>
web2
web1 | CHANGED | rc=0 >>
web1
```

## Когда использовать и когда нет

| Задача | Инструмент |
|---|---|
| Настроить несколько серверов одинаково | Ansible |
| Выкатить приложение на VM по очереди | Ansible |
| Создать виртуальные машины, сети, диски | Terraform, Bicep |
| Управлять контейнерами в кластере | Kubernetes |
| Одна команда на одном сервере | SSH и shell |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | inventory, ad-hoc команды, playbook, идемпотентность, handlers |
| [2. Продвинутая теория](advanced.ru.md) | переменные, циклы, условия, ошибки, роли, vault, поэтапная выкатка |
| [3. Экспертная теория](expert.ru.md) | модель выполнения, справочник, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [5. Запускаемые примеры](code/examples/) | двухузловой «кластер» на `ansible_connection=local`: идемпотентность и `--check --diff`, ad-hoc и приоритет переменных, циклы и `register`, потерянный handler, типы в YAML, поэтапная выкатка; [решения упражнений](code/solutions/) |
| 6. Тесты | пока не созданы — `/learn linux ansible level 6` |

## Связанные материалы

- Транспорт: [12 · SSH](../../modules/12-ssh/overview.ru.md)
- Что обычно настраивают: [11 · systemd](../../modules/11-systemd/overview.ru.md), [nginx](../nginx/overview.ru.md)
- Инфраструктура как код: [облачный модуль про IaC](../../../cloud/modules/10-infrastructure-as-code/overview.ru.md)
