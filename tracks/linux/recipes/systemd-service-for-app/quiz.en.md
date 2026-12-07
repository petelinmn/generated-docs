---
title: "Quiz: A systemd service for an application"
lang: en
track: linux
kind: recipe
doc: quiz
slug: systemd-service-for-app
part: 2
tags: [systemd, service, deployment, journald]
versions: "Ubuntu 26.04, systemd, Python 3"
status: draft
updated: 2026-12-07
---

# Quiz: A systemd service for an application

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Which section does `enable` need?

- A) `[Timer]`
- B) `[Install]`
- C) `[Unit]`
- D) `[Service]`

<details><summary>Answer</summary>

**B.** It holds `WantedBy=`.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Where to read a service's logs?

- A) `systemctl log`
- B) `dmesg`
- C) `journalctl -u name`
- D) `/var/log/systemd.txt`

<details><summary>Answer</summary>

**C.** stdout goes to the journal.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Where to put your own unit file?

- A) `/usr/lib/systemd/system`
- B) `/var/lib/systemd`
- C) `/etc/init.d`
- D) `/etc/systemd/system`

<details><summary>Answer</summary>

**D.** `/usr/lib` is for packages.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 How should an app run under systemd?

- A) In the foreground
- B) As a double-forked daemon
- C) Through nohup
- D) In tmux

<details><summary>Answer</summary>

**A.** systemd manages the process.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 `Restart=on-failure`, the program exits 0. What happens?

- A) The server reboots
- B) No restart
- C) It restarts
- D) It becomes failed

<details><summary>Answer</summary>

**B.** Use `Restart=always` for that.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 A service is `failed` after many restarts. What is needed after the fix?

- A) `disable`
- B) Delete the journal
- C) `reset-failed` and `start`
- D) A reboot

<details><summary>Answer</summary>

**C.** It resets the start limit counter.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 How to change a packaged unit?

- A) Edit in `/usr/lib`
- B) Remove the package
- C) Not possible
- D) A drop-in via `systemctl edit`

<details><summary>Answer</summary>

**D.** A package update overwrites `/usr/lib`.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What does `MemoryMax=` limit?

- A) Memory of all the service's processes
- B) Only the main process
- C) Journal size
- D) Disk

<details><summary>Answer</summary>

**A.** It is a cgroup limit.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 `ExecStart=/usr/bin/app > /var/log/app.log` results in:

- A) A duplicated log
- B) `>` and the path passed to the program as arguments
- C) A redirection
- D) A systemd syntax error

<details><summary>Answer</summary>

**B.** There is no shell; use `StandardOutput=`.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 The app needs the network at start. What to set?

- A) `Type=oneshot`
- B) `RestartSec=0`
- C) `Wants=` and `After=network-online.target`
- D) Only `After=network.target`

<details><summary>Answer</summary>

**C.** The app should still retry connections.
→ [Expert theory](expert.en.md)

</details>
