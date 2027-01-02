---
title: "Multitenant and upgrades"
lang: en
track: oracle
kind: module
doc: overview
slug: 15-multitenant-and-upgrades
part: 3
levels: [1, 2, 3, 4]
tags: [oracle, multitenant, cdb, pdb, upgrade, patching, release-update]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2027-01-02
---

# Multitenant and upgrades

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

One **CDB** (container database) holds the common metadata and processes, and applications live in **PDB**s, pluggable databases isolated from each other. A PDB is created in seconds from a template, cloned, unplugged and plugged into another CDB. Updates split into quarterly patches (Release Update) and moving to a new release with AutoUpgrade.

## Key ideas

- A CDB holds PDBs
- PDBs are isolated
- Cloning and moving are routine
- A patch and a new release differ
- `COMPATIBLE` is irreversible
- Rehearse the upgrade

## Minimal example

```sql
SELECT SYS_CONTEXT('USERENV', 'CON_NAME') AS container, cdb FROM v$database;
SELECT TO_CHAR(con_id) AS con_id, name, open_mode FROM v$pdbs ORDER BY v$pdbs.con_id;
SELECT version_full FROM v$instance;
```

```text
CONTAINER    CDB
------------ ---
CDB$ROOT     YES

CON_ID NAME                                          OPEN_MODE
------ --------------------------------------------- ------------
2      PDB$SEED                                      READ ONLY
3      FREEPDB1                                      READ WRITE

VERSION_FULL
-----------------
23.26.4.0.0
```

## When you need this

- **Needed:** by administrators and those preparing test databases.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | containers, creating a PDB |
| [2. Advanced](advanced.en.md) | clone, move, users |
| [3. Expert](expert.en.md) | resources, patches and upgrade |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- [Previous module: security](../14-security/overview.en.md)
- [Backup and RMAN](../11-backup-and-rman/overview.en.md)
- [Docker](../../../docker/overview.en.md)
- [CI/CD](../../../cicd/overview.en.md)
- [Track glossary](../../glossary.en.md)
