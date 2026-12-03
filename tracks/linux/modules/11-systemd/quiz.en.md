---
title: "Quiz: systemd and the journal"
lang: en
track: linux
kind: module
doc: quiz
slug: 11-systemd
part: 2
tags: [linux,systemd,systemctl,journalctl,unit-file,systemd-timer,service]
versions: "Ubuntu 26.04 LTS, systemd 259"
status: draft
updated: 2026-12-03
---

# Quiz: systemd and the journal

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `systemctl enable hello` do?

- A) Shows logs
- B) Enables start on boot (a symlink in `*.wants/`)
- C) Starts the service now
- D) Re-reads files

<details><summary>Answer</summary>

**B.** Both at once — `enable --now`.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What must be done after editing a unit file?

- A) `journalctl --rotate`
- B) Nothing
- C) `systemctl daemon-reload`
- D) Reboot the machine

<details><summary>Answer</summary>

**C.** systemd caches units.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 How to see logs of the `hello` service only?

- A) `systemctl logs hello`
- B) `cat /var/log/hello`
- C) `dmesg hello`
- D) `journalctl -u hello`

<details><summary>Answer</summary>

**D.** `-f` follows, `--since` sets a period.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Where do your own unit files live?

- A) `/etc/systemd/system/`
- B) `/usr/lib/systemd/system/`
- C) `/var/lib/systemd/`
- D) `~/.config/systemd/system`

<details><summary>Answer</summary>

**A.** `/usr/lib` is for packages.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 Will a service with `Restart=on-failure` restart after `kill -9`?

- A) Only after `daemon-reload`
- B) Yes
- C) No
- D) Only with `always`

<details><summary>Answer</summary>

**B.** Death by signal is a failure; `NRestarts=1`.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 How to change a packaged service's variable without editing its file?

- A) `export` in `.bashrc`
- B) Impossible
- C) A drop-in `name.service.d/override.conf`
- D) Edit `/usr/lib/systemd/system/`

<details><summary>Answer</summary>

**C.** `systemctl edit` creates it interactively.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Which service does `tick.timer` start?

- A) Any in the directory
- B) `timers.target`
- C) The one in `WantedBy`
- D) `tick.service`

<details><summary>Answer</summary>

**D.** Another one can be set with `Unit=`.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Why is `date +%%s` written in `ExecStart`?

- A) `%` is a systemd specifier
- B) `date` requires it
- C) A typo
- D) To escape the shell

<details><summary>Answer</summary>

**A.** A literal `%` is `%%`.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 What checks an `OnCalendar` expression?

- A) `systemctl verify`
- B) `systemd-analyze calendar`
- C) `crontab -l`
- D) `date -d`

<details><summary>Answer</summary>

**B.** It shows the normalized form and the next run.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🔴 Why did `systemctl mask broken` fail?

- A) The service is running
- B) `daemon-reload` is needed
- C) The unit file already lives in `/etc/systemd/system`
- D) No permissions

<details><summary>Answer</summary>

**C.** A mask is a symlink to `/dev/null` in the same place.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 How long does `stop` wait by default before `SIGKILL`?

- A) 10 seconds
- B) Forever
- C) No wait
- D) 90 seconds

<details><summary>Answer</summary>

**D.** `TimeoutStopUSec=1min 30s`.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 What code did `systemd-analyze verify` return for `Restart=sometimes`?

- A) 0, with a warning
- B) 1
- C) 3
- D) 255

<details><summary>Answer</summary>

**A.** The invalid setting is ignored.
→ [Expert theory](expert.en.md)

</details>

## 13. 🔴 Why does systemd also stop a service's child processes?

- A) It does not
- B) The service lives in its own cgroup
- C) Through `ps`
- D) Through a PID file

<details><summary>Answer</summary>

**B.** That is why `forking` daemons do not get lost.
→ [Expert theory](expert.en.md)

</details>
