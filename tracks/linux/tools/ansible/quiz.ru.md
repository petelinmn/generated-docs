---
title: "Квиз: Ansible"
lang: ru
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

# Квиз: Ansible

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что должно быть на управляемом узле?

- A) Агент Ansible
- B) SSH и Python
- C) Docker
- D) Ничего

<details><summary>Ответ</summary>

**B.** Агента нет; без Python работает только `raw`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что покажет второй запуск правильного playbook?

- A) Те же `changed`
- B) `changed=0`
- C) Ошибку «уже существует»
- D) Ничего не выведет

<details><summary>Ответ</summary>

**B.** Это идемпотентность.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Когда выполнится handler?

- A) Всегда в конце
- B) Сразу после задачи
- C) В конце play, если задача с `notify` что-то изменила
- D) Только с `--force`

<details><summary>Ответ</summary>

**C.**
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Зачем `--check --diff`?

<details><summary>Ответ</summary>

Пробный запуск: показывает, что изменится, ничего не меняя.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 `group_vars/web.yml`, `host_vars/web2.yml` и `-e` задают одну переменную. Что победит на web2?

- A) `group_vars`
- B) `host_vars`
- C) `-e`
- D) Будет ошибка

<details><summary>Ответ</summary>

**C.** `-e` имеет высший приоритет; без него победил бы `host_vars`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что делают `serial: 1` и `max_fail_percentage: 0`?

<details><summary>Ответ</summary>

Узлы обрабатываются по одному; первая ошибка прерывает play, остальные узлы не трогаются.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Выберите верные утверждения о ролях

- [ ] A) `defaults/main.yml` легко переопределить из inventory
- [ ] B) Задачи роли лежат в `tasks/main.yml`
- [ ] C) Роль можно использовать только в одном playbook
- [ ] D) Шаблоны роли лежат в `templates/`

<details><summary>Ответ</summary>

**A, B, D.**
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Что выведет команда?

`ansible web1 -a "echo hi > /tmp/x"`

<details><summary>Ответ</summary>

`hi > /tmp/x`: модуль `command` не использует оболочку, файл не создан.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Найдите ошибку

```yaml
- ansible.builtin.copy:
    src: app.conf
    dest: /etc/app/app.conf
    mode: 644
```

<details><summary>Ответ</summary>

`644` — десятичное число, права получатся `1204`. Нужно `mode: "0644"`.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Конфиг обновился, следующая задача упала, playbook запустили снова — а сервис работает со старой конфигурацией. Почему?

<details><summary>Ключевые пункты ответа</summary>

- в первом запуске handler не выполнился из-за ошибки;
- во втором задача вернула `ok`, и `notify` не сработал;
- лечится `force_handlers` или `meta: flush_handlers`.

</details>

## 11. 🔴 Чем опасно `-e debug=false` при `when: debug`?

<details><summary>Ответ</summary>

Значение — строка. В ansible-core 2.19+ это ошибка «Conditionals must have a boolean result», раньше задача выполнилась бы. Нужно `-e '{"debug": false}'` или `| bool`.
→ [Экспертная теория](expert.ru.md)

</details>
