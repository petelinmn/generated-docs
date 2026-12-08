---
title: "Виртуализация и контейнеры: экспертная теория"
lang: ru
track: operating-systems
kind: module
doc: expert
slug: 10-virtualization
part: 3
tags: [computer-science, operating-systems, virtualization, hypervisor, containers, namespaces, cgroups]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Виртуализация и контейнеры: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

**Контейнер — это обычный процесс.** Среда выполнения создаёт namespaces, помещает процесс в cgroup, меняет корневую файловую систему и сбрасывает привилегии.

**Дополнительные заслоны:** capabilities делят права root, seccomp фильтрует системные вызовы, LSM (AppArmor, SELinux) ограничивают доступ.

**Лёгкие VM** (Firecracker, Kata Containers) сочетают отдельное ядро с быстрым запуском.

## Справочник

| Namespace | Изолирует |
|---|---|
| mount | точки монтирования |
| pid | номера процессов |
| network | интерфейсы, порты, маршруты |
| uts | имя хоста |
| ipc | межпроцессные объекты |
| user | пользователей и права |
| cgroup | вид иерархии cgroup |
| time | некоторые часы |

| | Виртуальная машина | Контейнер |
|---|---|---|
| ядро | своё | общее |
| запуск | секунды и более | доли секунды |
| накладные расходы | больше | малые |
| изоляция | сильнее | слабее |
| другая ОС | да | только то же ядро |

```python
import os, platform

print(os.cpu_count() >= 1, platform.system() in ("Windows", "Linux", "Darwin"))
```

```text
True True
```

## Подвохи

### Удаление не убирает из слоя

```python
lower = {"secret.key": "abc123"}
upper = {}
upper["secret.key"] = None                 # a "whiteout" marks deletion

visible = {k: v for k, v in {**lower, **upper}.items() if v is not None}
print(visible, lower)
```

```text
{} {'secret.key': 'abc123'}
```

Секрет, добавленный в один слой образа и удалённый в следующем, всё ещё лежит в образе.

### Квота выглядит как задержка

Многопоточный процесс может истратить квоту за малую часть периода и простоять остаток, хотя средняя загрузка низкая.

### Приложение видит ресурсы хоста

Некоторые программы считают ядра и память по хосту, а не по лимиту, и создают слишком много потоков.

### PID 1

Первый процесс контейнера получает особое обращение с сигналами и должен собирать зомби.

## Компромиссы и альтернативы

- **Изоляция или плотность:** VM безопаснее, контейнеров помещается больше.
- **Переподписка ресурсов:** экономит деньги, рискуя задержками.
- ```python
host_gb = 64
vms = [16, 16, 16, 16, 16]
print(sum(vms), sum(vms) / host_gb)
```

```text
80 1.25
```

## Вопросы с собеседований

**1. Чем контейнер отличается от VM?**

<details><summary>Ответ</summary>

Общим ядром и изоляцией на уровне ОС.

</details>

**2. Что такое гипервизор?**

<details><summary>Ответ</summary>

Слой, запускающий виртуальные машины.

</details>

**3. Типы гипервизоров?**

<details><summary>Ответ</summary>

Тип 1 — на железе, тип 2 — приложение в ОС.

</details>

**4. Что такое VM exit?**

<details><summary>Ответ</summary>

Передача управления из гостя гипервизору.

</details>

**5. Зачем EPT/NPT?**

<details><summary>Ответ</summary>

Аппаратный второй перевод адресов вместо теневых таблиц.

</details>

**6. Что делают namespaces и cgroups?**

<details><summary>Ответ</summary>

Первые ограничивают видимость, вторые — потребление.

</details>

**7. Что такое seccomp?**

<details><summary>Ответ</summary>

Фильтр разрешённых системных вызовов.

</details>

**8. Почему образ большой после удаления файлов?**

<details><summary>Ответ</summary>

Они остались в нижних слоях.

</details>

**9. Можно ли запустить Windows-контейнер на ядре Linux?**

<details><summary>Ответ</summary>

Нет: контейнер использует ядро хоста.

</details>

**10. Что такое живая миграция?**

<details><summary>Ответ</summary>

Перенос работающей VM между хостами с минимальной паузой.

</details>

## Шпаргалка

| Вопрос | Механизм |
|---|---|
| что видит | namespaces |
| сколько берёт | cgroups |
| что может | capabilities, seccomp, LSM |
| из чего файлы | overlayfs |

## Связанные материалы

- [Планирование и квоты](../03-cpu-scheduling/overview.ru.md)
- [Облачные сервисы](../../../cloud/overview.ru.md)
- [Квиз](quiz.ru.md) и [упражнения](exercises.ru.md)

## Источники

- [Linux man-pages: capabilities(7)](https://man7.org/linux/man-pages/man7/capabilities.7.html)
- [Linux man-pages: seccomp(2)](https://man7.org/linux/man-pages/man2/seccomp.2.html)
- [Docker: Engine security](https://docs.docker.com/engine/security/)
- [Firecracker](https://firecracker-microvm.github.io/)
