---
title: "Practicum: GitLab CI"
lang: en
track: cicd
kind: module
doc: practice
slug: 12-gitlab-ci
part: 2
tags: [ci,cd,gitlab-ci,pipelines,rules,ci-components,review-apps]
versions: "GitLab CI/CD 19.x, GitLab Runner, python:3.12-slim, docker:29"
status: draft
updated: 2026-12-28
---

# Practicum: GitLab CI

🌐 [Русский](practice.ru.md) · **English**

The `.gitlab-ci.yml` file, checking its syntax and running the job scripts in the same images on your computer. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

> Run the blocks from top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments, do not type them. Output is trimmed; identifiers, times and addresses will differ on another machine.

## Part 0. Preparation: the project

```bash
export MSYS_NO_PATHCONV=1      # Git Bash on Windows: do not rewrite paths inside containers
mkdir -p learn-ci12/tests && cd learn-ci12
cat > price.py <<'EOF'
def total(items, discount=0.0):
    subtotal = sum(price * qty for price, qty in items)
    return round(subtotal * (1 - discount), 2)
EOF
cat > tests/test_price.py <<'EOF'
from price import total


def test_total():
    assert total([(10.0, 2)], 0.1) == 18.0
EOF
printf '[pytest]\npythonpath = .\n' > pytest.ini
printf 'pytest\npytest-cov\n' > requirements-dev.txt
```

## Part 1. The pipeline definition

```bash
cat > .gitlab-ci.yml <<'EOF'
workflow:
  rules:
    - if: $CI_PIPELINE_SOURCE == "merge_request_event"
    - if: $CI_COMMIT_BRANCH && $CI_OPEN_MERGE_REQUESTS
      when: never
    - if: $CI_COMMIT_BRANCH
    - if: $CI_COMMIT_TAG

stages: [lint, test]

default:
  image: python:3.12-slim
  interruptible: true

lint:
  stage: lint
  script:
    - pip install ruff==0.17.6
    - ruff check .
    - ruff format --check .

test:
  stage: test
  script:
    - pip install -r requirements-dev.txt
    - pytest -q --junitxml=report.xml --cov=price --cov-fail-under=90
  artifacts:
    when: always
    reports:
      junit: report.xml
    expire_in: 1 week
EOF
docker run --rm -i python:3.12-slim sh -c 'pip install -q pyyaml >/dev/null 2>&1; python -c "import sys, yaml; d = yaml.safe_load(sys.stdin); print(\"stages:\", d[\"stages\"]); print(\"jobs:\", [k for k, v in d.items() if isinstance(v, dict) and \"script\" in v])"' < .gitlab-ci.yml
```

```text
stages: ['lint', 'test']
jobs: ['lint', 'test']
```

## Part 2. The job scripts locally

This checks the commands of the jobs, not the rules, cache and artifacts of GitLab.

```bash
tar -cf - . | docker run -i --rm python:3.12-slim sh -c 'mkdir -p /builds/shop && cd /builds/shop && tar xf - && pip install -q ruff==0.17.6 2>/dev/null && ruff check . && ruff format --check .'; echo "lint exit=$?"
tar -cf - . | docker run -i --rm python:3.12-slim sh -c 'mkdir -p /builds/shop && cd /builds/shop && tar xf - && pip install -q -r requirements-dev.txt 2>/dev/null && pytest -q --cov=price --cov-fail-under=90 -p no:cacheprovider'; echo "test exit=$?"
```

```text
All checks passed!
2 files already formatted
lint exit=0
.                                                                        [100%]
================================ tests coverage ================================
_______________ coverage: platform linux, python 3.12.16-final-0 _______________

Name       Stmts   Miss  Cover
------------------------------
price.py       3      0   100%
------------------------------
TOTAL          3      0   100%
Required test coverage of 90% reached. Total coverage: 100.00%
1 passed in 0.04s
test exit=0
```

## Part 3. A real pipeline

⚠️ Check: the pipeline was not run on GitLab while the practicum was written. Create a test project, push the folder to it and open Build → Pipelines; syntax and rules are checked in Build → Pipeline editor.

## Cleaning up

```bash
cd .. && rm -rf learn-ci12
```

## Related materials

- [Module overview](overview.en.md)
- [Basics](basics.en.md)
- [Exercises](exercises.en.md)
