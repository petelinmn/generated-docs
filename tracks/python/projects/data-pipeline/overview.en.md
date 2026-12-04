---
title: "Project: an ETL pipeline"
lang: en
track: python
kind: project
doc: overview
slug: data-pipeline
part: 2
tags: [etl, pandas, polars, data-analysis, testing]
status: draft
updated: 2026-12-04
---

# Project: an ETL pipeline

🌐 [Русский](overview.ru.md) · **English**

> We build a pipeline that loads a CSV of sales, cleans the data, computes metrics and saves a report. It reinforces files, data analysis, types and testing.

**Uses modules:** [11 · Files and I/O](../../modules/11-files-and-io/overview.en.md), [09 · Type hints](../../modules/09-type-hints/overview.en.md), [12 · Testing with pytest](../../modules/12-testing-pytest/overview.en.md), [21 · Data analysis](../../modules/21-data-analysis/overview.en.md)  
**Helpful materials:** [Pydantic](../../libraries/pydantic/overview.en.md), [structlog](../../libraries/structlog/overview.en.md), [tenacity](../../libraries/tenacity/overview.en.md), [Recipe: logging setup](../../recipes/logging-setup/overview.en.md)  
**Time:** ~6–8 h

## Requirements

### Mandatory

- Input: a CSV `sales.csv` (`order_id`, `date`, `region`, `amount`, `status`); output: `report.json` and `daily.csv`.
- The stages `extract` → `transform` → `load` are separate functions with no hidden state.
- Cleaning: duplicates by `order_id`, empty amounts, wrong dates and statuses (the report states the number of rejected rows by reason).
- Metrics: revenue by region and by day, average order value; the result is deterministic.
- `pytest` tests on small tables for each stage; run as the command `python -m pipeline`.

### Extra

- Row validation with a Pydantic model.
- Processing the file in chunks (`chunksize`) for big data.
- An idempotent run: a repeat does not duplicate the result.
- Structured stage logs with row counts.

## Architecture

```mermaid
flowchart LR
    IN[(sales.csv)] --> E[extract]
    E --> T[transform: clean + aggregate]
    T --> L[load]
    L --> R[(report.json)]
    L --> D[(daily.csv)]
    T --> Q[rejected rows by reason]
    Q --> R
```

Each stage takes and returns a table, so it is easy to test on a small example.

## Stages

1. Generate a test `sales.csv` with dirty rows.
2. `extract`: reading with explicit types and date parsing.
3. `transform`: cleaning with a count of rejected rows; aggregations.
4. `load`: writing the report and `daily.csv` (atomically).
5. Command-line run and parameters (input, output).
6. Tests of each stage on small tables.
7. Extra: Pydantic, chunks, idempotency, logs.
8. A README describing the data format.

## Definition of done

- `uv run pytest` passes; the tests do not read the user's real files.
- Two runs on the same input give identical files.
- Accepted plus rejected rows equal the number of input rows.
- Data and results are not committed (`.gitignore`).

## Hints

<details><summary>Stuck on stage 3</summary>

Count the rejection reasons with a mask: `bad_amount = df["amount"].isna()`; then drop them and count `bad_amount.sum()` ([21 · Data analysis](../../modules/21-data-analysis/overview.en.md)). Duplicates — `df.duplicated("order_id")`.

</details>

## Solution

Your code goes to [src/](src/).
