---
title: "A backup script: expert"
lang: en
track: linux
kind: recipe
doc: expert
slug: backup-script
part: 2
tags: [backup, bash, rotation, systemd-timers, restore]
versions: "Ubuntu 26.04, tar, systemd"
status: draft
updated: 2026-12-07
---

# A backup script: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md).

## Backup strategies

| Type | What is copied | Restore |
|---|---|---|
| Full | everything | one archive |
| Incremental | changes since the previous copy | full + the whole chain |
| Differential | changes since the full | full + one |
| Hard-link snapshots | changes, looking like a full copy | any directory |
| Block deduplication | unique blocks | any version |

Snapshots with `rsync --link-dest`: unchanged files are hard links and take no space.

```console
$ mkdir -p /var/backups/snap
$ rsync -a /srv/data/ /var/backups/snap/day1/
$ echo changed > /srv/data/a.txt
$ rsync -a --link-dest=/var/backups/snap/day1 /srv/data/ /var/backups/snap/day2/
$ cat /var/backups/snap/day1/a.txt /var/backups/snap/day2/a.txt
one
changed
$ stat -c '%h %n' /var/backups/snap/day2/a.txt /var/backups/snap/day2/sub/b.txt
1 /var/backups/snap/day2/a.txt
2 /var/backups/snap/day2/sub/b.txt
```

A link count of 2 for `b.txt` means both snapshots share one file.

## Consistency

Copying files of a running program yields a torn state: some files old, some new. Solutions: the native dump (`pg_dump`), a file system or volume snapshot (LVM, ZFS, btrfs) copied from, or stopping the application during the copy. RPO is how much data may be lost (it sets the frequency), RTO is how fast you must recover (it sets the format and storage).

> ⚠️ Check: LVM/ZFS/btrfs snapshots were not checked here.

## Gotchas

**Absolute paths:** `tar` strips the leading `/` and warns; the archive holds `srv/data`.

```console
$ tar -czf /tmp/abs.tar.gz /srv/data 2>&1 | head -1
tar: Removing leading `/' from member names
$ tar -tzf /tmp/abs.tar.gz | head -1
srv/data/
```

- **A file changed while being read:** `tar` exits with code 1 and `set -e` aborts the script.
- **`find … -mtime +7`** may delete every copy if backups have not been made for a while; rotation by count is safer.
- **Sparse files, ACLs and xattrs** are not preserved without `--sparse`, `--acls`, `--xattrs`.
- **A trailing slash in `rsync src/`** means "the contents", without it the directory itself.
- **Encryption:** off-site copies with secrets must be encrypted and the key kept separately.

## Alternatives

- **restic, BorgBackup** have deduplication, encryption and repository checks.
- **rsnapshot** offers ready-made `rsync` snapshots.
- **A cloud provider's backup** is simple but also needs restore testing.
- **Replication is not a backup:** deletion replicates too.

## Interview questions

<details><summary>1. Why `tar -C`?</summary>

So the paths in the archive are relative.

→ [basics](basics.en.md#one-command)

</details>

<details><summary>2. How to make sure a backup is usable?</summary>

Restore it elsewhere and compare.

→ [basics](basics.en.md#restoring)

</details>

<details><summary>3. Why write to a temporary file?</summary>

So a half-written archive does not look complete.

→ [advanced](advanced.en.md#what-makes-the-script-reliable)

</details>

<details><summary>4. What does `flock -n` do?</summary>

Prevents a second simultaneous backup.

→ [advanced](advanced.en.md#what-makes-the-script-reliable)

</details>

<details><summary>5. Why `Persistent=true`?</summary>

To run a missed job.

→ [advanced](advanced.en.md#scheduling)

</details>

<details><summary>6. What is the 3-2-1 rule?</summary>

Three copies, two media types, one off site.

→ [advanced](advanced.en.md#an-off-site-copy)

</details>

<details><summary>7. How do incremental and differential differ?</summary>

The former stores changes since the previous copy, the latter since the last full one.

→ [expert](expert.en.md#backup-strategies)

</details>

<details><summary>8. What are RPO and RTO?</summary>

Acceptable data loss and acceptable recovery time.

→ [expert](expert.en.md#consistency)

</details>

<details><summary>9. Why not just copy a DBMS's files?</summary>

The copy may be inconsistent.

→ [expert](expert.en.md#consistency)

</details>

<details><summary>10. Does replication replace backups?</summary>

No.

→ [expert](expert.en.md#alternatives)

</details>


## Related materials

- [Quiz](quiz.en.md)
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
