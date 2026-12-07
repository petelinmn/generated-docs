---
title: "Quiz: Scheduling tasks"
lang: en
track: linux
kind: module
doc: quiz
slug: 14-scheduling-tasks
part: 3
tags: [cron, systemd-timers, at, scheduling]
versions: "Ubuntu 26.04, systemd"
status: draft
updated: 2026-12-07
---

# Quiz: Scheduling tasks

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `30 2 * * *` mean?

- A) Every 2 hours
- B) Daily at 02:30
- C) Every 30 minutes twice
- D) On 30 February

<details><summary>Answer</summary>

**B.** The first field is minutes, the second hours.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Which command shows your crontab?

- A) `cron list`
- B) `atq`
- C) `crontab -l`
- D) `crontab -r`

<details><summary>Answer</summary>

**C.** `-r` removes, `atq` is the at queue.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 For a single run in an hour use:

- A) `crontab -e`
- B) `systemctl restart`
- C) `watch`
- D) `at`

<details><summary>Answer</summary>

**D.** cron repeats the job.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What does a `.timer` unit contain?

- A) A schedule for starting a service
- B) The application command
- C) Logs
- D) Permissions

<details><summary>Answer</summary>

**A.** The command is in the `.service`.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 Why does `date +%H` fail in a crontab?

- A) cron does not know formats
- B) `%` ends the command
- C) There is no `date`
- D) Root is needed

<details><summary>Answer</summary>

**B.** Escape it as `\%`.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 A job cannot find a program in `/usr/local/bin`. Why?

- A) No permission for cron
- B) The disk is full
- C) cron has a different `PATH`
- D) The program is deleted

<details><summary>Answer</summary>

**C.** Use a full path or set `PATH`.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does `flock -n` do?

- A) Locks a file forever
- B) Kills a process
- C) Runs on schedule
- D) Does not wait for a held lock

<details><summary>Answer</summary>

**D.** So a second instance exits at once.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 How to check a systemd calendar expression?

- A) `systemd-analyze calendar`
- B) `crontab -t`
- C) `systemctl check`
- D) `at -c`

<details><summary>Answer</summary>

**A.** It shows the normalized form.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 The machine was off at a cron job's time. What happens?

- A) cron sends mail
- B) The run is skipped
- C) It runs at power-on
- D) It runs twice

<details><summary>Answer</summary>

**B.** Use `Persistent=` or anacron to catch up.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Why may a timer with `OnUnitActiveSec=20s` fire imprecisely?

- A) cron is needed
- B) Because of the journal
- C) `AccuracySec` defaults to 1 minute
- D) systemd cannot do seconds

<details><summary>Answer</summary>

**C.** Set `AccuracySec=1s`.
→ [Expert theory](expert.en.md)

</details>
