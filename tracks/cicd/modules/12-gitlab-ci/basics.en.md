---
title: "GitLab CI/CD: basics"
lang: en
track: cicd
kind: module
doc: basics
slug: 12-gitlab-ci
part: 2
tags: [ci,cd,gitlab-ci,pipelines,rules,ci-components,review-apps]
versions: "GitLab CI/CD 19.x, GitLab Runner, python:3.12-slim, docker:29"
status: draft
updated: 2026-12-04
---

# GitLab CI/CD: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [03 · GitHub Actions basics](../03-github-actions-basics/basics.en.md) and [04 · Build and test in CI](../04-build-and-test/basics.en.md). GitLab itself was not run in this module: the gitlab-ci-local runner is not available in the generation environment. So every `.gitlab-ci.yml` was checked against GitLab's official JSON schema (`ci.json` from the gitlab-org/gitlab repository, the same file GitLab's editor uses), and the job scripts were run in the same images with `docker run`. The semantics (which jobs `rules` put into a pipeline) are described from the GitLab 19.x documentation. The example is the `shop` project from module 04.

## Where the pipeline lives

- The `.gitlab-ci.yml` file at the repository root (the path can be changed in project settings).
- A pipeline is created on an event: a push, a merge request, a tag, a schedule, a button, the API, a trigger; the source is in the `$CI_PIPELINE_SOURCE` variable (`push`, `merge_request_event`, `schedule`, `web`, `api`, `trigger`, …).
- Jobs are run by **GitLab Runner** — an agent on a machine or in Kubernetes. The executor decides where a job runs: `docker`, `kubernetes`, `docker-autoscaler`, `instance`; `shell`, `ssh` and others are in maintenance mode.
- The pipeline editor (Build → Pipeline editor) and CI Lint check the syntax before a commit; from the terminal — `glab ci lint`.

## Stages and jobs

The full pipeline for `shop`:

```yaml
workflow:
  rules:
    - if: $CI_PIPELINE_SOURCE == "merge_request_event"
    - if: $CI_COMMIT_BRANCH && $CI_OPEN_MERGE_REQUESTS
      when: never
    - if: $CI_COMMIT_BRANCH
    - if: $CI_COMMIT_TAG

stages: [lint, test, build, deploy]

default:
  image: python:3.12-slim
  interruptible: true

variables:
  PIP_CACHE_DIR: "$CI_PROJECT_DIR/.cache/pip"

.python:
  cache:
    key:
      files: [requirements-dev.txt]
    paths: [.cache/pip]
  before_script:
    - pip install -r requirements-dev.txt

lint:
  stage: lint
  script:
    - pip install ruff==0.17.6
    - ruff check .
    - ruff format --check .

test:
  stage: test
  extends: .python
  script:
    - pytest -q --junitxml=report.xml --cov=price --cov-fail-under=90
  artifacts:
    when: always
    reports:
      junit: report.xml
    expire_in: 1 week

build-image:
  stage: build
  image: docker:29-cli
  services: [docker:29-dind]
  variables:
    DOCKER_TLS_CERTDIR: "/certs"
  rules:
    - if: $CI_COMMIT_BRANCH == $CI_DEFAULT_BRANCH
    - if: $CI_COMMIT_TAG
  script:
    - echo "$CI_REGISTRY_PASSWORD" | docker login -u "$CI_REGISTRY_USER" --password-stdin "$CI_REGISTRY"
    - docker build -t "$CI_REGISTRY_IMAGE:$CI_COMMIT_SHORT_SHA" .
    - docker push "$CI_REGISTRY_IMAGE:$CI_COMMIT_SHORT_SHA"

deploy-production:
  stage: deploy
  rules:
    - if: $CI_COMMIT_TAG
      when: manual
  environment:
    name: production
    url: https://example.com
  resource_group: production
  script:
    - echo "deploy $CI_REGISTRY_IMAGE:$CI_COMMIT_SHORT_SHA"
```

- `stages` sets the order: `lint` → `test` → `build` → `deploy`. Jobs of one stage run in parallel; the next stage starts when all jobs of the previous one succeed.
- A job is any top-level key except the reserved ones (`stages`, `workflow`, `default`, `variables`, `include`, …). A key with a dot (`.python`) is a hidden job: it does not run and is used as a template through `extends`.
- `default` copies `image` and `interruptible` into all jobs that do not set them.
- `script` is shell commands; a job fails on the first command with a non-zero exit code.
- `interruptible: true` lets GitLab cancel an outdated pipeline when a new commit arrives in the same branch.

## Rules

`rules` is a list of conditions; they are checked **in order until the first match**:

- a matching rule without `when` — the job is added with `when: on_success`;
- a matching rule with `when: never` — the job is not added;
- `when: manual` — the job waits for a button (`allow_failure: false` if `manual` is set inside `rules`);
- none matches — the job is not added.

In the example `build-image` runs only on the default branch and on tags, `deploy-production` — only on tags and manually. Conditions are written with variables: `$CI_COMMIT_BRANCH == $CI_DEFAULT_BRANCH`, `$CI_COMMIT_TAG`, `$CI_PIPELINE_SOURCE == "merge_request_event"`. Besides `if` there are `changes` (files changed) and `exists` (a file exists in the repository).

## workflow:rules and duplicate pipelines

