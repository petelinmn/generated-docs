---
title: "CI for a Python project: expert"
lang: en
track: cicd
kind: recipe
doc: expert
slug: ci-for-python-app
part: 2
tags: [cicd, github-actions, python, uv, pytest, ruff]
versions: "uv 0.13.13, Python 3.15 and 3.14, actionlint 1.7.12"
status: draft
updated: 2026-12-08
---

# CI for a Python project: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Matrix, services, edge cases and publishing.

## Another Python version locally

```console
$ uv run --python 3.14 python -c "import sys; print(sys.version_info[:2])"
(3, 14)
$ uv run --python 3.14 pytest -q
2 passed in 0.01s
```

uv downloads a missing interpreter by itself. The project environment is recreated for the chosen version.

## Not a single test

```console
$ uv run pytest -q -k nothing
2 deselected in 0.01s
$ echo $?
5
```

pytest returns 5 and the job fails. That guards against a mistyped filter or a renamed test folder. Do not swallow code 5 without a reason.

## Integration tests with PostgreSQL

`.github/workflows/integration.yml`:

```yaml
name: integration
on: pull_request
jobs:
  db:
    runs-on: ubuntu-latest
    services:
      postgres:
        image: postgres:17-alpine
        env:
          POSTGRES_PASSWORD: ci-only-password
        ports: ['5432:5432']
        options: >-
          --health-cmd pg_isready --health-interval 5s
          --health-timeout 3s --health-retries 10
    steps:
      - uses: actions/checkout@v7
      - uses: astral-sh/setup-uv@v10.4.2
      - run: uv run --locked pytest -m integration
        env:
          DATABASE_URL: postgresql://postgres:ci-only-password@localhost:5432/postgres
```

`--health-cmd` holds the steps until the database is ready. The password is throwaway and exists only inside the job; real servers need secrets. Declare the `integration` marker in `pyproject.toml`, otherwise `--strict-markers` stops the run.

## Build and publish

```console
$ uv build
Successfully built dist/pricing-0.1.0.tar.gz
Successfully built dist/pricing-0.1.0-py3-none-any.whl
```

`.github/workflows/publish.yml`:

```yaml
name: publish
on:
  release:
    types: [published]
jobs:
  build:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - uses: astral-sh/setup-uv@v10.4.2
      - run: uv build
      - uses: actions/upload-artifact@v7
        with:
          name: dist
          path: dist/
  pypi:
    needs: build
    runs-on: ubuntu-latest
    environment: pypi
    permissions:
      id-token: write
    steps:
      - uses: actions/download-artifact@v8
        with:
          name: dist
          path: dist
      - uses: astral-sh/setup-uv@v10.4.2
      - run: uv publish
```

The publishing job gets only `id-token: write`, does not check out the repository and uploads exactly what `build` produced. PyPI must have a Trusted Publisher configured for this repository, workflow and environment.

## Alternatives and trade-offs

| Choice | Gain | Cost |
|---|---|---|
| uv | one command, fast locking | one more tool |
| pip + `setup-python` | the standard set | no lock file out of the box |
| tox or nox | the same matrix locally and in CI | an extra layer |
| Version matrix | early discovery of incompatibilities | many times the minutes |
| mypy in its own job | the cause shows sooner | the environment is installed again |

> ⚠️ Check: the workflows were not run on GitHub; the `setup-uv` cache, the PostgreSQL service container, annotations in the interface and Trusted Publishing follow the documentation.

## Interview questions

<details><summary>1. Why commit `uv.lock`?</summary>

To get the same versions everywhere.

→ [basics](basics.en.md#locally-first)

</details>

<details><summary>2. Why not `setup-uv@v10`?</summary>

There is no such tag.

→ [basics](basics.en.md#the-workflow)

</details>

<details><summary>3. How do `--locked` and `--frozen` differ?</summary>

`--locked` checks freshness.

→ [advanced](advanced.en.md#an-outdated-lock-file)

</details>

<details><summary>4. What does `--cov-fail-under` do?</summary>

Fails the run on low coverage.

→ [advanced](advanced.en.md#coverage-and-reports)

</details>

<details><summary>5. What does pytest exit code 5 mean?</summary>

No tests were collected.

→ [expert](expert.en.md#not-a-single-test)

</details>

<details><summary>6. Why `--health-cmd`?</summary>

To wait for the service.

→ [expert](expert.en.md#integration-tests-with-postgresql)

</details>

<details><summary>7. Why does the publish job skip checkout?</summary>

It uploads prepared artifacts.

→ [expert](expert.en.md#build-and-publish)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [04 · Build and test](../../modules/04-build-and-test/overview.en.md)
- [09 · Quality gates](../../modules/09-quality-gates/overview.en.md)
- [Python packaging and uv](../../../python/modules/16-packaging/overview.en.md)
- [pytest](../../../python/modules/12-testing-pytest/overview.en.md)
- [pre-commit](../../tools/pre-commit/overview.en.md)

## Sources

- [uv in GitHub Actions](https://docs.astral.sh/uv/guides/integration/github/)
- [uv locking and syncing](https://docs.astral.sh/uv/concepts/projects/sync/)
- [setup-uv](https://github.com/astral-sh/setup-uv/blob/v10.4.2/README.md)
- [pytest exit codes](https://docs.pytest.org/en/stable/reference/exit-codes.html)
- [PostgreSQL service containers](https://docs.github.com/en/actions/tutorials/use-containerized-services/create-postgresql-service-containers)
- [PyPI Trusted Publishers](https://docs.pypi.org/trusted-publishers/using-a-publisher/)
