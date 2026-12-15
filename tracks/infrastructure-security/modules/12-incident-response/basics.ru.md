---
title: "Реагирование на инциденты: базовая теория"
lang: ru
track: infrastructure-security
kind: module
doc: basics
slug: 12-incident-response
part: 3
tags: [incident-response, forensics, containment, eradication, postmortem, evidence, chain-of-custody, runbook, mttr]
versions: "NIST SP 800-61, Python 3.14"
status: draft
updated: 2026-12-15
---

# Реагирование на инциденты: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [обнаружение и мониторинг](../11-detection-and-monitoring/basics.ru.md) · **Время:** ~2 ч

Модели проверены запуском (Python 3.14); вывод скопирован из запуска.

## Этапы

| Этап | Что делают |
|---|---|
| подготовка | план, роли, каналы связи, доступ, тренировки |
| обнаружение и оценка | подтвердить инцидент, определить серьёзность и масштаб |
| сдерживание | остановить распространение: изолировать хост, отозвать доступ |
| устранение | убрать причину: учётные данные, уязвимость, вредоносные изменения |
| восстановление | вернуть сервис из чистого состояния, наблюдать |
| разбор | что случилось, почему, что улучшить |

Переходы упорядочены; модель запрещает пропуск этапа:

```python
FLOW = {"preparation": ["detection"], "detection": ["containment"], "containment": ["eradication"],
        "eradication": ["recovery"], "recovery": ["lessons"], "lessons": ["preparation"]}
def advance(state, nxt):
    if nxt not in FLOW[state]:
        raise ValueError(f"cannot go {state} -> {nxt}")
    return nxt
s = "detection"
for n in ("containment", "eradication", "recovery"):
    s = advance(s, n)
print("state:", s)
try:
    advance("detection", "recovery")
except ValueError as e:
    print("error:", e)
```

```text
state: recovery
error: cannot go detection -> recovery
```

## Серьёзность

Простая матрица: данные затронуты, распространение, критичность бизнеса.

```python
def severity(data_exposed, spread, business_critical):
    score = (2 if data_exposed else 0) + (2 if spread else 0) + (1 if business_critical else 0)
    return "SEV1" if score >= 4 else "SEV2" if score >= 2 else "SEV3"
print(severity(True, True, True), severity(True, False, False), severity(False, False, True))
```

```text
SEV1 SEV2 SEV3
```

## Доказательства

Первое правило: не уничтожать улики. Снимите образ диска и дамп памяти до перезагрузки, фиксируйте хэши, кто, что и когда сделал. Копия диска должна совпадать с оригиналом:

```bash
head -c 4096 /dev/urandom > disk.img
dd if=disk.img of=copy.img bs=512 status=none
sha256sum disk.img copy.img
cmp disk.img copy.img && echo identical
```

```text
<hash> *disk.img
<same hash> *copy.img
identical
```

Журнал доказательств со связанными хэшами позволяет заметить правку задним числом:

```python
class EvidenceLog:
    def __init__(self):
        self.entries = []

    def add(self, who, what):
        prev = self.entries[-1]["hash"] if self.entries else "0" * 64
        body = {"who": who, "what": what, "prev": prev}
        h = hashlib.sha256(json.dumps(body, sort_keys=True).encode()).hexdigest()
        self.entries.append({**body, "hash": h})

    def verify(self):
        prev = "0" * 64
        for i, e in enumerate(self.entries):
            body = {"who": e["who"], "what": e["what"], "prev": e["prev"]}
            ok = e["prev"] == prev and e["hash"] == hashlib.sha256(json.dumps(body, sort_keys=True).encode()).hexdigest()
            if not ok:
                return f"broken at entry {i}"
            prev = e["hash"]
        return "intact"

log = EvidenceLog()
log.add("analyst1", "imaged disk of host1, sha256 recorded")
log.add("analyst1", "captured memory dump")
log.add("analyst2", "exported auth logs")
print("chain:", log.verify(), "| entries:", len(log.entries))
log.entries[1]["what"] = "nothing captured"
print("after edit:", log.verify())
```

```text
chain: intact | entries: 3
after edit: broken at entry 1
```

После изменения записи цепочка рвётся на изменённой записи.

## Хронология

Хронология событий и ключевые интервалы:

```python
T = lambda s: datetime.fromisoformat(s)
events = [
    ("2026-12-15T09:58", "initial access: password guessed"),
    ("2026-12-15T10:03", "attacker reads /etc/shadow"),
    ("2026-12-15T10:41", "alert fires"),
    ("2026-12-15T10:55", "host isolated"),
    ("2026-12-15T13:10", "credentials rotated, eradication done"),
    ("2026-12-15T15:30", "service restored from clean image"),
]
for t, e in sorted(events):
    print(t[11:], e)
ts = {e: T(t) for t, e in events}
first = ts["initial access: password guessed"]
detect = ts["alert fires"]
contain = ts["host isolated"]
print("time to detect:", detect - first, "| time to contain:", contain - detect)
```

```text
09:58 initial access: password guessed
10:03 attacker reads /etc/shadow
10:41 alert fires
10:55 host isolated
13:10 credentials rotated, eradication done
15:30 service restored from clean image
time to detect: 0:43:00 | time to contain: 0:14:00
```

От подбора пароля до оповещения прошло 43 минуты, от оповещения до изоляции — 14. Эти интервалы (время до обнаружения и сдерживания) — главные метрики улучшения.

> ⚠️ Проверить: реальные инструменты криминалистики (снятие дампа памяти, анализ образов диска, EDR-изоляция, облачные снимки) не запускались. Копия «диска» — случайные 4096 байт; значения хэшей случайны и не приводятся. Этапы реагирования соответствуют NIST SP 800-61 в общем виде; сверьте с актуальной редакцией. Юридические требования (сохранность доказательств, сообщение регуляторам, сроки) зависят от юрисдикции — привлекайте юристов.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- [NIST SP 800-61 Rev. 2: Computer Security Incident Handling Guide](https://csrc.nist.gov/pubs/sp/800/61/r2/final)
- [Google SRE Book: Postmortem Culture](https://sre.google/sre-book/postmortem-culture/)
- [SANS: Incident Handler's Handbook](https://www.sans.org/white-papers/33901/)
- [RFC 3227: Guidelines for Evidence Collection and Archiving](https://www.rfc-editor.org/rfc/rfc3227)
- [Python: hashlib](https://docs.python.org/3/library/hashlib.html)