`workflow:rules` decide whether to create a pipeline at all; `when` in them can only be `always` or `never`. Without them a push to a branch with an open merge request creates **two** pipelines: a branch pipeline and a merge request pipeline. The first three rules of the example are a template from the GitLab documentation:

1. an MR event — the pipeline is needed;
2. a push to a branch that has an open MR (`$CI_OPEN_MERGE_REQUESTS`) — not needed, the MR pipeline replaces it;
3. other pushes to branches — needed.

The fourth rule adds pipelines for tags.

## Variables

| Kind | Where they are set | Examples |
|---|---|---|
| Predefined | GitLab | `CI_COMMIT_BRANCH`, `CI_COMMIT_TAG`, `CI_COMMIT_SHORT_SHA`, `CI_DEFAULT_BRANCH`, `CI_REGISTRY_IMAGE`, `CI_PROJECT_DIR` |
| In `.gitlab-ci.yml` | `variables:` globally or in a job | `PIP_CACHE_DIR` |
| Project, group, instance CI/CD variables | Settings → CI/CD → Variables | secrets, addresses |

CI/CD variable flags:

- **Masked** — the value is hidden in the log; requirements: a single line without spaces, at least 8 characters. Masking does not guarantee the value cannot be extracted.
- **Protected** — the variable is available only to pipelines of protected branches and tags: an MR from a feature branch does not get it.
- **Hidden** — the value is not shown in settings either; it can be chosen only at creation.

`CI_REGISTRY_USER` and `CI_REGISTRY_PASSWORD` give access to the project registry for the duration of the job (the password equals `CI_JOB_TOKEN`).

## Cache and artifacts

| | `cache` | `artifacts` |
|---|---|---|
| Why | speed up (dependencies, `.cache/pip`) | pass a result on and keep it |
| Guarantee | none: it may not be found | yes |
| Between pipelines | yes, by key | no (download only) |
| Into later stages | — | downloaded automatically |
| Lifetime | runner policy | `expire_in` (instance setting by default) |

`cache.key.files` builds the key from file contents (up to 10): `requirements-dev.txt` changed — a new cache. `artifacts:reports:junit` is always uploaded regardless of the job result, and GitLab shows failed tests right in the merge request.

## Checking

The configuration against GitLab's JSON schema:

```python
# validate.py
"""Validate .gitlab-ci.yml files against GitLab's published JSON schema."""
import json
import sys

import jsonschema
import yaml


class Loader(yaml.SafeLoader):
    pass


# GitLab's custom tag; keep it as a list so the schema sees a plain value
Loader.add_constructor("!reference", lambda loader, node: loader.construct_sequence(node))

schema = json.load(open("schema/ci.json", encoding="utf-8"))
validator = jsonschema.Draft7Validator(schema)
for path in sys.argv[1:]:
    doc = yaml.load(open(path, encoding="utf-8"), Loader=Loader)
    errors = sorted(validator.iter_errors(doc), key=lambda e: list(e.absolute_path))
    print(f"{path}: {'OK' if not errors else f'{len(errors)} error(s)'}")
    for e in errors[:3]:
        where = "/".join(map(str, e.absolute_path)) or "<root>"
        print(f"  {where}: {e.message[:110]}")
```

```console
$ python validate.py .gitlab-ci.yml
.gitlab-ci.yml: OK
```

The `lint` and `test` scripts in the same `python:3.12-slim` image (files are copied into the container, the way the runner clones the repository into `/builds/…`):

```console
$ tar -cf - . | docker run -i --rm python:3.12-slim sh -c 'mkdir -p /builds/shop && cd /builds/shop && tar xf - && …'
== lint
All checks passed!
2 files already formatted
exit=0
== test
....                                                                     [100%]
Name       Stmts   Miss  Cover
------------------------------
price.py       5      0   100%
------------------------------
TOTAL          5      0   100%
Required test coverage of 90% reached. Total coverage: 100.00%
4 passed in 0.04s
report.xml
exit=0
```

## Common mistakes

- Two pipelines for every push to a branch with an MR — no `workflow:rules`.
- A secret is marked protected, and a job in an MR pipeline does not see it.
- A misspelled key (`artifact:`) — the schema and CI Lint catch it, a YAML parser does not.
- A tool installed in one job and expected in another.
- `when: manual` in `workflow:rules` — only `always` and `never` are allowed there.

## Related materials

- [Advanced theory](advanced.en.md): DAG, matrix, review apps, components
- The GitHub Actions counterpart: [03 · GitHub Actions basics](../03-github-actions-basics/basics.en.md)
- [06 · Secrets and environments](../06-secrets-and-environments/basics.en.md) — the same ideas in GitHub

## Sources

- [GitLab Docs: CI/CD YAML syntax reference](https://docs.gitlab.com/ci/yaml/)
- [GitLab Docs: Specify when jobs run with rules](https://docs.gitlab.com/ci/jobs/job_rules/)
- [GitLab Docs: workflow — switch between branch and MR pipelines](https://docs.gitlab.com/ci/yaml/workflow/)
- [GitLab Docs: CI/CD variables](https://docs.gitlab.com/ci/variables/)
- [GitLab Docs: Predefined CI/CD variables](https://docs.gitlab.com/ci/variables/predefined_variables/)
- [GitLab Docs: Validate GitLab CI/CD configuration](https://docs.gitlab.com/ci/yaml/lint/)
- [GitLab Runner: Executors](https://docs.gitlab.com/runner/executors/)
