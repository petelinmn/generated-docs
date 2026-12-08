---
title: "Защита и безопасность ОС: экспертная теория"
lang: ru
track: operating-systems
kind: module
doc: expert
slug: 11-security
part: 3
tags: [computer-science, operating-systems, access-control, least-privilege, sandbox, memory-protection]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Защита и безопасность ОС: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

**Монитор обращений.** Любой доступ проходит через проверку в ядре, которую нельзя обойти, подменить и которую можно проанализировать.

**Защита памяти:** неисполняемые данные (NX/DEP), случайное размещение (ASLR), канарейки стека, теневые стеки и проверка целей переходов.

**setuid:** программа выполняется с правами владельца файла — мощный и опасный механизм.

## Справочник

| Модель | Кто решает | Пример |
|---|---|---|
| DAC | владелец объекта | права Unix, ACL |
| MAC | политика системы | SELinux, AppArmor |
| RBAC | роли | Kubernetes, базы данных |
| ABAC | атрибуты и условия | облачные политики |
| capabilities | предъявитель ссылки | дескрипторы, токены |

| Защита | От чего |
|---|---|
| NX | исполнение внедрённых данных |
| ASLR | угадывание адресов |
| canary | перезапись адреса возврата |
| CFI, shadow stack | подмена потока управления |
| seccomp | лишние системные вызовы |

## Подвохи

### Права владельца не «наследуют» права остальных

```python
def mode_check(mode, is_owner):
    bits = mode >> 6 if is_owner else mode
    return bool(bits & 4)

print(mode_check(0o044, is_owner=True), mode_check(0o044, is_owner=False))
```

```text
False True
```

### Переменные окружения наследуются

```python
import os, subprocess, sys

os.environ["API_KEY"] = "s3cret"
show = "import os; print(os.environ.get('API_KEY'))"
inherited = subprocess.run([sys.executable, "-c", show], capture_output=True, text=True).stdout.strip()
clean = {k: v for k, v in os.environ.items() if k != "API_KEY"}
filtered = subprocess.run([sys.executable, "-c", show], capture_output=True, text=True, env=clean).stdout.strip()
print(inherited, filtered)
```

```text
s3cret None
```

### Запутавшийся посредник

```python
FILES = {"/home/ann/report": "ann", "/etc/passwd": "root"}

def backup_service(requester, path, check_requester):
    if check_requester and FILES[path] != requester:
        return "denied"
    return f"copied {path}"                 # the service itself may read everything

print(backup_service("ann", "/etc/passwd", False))
print(backup_service("ann", "/etc/passwd", True))
```

```text
copied /etc/passwd
denied
```

Привилегированный сервис должен проверять права того, кто просит, а не свои.

### Создание без перезаписи

```python
import os, tempfile

fd, path = tempfile.mkstemp()               # unique name, created atomically
try:
    try:
        os.open(path, os.O_CREAT | os.O_EXCL)       # refuses to reuse an existing file
    except FileExistsError:
        print("exists, not overwritten")
finally:
    os.close(fd)
    os.remove(path)
```

```text
exists, not overwritten
```

## Компромиссы и альтернативы

- **Строгость или удобство:** чем уже права, тем больше настройки.
- **Роли или атрибуты:** роли проще проверить, атрибуты гибче.
- **Защиты или производительность:** большинство стоят мало и не должны отключаться.

## Вопросы с собеседований

**1. Аутентификация и авторизация?**

<details><summary>Ответ</summary>

Проверка личности против проверки прав.

</details>

**2. Что такое минимальные привилегии?**

<details><summary>Ответ</summary>

Только необходимые права на необходимое время.

</details>

**3. Что значит `750`?**

<details><summary>Ответ</summary>

Владелец — всё, группа — чтение и исполнение, остальные — ничего.

</details>

**4. Что значит `x` на каталоге?**

<details><summary>Ответ</summary>

Право проходить внутрь и обращаться к объектам по имени.

</details>

**5. Что такое setuid?**

<details><summary>Ответ</summary>

Запуск с эффективным пользователем-владельцем файла.

</details>

**6. DAC против MAC?**

<details><summary>Ответ</summary>

В MAC политику нельзя ослабить владельцем.

</details>

**7. Что такое confused deputy?**

<details><summary>Ответ</summary>

Привилегированную программу заставляют действовать от имени менее правомочного.

</details>

**8. Зачем соль в паролях?**

<details><summary>Ответ</summary>

Одинаковые пароли дают разные хеши, радужные таблицы бесполезны.

</details>

**9. Что даёт ASLR?**

<details><summary>Ответ</summary>

Адреса непредсказуемы от запуска к запуску.

</details>

**10. Как проверить ввод, идущий в команду?**

<details><summary>Ответ</summary>

Передавать отдельным аргументом без оболочки и проверять по белому списку.

</details>

## Шпаргалка

| Задача | Приём |
|---|---|
| запуск программы | список аргументов |
| токен | `secrets` |
| пароль | `scrypt`, argon2 |
| временный файл | `mkstemp` |
| служба | свой пользователь без root |

## Связанные материалы

- [Типичные криптоатаки](../../../cryptography/modules/11-attacks-and-pitfalls/overview.ru.md)
- [Переполнение стека](../../../computer-architecture/modules/04-assembly-and-calls/overview.ru.md)
- [Квиз](quiz.ru.md) и [упражнения](exercises.ru.md)

## Источники

- [Linux man-pages: credentials(7)](https://man7.org/linux/man-pages/man7/credentials.7.html)
- [Linux kernel: Linux Security Modules](https://docs.kernel.org/admin-guide/LSM/index.html)
- [OWASP: OS Command Injection Defense Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/OS_Command_Injection_Defense_Cheat_Sheet.html)
