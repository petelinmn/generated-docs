---
title: "Multitenant and upgrades: expert theory"
lang: en
track: oracle
kind: module
doc: expert
slug: 15-multitenant-and-upgrades
part: 3
tags: [oracle, multitenant, cdb, pdb, upgrade, patching, release-update]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Multitenant and upgrades: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## Resources

A new PDB:

```sql
CREATE PLUGGABLE DATABASE learnpdb ADMIN USER pdbadmin IDENTIFIED BY <password>
  FILE_NAME_CONVERT = ('pdbseed', 'learnpdb');
ALTER PLUGGABLE DATABASE learnpdb OPEN;
SELECT name, open_mode FROM v$pdbs WHERE name = 'LEARNPDB';
```

```sql
ALTER SESSION SET CONTAINER = learnpdb;
ALTER SYSTEM SET cpu_count = 1;
SELECT name, value, ispdb_modifiable FROM v$parameter WHERE name IN ('cpu_count', 'sga_target', 'compatible') ORDER BY name;
ALTER SESSION SET CONTAINER = CDB$ROOT;
```

```text
Session altered.

System altered.

NAME                                          VALUE                ISPDB
--------------------------------------------- -------------------- -----
compatible                                    23.6.0               FALSE
cpu_count                                     1                    TRUE
sga_target                                    0                    TRUE

Session altered.
```

`ISPDB_MODIFIABLE = TRUE` means the parameter can be set in a PDB. CPU and memory between PDBs are shared by Resource Manager plans.

`COMPATIBLE` sets which on-disk formats are allowed; after raising it the old value cannot be restored.

## Versions and patches

```sql
SELECT SYS_CONTEXT('USERENV', 'CON_NAME') AS container, cdb FROM v$database;
SELECT TO_CHAR(con_id) AS con_id, name, open_mode FROM v$pdbs ORDER BY v$pdbs.con_id;
SELECT version_full FROM v$instance;
```

```sql
SELECT comp_id, version, status FROM dba_registry WHERE comp_id IN ('CATALOG', 'CATPROC') ORDER BY comp_id;
```

```text
COMP_ID                        VERSION                        STATUS
------------------------------ ------------------------------ ----------
CATALOG                        23.0.0.0.0                     VALID
CATPROC                        23.0.0.0.0                     VALID
```

| What | How often | Tool |
|---|---|---|
| Release Update (a patch) | quarterly | `opatch`, then `datapatch` |
| a new release | by the support plan | AutoUpgrade |
| moving a PDB to a new release | as needed | unplug/plug, `autoupgrade` |

```text
java -jar autoupgrade.jar -config upgrade.cfg -mode analyze
java -jar autoupgrade.jar -config upgrade.cfg -mode deploy
```

> ⚠️ Verify: patching and AutoUpgrade were not run here; the order is described from the documentation.

## Preparing an upgrade

Check the support of applications and drivers, run `analyze`, save query plans (SQL Plan Management), have a backup and a guaranteed restore point, rehearse on a copy, measure the load before and after.

## Clean up

```sql
ALTER PLUGGABLE DATABASE learnmoved CLOSE IMMEDIATE;
DROP PLUGGABLE DATABASE learnmoved INCLUDING DATAFILES;
ALTER PLUGGABLE DATABASE learnpdb CLOSE IMMEDIATE;
DROP PLUGGABLE DATABASE learnpdb INCLUDING DATAFILES;
SELECT name FROM v$pdbs ORDER BY con_id;
```

```text
ALTER PLUGGABLE DATABASE learnmoved CLOSE IMMEDIATE
*
ERROR at line 1:
ORA-65011: Pluggable database LEARNMOVED does not exist.
Help: https://docs.oracle.com/error-help/db/ora-65011/

DROP PLUGGABLE DATABASE learnmoved INCLUDING DATAFILES
*
ERROR at line 1:
ORA-65011: Pluggable database LEARNMOVED does not exist.
Help: https://docs.oracle.com/error-help/db/ora-65011/

Pluggable database altered.

Pluggable database dropped.

NAME
---------------------------------------------
PDB$SEED
FREEPDB1
LEARNCLONE
```

## Reference

| Command | Action |
|---|---|
| `CREATE PLUGGABLE DATABASE … ADMIN USER` | from the seed |
| `… FROM pdb` | a clone |
| `ALTER PLUGGABLE DATABASE … OPEN`, `CLOSE` | open, close |
| `… SAVE STATE` | open after a restart |
| `… UNPLUG INTO` | unplug |
| `… USING 'file.xml'` | plug in |
| `DROP PLUGGABLE DATABASE … INCLUDING DATAFILES` | drop with files |
| `ALTER SESSION SET CONTAINER` | change container |

| Level | Shared or own |
|---|---|
| processes, SGA, redo | shared by the CDB |
| application dictionary, users, data | own in a PDB |
| undo | usually own in a PDB (local undo) |

## Gotchas

### Gotcha 1. A PDB is closed after a restart

Without `SAVE STATE` it has to be opened by hand.

### Gotcha 2. `DROP … INCLUDING DATAFILES`

Removes the files for good.

### Gotcha 3. Edition limits

The number of PDBs depends on edition and licence: Enterprise Edition without the Multitenant option allows a limited number, Free has limits too.

## Code review checklist

- [ ] The application connects to the service of its PDB
- [ ] The PDB state is saved
- [ ] Clones with personal data are masked
- [ ] There is a backup and a restore point before an upgrade
- [ ] The upgrade is rehearsed
- [ ] `datapatch` is run after a patch

## Interview questions

**1. What are CDB and PDB?**

<details><summary>Answer</summary>

A container and the pluggable databases in it.

</details>

**2. What is the seed?**

<details><summary>Answer</summary>

A template for new PDBs.

</details>

**3. A common against a local user?**

<details><summary>Answer</summary>

In all containers against one.

</details>

**4. How to move a PDB?**

<details><summary>Answer</summary>

Unplug and plug, or a remote clone.

</details>

**5. Trick: is redo shared by PDBs?**

<details><summary>Answer</summary>

Yes, one per CDB.

</details>

**6. What is `SAVE STATE`?**

<details><summary>Answer</summary>

Remembering the open mode.

</details>

**7. Release Update against upgrade?**

<details><summary>Answer</summary>

A patch within a release against moving to a new one.

</details>

**8. What is AutoUpgrade?**

<details><summary>Answer</summary>

A tool that analyses and performs an upgrade.

</details>

**9. Why `COMPATIBLE`?**

<details><summary>Answer</summary>

It controls formats; it cannot be lowered.

</details>

**10. How to keep plans through an upgrade?**

<details><summary>Answer</summary>

SQL Plan Management.

</details>

## Cheat sheet

```text
ALTER SESSION SET CONTAINER = pdb;
CREATE PLUGGABLE DATABASE ... [FROM ... | USING ...]
OPEN; SAVE STATE
patch: opatch + datapatch
upgrade: autoupgrade analyze -> deploy
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [Multitenant Administrator's Guide](https://docs.oracle.com/en/database/oracle/oracle-database/26/multi/index.html)
- [Database Upgrade Guide](https://docs.oracle.com/en/database/oracle/oracle-database/26/upgrd/index.html)
