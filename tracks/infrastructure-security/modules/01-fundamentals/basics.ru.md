---
title: "Основы безопасности инфраструктуры: базовая теория"
lang: ru
track: infrastructure-security
kind: module
doc: basics
slug: 01-fundamentals
part: 1
tags: [infrastructure-security, attack-surface, defense-in-depth, least-privilege, shared-responsibility, threat-model, risk]
versions: "Python 3.14 (examples)"
status: draft
updated: 2026-12-15
---

# Основы безопасности инфраструктуры: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Linux](../../../linux/overview.ru.md), [сети](../../../networks/overview.ru.md) · **Время:** ~1 ч

## Поверхность атаки

Поверхность атаки — все точки, через которые можно воздействовать на систему: открытые порты, веб-интерфейсы, API, учётные записи, зависимости, процессы сборки. Чем она меньше, тем меньше вариантов у атакующего. Базовое действие — инвентаризация и закрытие лишнего.

Проверено запуском (Python 3.14): учебный подсчёт — сколько точек входа остаётся, если открыто только нужное.

```python
exposed = {"ssh:22", "http:80", "https:443", "postgres:5432", "redis:6379", "node-exporter:9100"}
needed = {"https:443", "ssh:22"}
print("exposed:", len(exposed), "| after closing the unneeded:", len(exposed & needed), "| closed:", sorted(exposed - needed))
```

```text
exposed: 6 | after closing the unneeded: 2 | closed: ['http:80', 'node-exporter:9100', 'postgres:5432', 'redis:6379']
```

База данных и кеш не должны быть доступны из интернета, служебные экспортёры метрик — тоже.

## Риск и приоритеты

Риск оценивают как вероятность × ущерб. Модель угроз начинается с реестра: что может случиться, насколько вероятно и насколько дорого. Проверено запуском:

```python
threats = [
    ("SSH exposed to the internet with passwords", 5, 4),
    ("Container runs as root", 4, 3),
    ("Secrets in the Git history", 3, 5),
    ("Unpatched library with a known CVE", 4, 4),
    ("Admin console on a public IP", 3, 5),
]
for name, l, i in sorted(threats, key=lambda t: -t[1] * t[2]):
    print(f"{l * i:>2}  {name}")
```

```text
20  SSH exposed to the internet with passwords
16  Unpatched library with a known CVE
15  Secrets in the Git history
15  Admin console on a public IP
12  Container runs as root
```

Сначала закрывают пункты с наибольшим значением. Оценки субъективны: важна согласованность, а не «точное число».

## Эшелонированная защита

Один слой всегда может отказать: ошибка конфигурации, нулевой день, украденный пароль. Несколько слоёв (сеть → хост → контейнер → приложение → данные → мониторинг) делают успех атаки намного менее вероятным. Но слои должны быть **независимыми**. Проверено расчётом:

```python
layers = [0.90, 0.90, 0.90]                       # each layer stops 90% of attempts on its own
independent = 1.0
for p in layers: independent *= (1 - p)
print(f"independent layers: {1 - independent:.3%} stopped")
# the same weakness (say a stolen admin credential) defeats every layer at once
shared_failure = 0.05
correlated = 1 - (shared_failure + (1 - shared_failure) * independent)
print(f"with a 5% shared weakness: {correlated:.3%} stopped")
```

```text
independent layers: 99.900% stopped
with a 5% shared weakness: 94.905% stopped
```

Три независимых слоя по 90% дают 99,9%. Но если одна общая слабость (например, украденный пароль администратора) обходит все слои, итог падает до 94,9%: общие причины отказа важнее числа слоёв.

## Наименьшие привилегии

Каждому пользователю, процессу, контейнеру и сервису — только нужные права и только на нужное время: процесс не от root, сервису — доступ к одной базе, а не ко всем ([модели авторизации](../../../identity/modules/05-authorization-models/basics.ru.md)). Ущерб от компрометации ограничен правами скомпрометированного.

## Общая ответственность

В облаке провайдер защищает свою часть (физические центры обработки данных, гипервизор, часто платформу), а вы — свою: конфигурацию, учётные записи и доступы, данные, код. Чем «выше» модель (IaaS → PaaS → SaaS), тем больше берёт на себя провайдер, но данные, идентичности и доступ остаются вашими.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- [NIST SP 800-53 Rev. 5: Security and Privacy Controls](https://csrc.nist.gov/pubs/sp/800/53/r5/upd1/final)
- [Microsoft: Shared responsibility in the cloud](https://learn.microsoft.com/en-us/azure/security/fundamentals/shared-responsibility)
- [OWASP: Attack Surface Analysis Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Attack_Surface_Analysis_Cheat_Sheet.html)
- [NIST SP 800-207: Zero Trust Architecture](https://csrc.nist.gov/pubs/sp/800/207/final)
