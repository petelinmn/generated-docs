---
title: "A backup script: advanced"
lang: en
track: linux
kind: recipe
doc: advanced
slug: backup-script
part: 2
tags: [backup, bash, rotation, systemd-timers, restore]
versions: "Ubuntu 26.04, tar, systemd"
status: draft
updated: 2026-12-07
---

# A backup script: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). The same script.

## Errors and locking

The script reports problems distinctly; a second run while the lock is held exits with code 2:

```console
$ backup.sh /srv/missing /var/backups/app; echo "exit=$?"
2026-12-07_07:14:48 ERROR no such directory: /srv/missing
exit=1
$ backup.sh; echo "exit=$?"
/usr/local/bin/backup.sh: line 5: 1: source directory required
exit=1
$ (flock 9; backup.sh /srv/data /var/backups/app; echo "exit=$?") 9>/var/backups/app/.lock
2026-12-07_07:14:48 ERROR another backup is running
exit=2
```

## What makes the script reliable

| Technique | Protects against |
|---|---|
| `${1:?…}` | running without arguments |
| `flock -n` | two backups at once |
| a `.part` file and `mv` | a half-written archive looking complete |
| `trap … EXIT` | debris after a failure |
| `gzip -t` | a damaged stream |
| `sha256sum` | corruption in storage and transfer |
| `chmod 700` | others reading the copies |

A truncated archive really is rejected:

```console
$ head -c 100 "$(ls /var/backups/app/data-*.tar.gz | tail -1)" > /tmp/broken.tar.gz
$ gzip -t /tmp/broken.tar.gz 2>&1 | sed 's/.*gz: //'

unexpected end of file
```

## Scheduling

`/etc/systemd/system/backup.service`:

```ini
[Unit]
Description=Back up /srv/data

[Service]
Type=oneshot
ExecStart=/usr/local/bin/backup.sh /srv/data /var/backups/app 7
Nice=10
IOSchedulingClass=idle
```

`/etc/systemd/system/backup.timer`:

```ini
[Unit]
Description=Daily backup

[Timer]
OnCalendar=*-*-* 02:30
RandomizedDelaySec=15m
Persistent=true

[Install]
WantedBy=timers.target
```

```console
$ systemctl daemon-reload
$ systemctl enable --now backup.timer 2>/dev/null
$ systemctl is-enabled backup.timer
enabled
$ systemctl start backup.service; systemctl show backup.service -p Result
Result=success
$ journalctl -u backup.service -o cat --no-pager | grep created | sed -E 's/[0-9]{4}-[0-9]{2}-[0-9]{2}_[0-9:]+ //; s/[0-9]{8}-[0-9]{6}-[0-9]+/<time>/'
created data-<time>.tar.gz (185 bytes)
```

`Persistent=true` catches up a run missed while the machine was off. Check that the backup keeps happening: `OnFailure=` on the service or monitoring the age of the latest archive.

> ⚠️ Check: `OnFailure=` alerts and the timer firing on schedule were not checked here; the service was started manually.

## An off-site copy

```bash
rsync -a --partial /var/backups/app/ backup@backup-host:/backups/app/
rclone copy /var/backups/app remote:bucket/app
restic -r s3:s3.example.com/bucket backup /srv/data
```

The upload credentials should allow only adding copies, not deleting them; otherwise a compromised server destroys the backups too.

> ⚠️ Check: the upload commands were not run: a remote server or storage is needed.

## Related materials

- [Expert theory](expert.en.md)
- [09 · Bash scripting](../../modules/09-bash-scripting/overview.en.md)
- [14 · Scheduling tasks](../../modules/14-scheduling-tasks/overview.en.md)
- [13 · Storage and disks](../../modules/13-storage-and-disks/overview.en.md)
- [Kubernetes: backups with a CronJob](../../../kubernetes/recipes/cronjob-backup/overview.en.md)

## Sources

- [GNU tar manual](https://www.gnu.org/software/tar/manual/tar.html)
- [flock(1)](https://man7.org/linux/man-pages/man1/flock.1.html)
- [rsync(1)](https://download.samba.org/pub/rsync/rsync.1)
- [systemd.timer(5)](https://www.freedesktop.org/software/systemd/man/latest/systemd.timer.html)
- [restic documentation](https://restic.readthedocs.io/en/stable/)
