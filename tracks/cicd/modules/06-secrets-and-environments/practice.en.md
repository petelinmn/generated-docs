---
title: "Practicum: secrets and environments"
lang: en
track: cicd
kind: module
doc: practice
slug: 06-secrets-and-environments
part: 1
tags: [github-actions,secrets,environments,github-token,permissions,deployment]
versions: "GitHub Actions, act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-28
---

# Practicum: secrets and environments

🌐 [Русский](practice.ru.md) · **English**

Secrets and variables, masking in logs and its limits, `GITHUB_TOKEN` permissions and environments. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

> Run the blocks from top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments, do not type them. Output is trimmed; identifiers, times and addresses will differ on another machine.

## Part 0. Preparation

Docker, Git, [act](https://github.com/nektos/act) (runs workflows locally in containers) and [actionlint](https://github.com/rhysd/actionlint) (checks the YAML) are required. The first act run downloads a runner image of several gigabytes. Everything happens in a new folder; nothing is sent to GitHub.

```bash
winget install nektos.act rhysd.actionlint     # Windows; macOS: brew install act actionlint
```

```bash
act --version; actionlint -version | head -1
mkdir learn-ci06 && cd learn-ci06
export GIT_CONFIG_GLOBAL="$PWD/../gitconfig06" GIT_CONFIG_NOSYSTEM=1      # an isolated Git configuration
git config --global user.name "Ann Dev"; git config --global user.email ann@example.com
git config --global init.defaultBranch main; git config --global core.autocrlf false
git init -q shop && cd shop
printf '%s\n' '-P ubuntu-latest=catthehacker/ubuntu:act-latest' '--container-daemon-socket -' '--rm' > .actrc    # act settings; --rm removes containers of failed jobs too
```

```text
act version 0.2.99
v1.7.12
```

## Part 1. Secrets and variables

The value `s3cr3t-value` is for practice. Real secrets are not passed on the command line: it stays in the shell history.

```bash
mkdir -p .github/workflows
cat > .github/workflows/secrets.yml <<'EOF'
name: Secrets
on: workflow_dispatch
permissions:
  contents: read
jobs:
  deploy:
    runs-on: ubuntu-latest
    environment: staging
    env:
      HAS_TOKEN: ${{ secrets.API_TOKEN != '' }}
    steps:
      - run: echo "region=${{ vars.REGION }}"
      - name: Use the secret
        env:
          API_TOKEN: ${{ secrets.API_TOKEN }}
        run: |
          echo "token: $API_TOKEN"
          echo "length: ${#API_TOKEN}"
          echo "base64: $(printf %s "$API_TOKEN" | base64)"
      - if: env.HAS_TOKEN == 'true'
        run: echo "token is configured"
      - run: echo "missing secret is '${{ secrets.NOT_SET }}'"
EOF
actionlint && echo "workflow is valid"
git add . && git commit -qm "Add secrets workflow"
act workflow_dispatch -W .github/workflows/secrets.yml --secret API_TOKEN=s3cr3t-value --var REGION=eu-west 2>&1 | grep -E 'Job |\| '
```

```text
workflow is valid
[Secrets/deploy]   | region=eu-west
[Secrets/deploy]   | token: ***
[Secrets/deploy]   | length: 12
[Secrets/deploy]   | base64: czNjcjN0LXZhbHVl
[Secrets/deploy]   | token is configured
[Secrets/deploy]   | missing secret is ''
[Secrets/deploy] 🏁  Job succeeded
```

**Check:** the token itself is replaced with `***`, while its base64 form is printed in clear.

## Part 2. Without the secret

```bash
act workflow_dispatch -W .github/workflows/secrets.yml 2>&1 | grep -E 'Job |\| '
```

```text
[Secrets/deploy]   | region=
[Secrets/deploy]   | token:
[Secrets/deploy]   | length: 0
[Secrets/deploy]   | base64:
[Secrets/deploy]   | missing secret is ''
[Secrets/deploy] 🏁  Job succeeded
```

## Part 3. Secrets from a file

```bash
echo 'API_TOKEN=from-file-123' > .secrets
echo '.secrets' >> .gitignore                        # never commit this file
act workflow_dispatch -W .github/workflows/secrets.yml 2>&1 | grep -E 'token:|length:'
git status --short
rm .secrets
```

```text
[Secrets/deploy]   | token: ***
[Secrets/deploy]   | length: 13
?? .gitignore
```

## Part 4. Environments on GitHub

⚠️ Check: the setting is made in the web interface of your own test repository and was not performed while the practicum was written. Settings → Environments → New environment `production`: add Required reviewers and an environment secret. A job with `environment: production` stops and waits for approval.

## Cleaning up

```bash
cd ../.. && rm -rf learn-ci06 gitconfig06
unset GIT_CONFIG_GLOBAL GIT_CONFIG_NOSYSTEM
```

## Related materials

- [Module overview](overview.en.md)
- [Basics](basics.en.md)
- [Exercises](exercises.en.md)
