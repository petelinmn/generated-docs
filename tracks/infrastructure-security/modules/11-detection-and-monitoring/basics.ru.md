---
title: "Обнаружение и мониторинг: базовая теория"
lang: ru
track: infrastructure-security
kind: module
doc: basics
slug: 11-detection-and-monitoring
part: 3
tags: [detection, siem, falco, edr, log-analysis, alerting, sigma-rules, brute-force, audit-log, mttd]
versions: "Python 3.14 (модель / model); Falco, SIEM (концепции / concepts)"
status: draft
updated: 2026-12-15
---

# Обнаружение и мониторинг: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [усиление хоста](../02-host-hardening/basics.ru.md), [наблюдаемость](../../../observability/overview.ru.md) · **Время:** ~2 ч

Модель разбирает синтетический журнал (Python 3.14); вывод скопирован из запуска.

## Что собирать

Минимум событий для безопасности: входы и неудачные входы, повышение прав (`sudo`), изменения учётных записей и конфигурации, доступ к чувствительным данным, сетевые соединения, запуск процессов. Журналы отправляют на отдельный сервер или в SIEM — локальные атакующий сотрёт ([усиление хоста](../02-host-hardening/basics.ru.md)).

## Разбор журнала

Синтетический журнал `sshd` и `sudo`:

```text
2026-12-15T10:00:01 host1 sshd[811]: Failed password for root from 203.0.113.7 port 50122 ssh2
2026-12-15T10:00:03 host1 sshd[811]: Failed password for root from 203.0.113.7 port 50123 ssh2
2026-12-15T10:00:04 host1 sshd[812]: Failed password for admin from 203.0.113.7 port 50124 ssh2
2026-12-15T10:00:06 host1 sshd[813]: Failed password for invalid user test from 203.0.113.7 port 50125 ssh2
2026-12-15T10:00:07 host1 sshd[814]: Failed password for root from 203.0.113.7 port 50126 ssh2
2026-12-15T10:00:09 host1 sshd[815]: Accepted publickey for deploy from 198.51.100.4 port 40001 ssh2
2026-12-15T10:02:30 host1 sshd[900]: Accepted password for root from 203.0.113.7 port 50200 ssh2
2026-12-15T10:03:10 host1 sudo: deploy : TTY=pts/0 ; USER=root ; COMMAND=/usr/bin/cat /etc/shadow
2026-12-15T10:04:00 host1 sudo: deploy : TTY=pts/0 ; USER=root ; COMMAND=/usr/bin/systemctl restart app
```

Разбор в структурированные события:

```python
FAIL = re.compile(r"^(\S+) (\S+) sshd\[\d+\]: Failed password for (?:invalid user )?(\S+) from (\S+)")
OK = re.compile(r"^(\S+) (\S+) sshd\[\d+\]: Accepted (\S+) for (\S+) from (\S+)")
SUDO = re.compile(r"^(\S+) (\S+) sudo: (\S+) : .*COMMAND=(.*)$")

events = []
for line in LOG.splitlines():
    if m := FAIL.match(line): events.append(dict(t=m[1], kind="ssh_fail", user=m[3], src=m[4]))
    elif m := OK.match(line): events.append(dict(t=m[1], kind="ssh_ok", method=m[3], user=m[4], src=m[5]))
    elif m := SUDO.match(line): events.append(dict(t=m[1], kind="sudo", user=m[3], cmd=m[4]))
print("parsed:", Counter(e["kind"] for e in events))
```

```text
parsed: Counter({'ssh_fail': 5, 'ssh_ok': 2, 'sudo': 2})
```

## Правила обнаружения

Подбор пароля: много неудач с одного источника. Затем главный сигнал — **успех после подбора**:

```python
# rule 1: brute force = >= 5 failures from one source (window omitted for brevity)
fails = Counter(e["src"] for e in events if e["kind"] == "ssh_fail")
brute = {s for s, n in fails.items() if n >= 5}
print("brute-force sources:", sorted(brute), dict(fails))

# rule 2: success from a brute-force source = likely compromise
alerts = []
for e in events:
    if e["kind"] == "ssh_ok" and e["src"] in brute:
        alerts.append(("critical", f"login success after brute force: {e['user']} from {e['src']} via {e['method']}"))
    if e["kind"] == "ssh_ok" and e["user"] == "root":
        alerts.append(("high", "root login"))
    if e["kind"] == "sudo" and re.search(r"/etc/(shadow|sudoers)", e["cmd"]):
        alerts.append(("high", f"sensitive file via sudo: {e['cmd']}"))
for a in alerts:
    print(*a, sep=": ")
```

```text
brute-force sources: ['203.0.113.7'] {'203.0.113.7': 5}
critical: login success after brute force: root from 203.0.113.7 via password
high: root login
high: sensitive file via sudo: /usr/bin/cat /etc/shadow
```

Источник `203.0.113.7` пять раз не вошёл, а затем вошёл как `root` по паролю — это критичное оповещение. Вход `root` и чтение `/etc/shadow` через `sudo` — отдельные находки.

## Правила как данные

Sigma-подобная запись: условия над полями события; движок общий, правила — данные.

```python
# rule as data (Sigma-like): field conditions, all must match
RULES = [
    {"id": "R1", "title": "Sudo reads shadow", "all": {"kind": "sudo", "cmd~": r"/etc/shadow"}},
    {"id": "R2", "title": "Root SSH login", "all": {"kind": "ssh_ok", "user": "root"}},
]
def matches(rule, e):
    for k, v in rule["all"].items():
        if k.endswith("~"):
            if not re.search(v, str(e.get(k[:-1], ""))): return False
        elif e.get(k) != v: return False
    return True
for r in RULES:
    print(r["id"], r["title"], "->", sum(matches(r, e) for e in events))
```

```text
R1 Sudo reads shadow -> 1
R2 Root SSH login -> 1
```

## Качество оповещений

Правило хорошо, если ему верят. Точность (precision) — доля истинных срабатываний:

```python
# alert quality: precision on a labelled sample
labelled = [("R1", True), ("R1", True), ("R2", True), ("R2", False), ("R2", False)]
for rid in ("R1", "R2"):
    sample = [ok for r, ok in labelled if r == rid]
    print(rid, "precision:", f"{sum(sample)/len(sample):.2f}")
```

```text
R1 precision: 1.00
R2 precision: 0.33
```

`R1` точное; `R2` ловит вход root, но в двух случаях из трёх это был плановый доступ — правило нужно сузить (например, root по паролю или вне окна обслуживания).

> ⚠️ Проверить: Falco, SIEM и EDR не запускались (нет Docker, Linux-ядра с eBPF-доступом и этих продуктов). Правило Falco выше проверено только как YAML (разбор PyYAML: 1 правило с полями `rule`, `desc`, `condition`, `output`, `priority`, `tags`); семантику условия и имена полей (`evt.type`, `container.id`, `proc.name`) сверьте с документацией Falco. Модель разбирает синтетический журнал.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- [Falco: Rules](https://falco.org/docs/concepts/rules/)
- [Sigma: Generic signature format for SIEM](https://github.com/SigmaHQ/sigma-specification)
- [MITRE ATT&CK](https://attack.mitre.org/)
- [NIST SP 800-92: Guide to Computer Security Log Management](https://csrc.nist.gov/pubs/sp/800/92/final)
- [OWASP: Logging Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Logging_Cheat_Sheet.html)
