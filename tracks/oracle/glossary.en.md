---
title: "Glossary: Oracle Database"
lang: en
track: oracle
kind: track
doc: glossary
slug: oracle
tags: [glossary]
versions: ""
status: draft
updated: 2026-12-16
---

# Glossary: Oracle Database

🌐 [Русский](glossary.ru.md) · **English**

## Instance

<!-- match: instance -->

The SGA memory and background processes that work with the database files. [Read more](modules/01-architecture/basics.en.md)

## PDB

<!-- match: PDB, pluggable database -->

A pluggable database inside a container database (CDB): its own users, objects and dictionary. [Read more](modules/01-architecture/basics.en.md)

## SGA

<!-- match: SGA, system global area -->

The shared memory of the instance: block cache, Shared Pool, redo buffer. [Read more](modules/01-architecture/advanced.en.md)

## PGA

<!-- match: PGA, program global area -->

Private memory of a server process: sorts, hash tables, session state. [Read more](modules/01-architecture/advanced.en.md)

## Shared Pool

<!-- match: Shared Pool -->

The part of the SGA with parsed statements, plans and the dictionary cache. [Read more](modules/01-architecture/expert.en.md)

## High water mark

<!-- match: high water mark -->

The point up to which a segment has ever been filled; a full scan reads up to it. [Read more](modules/01-architecture/expert.en.md)

## Tablespace

<!-- match: tablespace, tablespaces -->

Logical storage made of data files that holds segments. [Read more](modules/01-architecture/basics.en.md)

## ROWID

<!-- match: ROWID -->

The physical address of a row: file, block, position in the block. [Read more](modules/01-architecture/basics.en.md)

## Sequence

<!-- match: sequence, sequences -->

An object that hands out unique numbers; it is not rolled back and allows gaps. [Read more](modules/02-tables-and-data-types/advanced.en.md)

## Undo

<!-- match: undo -->

Previous values of changed data: for rollback and consistent reads. [Read more](modules/03-transactions-and-undo/expert.en.md)

## SCN

<!-- match: SCN, system change number -->

A monotonic number that orders changes and defines the snapshot of a query. [Read more](modules/03-transactions-and-undo/expert.en.md)

## Write skew

<!-- match: write skew -->

Two transactions read common data and change different rows, together breaking a rule. [Read more](modules/03-transactions-and-undo/expert.en.md)

## Partition pruning

<!-- match: partition pruning -->

Reading only the partitions that match the condition on the partitioning key. [Read more](modules/08-partitioning/basics.en.md)

## Redo log

<!-- match: redo log -->

The log of changes, written before the data itself and needed for recovery. [Read more](modules/09-redo-and-recovery/basics.en.md)

## Checkpoint

<!-- match: ~checkpoint -->

A mark up to which changed blocks are already written to disk. [Read more](modules/09-redo-and-recovery/advanced.en.md)

## Wait event

<!-- match: wait event, wait events -->

A named reason why a session is not on CPU: a block read, a lock, a redo write. [Read more](modules/10-performance-diagnostics/basics.en.md)

## AWR

<!-- match: AWR, ASH -->

Statistics snapshots (AWR) and per-second samples of active sessions (ASH); they need the Diagnostics Pack licence. [Read more](modules/10-performance-diagnostics/advanced.en.md)

## RMAN

<!-- match: =RMAN -->

Recovery Manager, the built-in tool for physical backup and recovery of a database. [Read more](modules/11-backup-and-rman/basics.en.md)

## Data Pump

<!-- match: Data Pump, `expdp`, `impdp` -->

Server-side logical export and import of objects and data. [Read more](modules/11-backup-and-rman/expert.en.md)

## Standby database

<!-- match: ~standby -->

A reserve database that receives and applies the redo of the primary. [Read more](modules/12-data-guard/basics.en.md)

## RAC

<!-- match: =RAC, Real Application Clusters -->

Several instances on different servers working with one database. [Read more](modules/13-rac-and-availability/basics.en.md)

## VPD

<!-- match: =VPD, Virtual Private Database -->

A policy with which the database adds an access condition to a query itself. [Read more](modules/14-security/advanced.en.md)
