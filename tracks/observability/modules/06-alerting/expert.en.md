---
title: "Alerting: expert theory"
lang: en
track: observability
kind: module
doc: expert
slug: 06-alerting
part: 2
tags: [observability, alerting, alertmanager, prometheus, promtool]
versions: "Prometheus 3.17, Alertmanager 0.35, OpenTelemetry Python 1.46, Collector 0.167"
status: draft
updated: 2026-12-16
---

# Alerting: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## The path of an alert

Prometheus evaluates rules every `evaluation_interval` and sends active alerts to Alertmanager. It:

1. **groups** by `group_by` and waits `group_wait` to collect neighbours;
2. **inhibits** by `inhibit_rules` and applies **silences**;
3. chooses a receiver by the route tree: the first matching child route unless `continue: true` is set;
4. repeats every `repeat_interval` while the alert is active.

## Missing data

If a series disappears, the expression returns nothing and the alert goes out. "Metrics are gone" needs `absent()`.

## High availability

Several Prometheus servers send the same to all Alertmanager instances; those form a cluster and remove duplicates.

## Reference

| Parameter | Meaning |
|---|---|
| `for`, `keep_firing_for` | delay of firing and resolving |
| `group_wait` | pause before the first notification of a group |
| `group_interval` | pause before notifying about new alerts of a group |
| `repeat_interval` | repeated reminder |
| `inhibit_rules` | suppress consequences while the cause is active |
| silence | a temporary mute by labels |

| Command | Action |
|---|---|
| `promtool check rules` | syntax |
| `promtool test rules` | unit tests |
| `amtool check-config` | Alertmanager configuration |
| `amtool config routes test` | the receiver for labels |

## Gotchas

### Gotcha 1. An alert without `for`

A single spike wakes a person.

### Gotcha 2. A too long `for`

With a flapping condition the counter resets and the alert never fires.

### Gotcha 3. Alerting on causes instead of symptoms

High CPU without effect on users is noise.

## Code review checklist

- [ ] The alert requires action
- [ ] There is a runbook link
- [ ] The duration is chosen
- [ ] Rules are covered by tests
- [ ] The route is checked with `amtool`
- [ ] There is an alert on missing data

## Interview questions

**1. What are pending and firing?**

<details><summary>Answer</summary>

The condition is true but `for` has not passed; and has passed.

</details>

**2. Why is Alertmanager separate?**

<details><summary>Answer</summary>

Grouping, inhibition, routes, deduplication.

</details>

**3. What is inhibition?**

<details><summary>Answer</summary>

Suppressing some alerts while others exist.

</details>

**4. How does a silence differ?**

<details><summary>Answer</summary>

It is temporary and manual.

</details>

**5. Trick: what happens if a metric disappears?**

<details><summary>Answer</summary>

An ordinary alert goes out; `absent` is needed.

</details>

**6. How to test a rule?**

<details><summary>Answer</summary>

`promtool test rules`.

</details>

**7. What is a good alert?**

<details><summary>Answer</summary>

About a symptom, requiring action, with instructions.

</details>

**8. What does `group_by` do?**

<details><summary>Answer</summary>

Merges alerts into one notification.

</details>

**9. What goes to `labels` and what to `annotations`?**

<details><summary>Answer</summary>

Identification and routing against description.

</details>

**10. What is alert fatigue?**

<details><summary>Answer</summary>

Getting used to noise so that important things are missed.

</details>

## Cheat sheet

```text
alert = expr + for + labels + annotations
promtool test rules; amtool config routes test
Alertmanager: group, inhibit, silence, route, repeat
page on symptoms, not causes
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [Prometheus: Alerting rules](https://prometheus.io/docs/prometheus/latest/configuration/alerting_rules/)
- [Prometheus: Unit testing rules](https://prometheus.io/docs/prometheus/latest/configuration/unit_testing_rules/)
- [Alertmanager](https://prometheus.io/docs/alerting/latest/alertmanager/)
- [Alertmanager configuration](https://prometheus.io/docs/alerting/latest/configuration/)
