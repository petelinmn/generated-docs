---
title: "Practicum: releases and versioning"
lang: en
track: cicd
kind: module
doc: practice
slug: 10-releases-and-versioning
part: 2
tags: [ci,cd,releases,semver,conventional-commits,changelog,release-please,trusted-publishing]
versions: "GitHub Actions, SemVer 2.0.0, Conventional Commits 1.0.0, release-please-action@v5, gh CLI, act 0.2.99"
status: draft
updated: 2026-12-28
---

# Practicum: releases and versioning

🌐 [Русский](practice.ru.md) · **English**

Conventional Commits, choosing the next version, checking that the tag matches the project version and building a package in a release workflow. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

> Run the blocks from top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments, do not type them. Output is trimmed; identifiers, times and addresses will differ on another machine.

## Part 0. Preparation

Docker, Git, [act](https://github.com/nektos/act) (runs workflows locally in containers) and [actionlint](https://github.com/rhysd/actionlint) (checks the YAML) are required. The first act run downloads a runner image of several gigabytes. Everything happens in a new folder; nothing is sent to GitHub.

```bash
winget install nektos.act rhysd.actionlint     # Windows; macOS: brew install act actionlint
```

```bash
act --version; actionlint -version | head -1
mkdir learn-ci10 && cd learn-ci10
export GIT_CONFIG_GLOBAL="$PWD/../gitconfig10" GIT_CONFIG_NOSYSTEM=1      # an isolated Git configuration
git config --global user.name "Ann Dev"; git config --global user.email ann@example.com
git config --global init.defaultBranch main; git config --global core.autocrlf false
git init -q shop && cd shop
printf '%s\n' '-P ubuntu-latest=catthehacker/ubuntu:act-latest' '--container-daemon-socket -' '--rm' > .actrc    # act settings; --rm removes containers of failed jobs too
```

```text
act version 0.2.99
v1.7.12
```

## Part 1. A project and tags

```bash
cat > pyproject.toml <<'EOF'
[build-system]
requires = ["setuptools>=80"]
build-backend = "setuptools.build_meta"

[project]
name = "learn-calc"
version = "1.4.2"
requires-python = ">=3.12"
EOF
echo 'def add(a, b): return a + b' > calc.py
git add . && git commit -qm "chore: initial release"
git tag -a v1.4.2 -m "Release 1.4.2"
echo '# fix' >> calc.py && git commit -qam "fix: handle empty input"
echo '# feat' >> calc.py && git commit -qam "feat: add subtraction"
git log --format=%s v1.4.2..HEAD
```

```text
feat: add subtraction
fix: handle empty input
```

## Part 2. Which version comes next

```bash
cat > next_version.sh <<'EOF'
#!/usr/bin/env bash
# feat! or BREAKING CHANGE -> major, feat -> minor, anything else -> patch
set -euo pipefail
last=$(git describe --tags --abbrev=0)
log=$(git log --format='%s%n%b' "$last..HEAD")
IFS=. read -r major minor patch <<< "${last#v}"
if grep -qE '^[a-z]+(\(.*\))?!:|^BREAKING CHANGE' <<< "$log"; then echo "$((major + 1)).0.0"
elif grep -qE '^feat(\(.*\))?:' <<< "$log"; then echo "$major.$((minor + 1)).0"
else echo "$major.$minor.$((patch + 1))"; fi
EOF
bash next_version.sh
git commit -q --allow-empty -m "feat!: drop the old API" && bash next_version.sh
git reset -q --hard HEAD~1
```

```text
1.5.0
2.0.0
```

## Part 3. The release workflow

```bash
mkdir -p .github/workflows
cat > .github/workflows/release.yml <<'EOF'
name: Release
on:
  push:
    tags: ["v*.*.*"]
permissions:
  contents: read
jobs:
  build:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - uses: actions/setup-python@v7
        with:
          python-version: "3.13"
      - name: Tag must match pyproject version
        run: |
          version=$(python -c 'import tomllib; print(tomllib.load(open("pyproject.toml", "rb"))["project"]["version"])')
          echo "tag=$GITHUB_REF_NAME pyproject=$version"
          if [ "v$version" != "$GITHUB_REF_NAME" ]; then
            echo "::error::tag $GITHUB_REF_NAME does not match version $version"
            exit 1
          fi
      - run: pip install -q build==1.3.0
      - run: python -m build
EOF
actionlint && echo "workflow is valid"
git add . && git commit -qm "ci: add release workflow"
echo '{"ref": "refs/tags/v1.5.0"}' > ../tag.json
git tag v1.5.0
act push -W .github/workflows/release.yml -e ../tag.json 2>&1 | grep -E 'Job |tag=|does not match|Successfully built'
```

```text
workflow is valid
[Release/build]   | tag=v1.5.0 pyproject=1.4.2
[Release/build]   ❗  ::error::tag v1.5.0 does not match version 1.4.2
[Release/build] 🏁  Job failed
Error: Job 'build' failed
```

## Part 4. The version is bumped

```bash
sed -i 's/1.4.2/1.5.0/' pyproject.toml && git commit -qam "chore(release): 1.5.0" && git tag -f v1.5.0 > /dev/null
act push -W .github/workflows/release.yml -e ../tag.json 2>&1 | grep -E 'Job |tag=|does not match|Successfully built'
```

```text
[Release/build]   | tag=v1.5.0 pyproject=1.5.0
[Release/build]   | Successfully built learn_calc-1.5.0.tar.gz and learn_calc-1.5.0-py3-none-any.whl
[Release/build] 🏁  Job succeeded
```

Publishing a release (`gh release create`) and pushing the tag (`git push origin v1.5.0`) happen on GitHub only, in your own test repository.

## Cleaning up

```bash
cd ../.. && rm -rf learn-ci10 gitconfig10
unset GIT_CONFIG_GLOBAL GIT_CONFIG_NOSYSTEM
```

## Related materials

- [Module overview](overview.en.md)
- [Basics](basics.en.md)
- [Exercises](exercises.en.md)
