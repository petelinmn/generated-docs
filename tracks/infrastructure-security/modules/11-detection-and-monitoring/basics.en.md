---
title: "Detection and monitoring: basics"
lang: en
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

# Detection and monitoring: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [host hardening](../02-host-hardening/basics.en.md), [observability](../../../observability/overview.en.md) · **Time:** ~2 h

The model parses a synthetic log (Python 3.14); the output was copied from the run.

## What to collect

The minimum of security events: sign-ins and failed sign-ins, privilege escalation (`sudo`), account and configuration changes, access to sensitive data, network connections, process starts. Logs are sent to a separate server or a SIEM — an attacker erases local ones ([host hardening](../02-host-hardening/basics.en.md)).

## Parsing a log

A synthetic `sshd` and `sudo` log:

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

Parsing into structured events:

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

## Detection rules

Password guessing: many failures from one source. Then the main signal — **success after guessing**:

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

The source `203.0.113.7` failed five times and then signed in as `root` with a password — a critical alert. A `root` sign-in and reading `/etc/shadow` via `sudo` are separate findings.

## Rules as data

A Sigma-like record: conditions over event fields; the engine is common, the rules are data.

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

## Alert quality

A rule is good if it is trusted. Precision is the share of true positives:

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

`R1` is precise; `R2` catches a root sign-in, but in two of three cases it was planned access — the rule must be narrowed (for example root by password or outside the maintenance window).

> ⚠️ Verify: Falco, a SIEM and an EDR were not run (no Docker, no Linux kernel with eBPF access, and these products are absent). The Falco rule above was checked only as YAML (PyYAML parse: 1 rule with the fields `rule`, `desc`, `condition`, `output`, `priority`, `tags`); check the condition semantics and field names (`evt.type`, `container.id`, `proc.name`) against the Falco documentation. The model parses a synthetic log.

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- [Falco: Rules](https://falco.org/docs/concepts/rules/)
- [Sigma: Generic signature format for SIEM](https://github.com/SigmaHQ/sigma-specification)
- [MITRE ATT&CK](https://attack.mitre.org/)
- [NIST SP 800-92: Guide to Computer Security Log Management](https://csrc.nist.gov/pubs/sp/800/92/final)
- [OWASP: Logging Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Logging_Cheat_Sheet.html)
