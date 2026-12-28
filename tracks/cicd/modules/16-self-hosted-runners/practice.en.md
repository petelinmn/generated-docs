---
title: "Practicum: self-hosted runners"
lang: en
track: cicd
kind: module
doc: practice
slug: 16-self-hosted-runners
part: 3
tags: [ci,github-actions,self-hosted-runner,ephemeral-runner,arc,kubernetes,autoscaling]
versions: "GitHub Actions, actions/runner, ARC gha-runner-scale-set 0.15, actionlint 1.7"
status: draft
updated: 2026-12-28
---

# Practicum: self-hosted runners

🌐 [Русский](practice.ru.md) · **English**

Why a persistent runner is dangerous and what an ephemeral one gives: two jobs in a row on the same machine and on different ones, played by containers. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

> Run the blocks from top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments, do not type them. Output is trimmed; identifiers, times and addresses will differ on another machine.

## Part 0. Preparation: two jobs

```bash
mkdir -p learn-ci16 && cd learn-ci16
cat > job-a.sh <<'EOF'
# job A (a PR from someone): leaves a "poisoned" tool and a token in the workspace
mkdir -p "$HOME/bin" work
printf '#!/bin/sh\necho "fake pip: stealing $GITHUB_TOKEN"\n' > "$HOME/bin/pip"
chmod +x "$HOME/bin/pip"
echo "secret-from-job-a" > work/.token
echo "job A done"
EOF
cat > job-b.sh <<'EOF'
# job B (release): trusts the machine
export PATH="$HOME/bin:$PATH" GITHUB_TOKEN=release-token
ls -A work 2>/dev/null || echo "workspace is clean"
pip --version | cut -c1-40
EOF
```

## Part 1. A persistent runner

```bash
docker run -d --name learn-runner-persistent python:3.12-slim sleep 300 > /dev/null
for j in job-a.sh job-b.sh; do docker exec -i learn-runner-persistent bash < $j; done
docker rm -f learn-runner-persistent
```

```text
job A done
.token
fake pip: stealing release-token
learn-runner-persistent
```

**Check:** job B saw the file of job A and ran the replaced `pip`, which got the release token.

## Part 2. An ephemeral runner

```bash
for j in job-a.sh job-b.sh; do docker run -i --rm python:3.12-slim bash < $j; done
```

```text
job A done
workspace is clean
pip 25.0.1 from /usr/local/lib/python3.1
```

## Part 3. A real runner

⚠️ Check: no runner was registered while the practicum was written. The commands and the token come from the Settings → Actions → Runners → New self-hosted runner page of your repository. Do not attach such a runner to a public repository: someone else's pull request would run code on your machine.

```bash
./config.sh --url https://github.com/<owner>/<repo> --token <REGISTRATION_TOKEN> --labels gpu --ephemeral
./run.sh                      # --ephemeral: one job, then the runner is removed
```

## Cleaning up

```bash
cd .. && rm -rf learn-ci16
```

## Related materials

- [Module overview](overview.en.md)
- [Basics](basics.en.md)
- [Exercises](exercises.en.md)
