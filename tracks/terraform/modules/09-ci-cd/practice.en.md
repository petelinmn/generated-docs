---
title: "Practicum: Terraform in CI/CD"
lang: en
track: terraform
kind: module
doc: practice
slug: 09-ci-cd
part: 3
tags: [terraform, ci-cd, plan-review, oidc, automation]
versions: "Terraform 1.17"
status: draft
updated: 2027-01-02
---

# Practicum: Terraform in CI/CD

🌐 [Русский](practice.ru.md) · **English**

The steps of a pipeline are run by hand: checks, a plan in a file, applying exactly that plan and looking for drift.

> Run the blocks top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments: do not type them. Output is trimmed; identifiers, times and addresses will differ on another computer.

## Part 0. Preparation

Docker and a bash terminal (Git Bash on Windows) are needed. Terraform runs in a container, the files are in the `tf-practice` folder on your computer. If Terraform is installed, write `terraform` instead of the `tf` function.

```bash
mkdir tf-practice && cd tf-practice
MSYS_NO_PATHCONV=1 docker run -d --name tf-practice -v "$(pwd -W 2>/dev/null || pwd):/work" -w /work -e TF_CLI_ARGS=-no-color -e TF_IN_AUTOMATION=1 --entrypoint sleep hashicorp/terraform:1.17 infinity >/dev/null
tf() { docker exec -i tf-practice terraform "$@" 2>&1 | sed '/^ *$/d'; return ${PIPESTATUS[0]}; }
tf version | head -1
```

```text
Terraform v1.17.3
```

```bash
cat > main.tf <<'EOT'
terraform {
  required_providers {
    local = { source = "hashicorp/local", version = "~> 2.5" }
  }
}
variable "version_tag" { default = "1.0" }
resource "local_file" "release" {
  filename = "${path.module}/release.txt"
  content  = var.version_tag
}
EOT
```

## Part 1. Checks in a pull request

```bash
tf fmt -check -recursive && echo "format ok"
tf init -backend=false -input=false | grep success
tf validate
```

```text
format ok
Terraform has been successfully initialized!
Success! The configuration is valid.
```

These steps need neither cloud access nor the state.

## Part 2. The plan as a file

```bash
tf init -input=false | grep success
tf plan -input=false -out=tfplan | grep Plan:
tf show tfplan | grep -E '^  #|content  '
tf show -json tfplan | grep -oE '"actions":\[[^]]*\]' | sort | uniq -c
tf apply -input=false tfplan | tail -1
```

```text
Terraform has been successfully initialized!
Plan: 1 to add, 0 to change, 0 to destroy.
  # local_file.release will be created
      + content              = "1.0"
      1 "actions":["create"]
Apply complete! Resources: 1 added, 0 changed, 0 destroyed.
```

**Check:** exactly the reviewed plan was applied: no confirmation is asked any more.

## Part 3. Forbidding deletion

```bash
tf plan -destroy -out=danger >/dev/null
if tf show -json danger | grep -q '"actions":\["delete"\]'; then echo "blocked: the plan deletes resources"; fi
```

```text
blocked: the plan deletes resources
```

Such a check is placed in the pipeline before applying.

## Part 4. A stale plan

```bash
tf plan -var version_tag=2.0 -out=plan-a | grep Plan:
tf apply -auto-approve -var version_tag=1.5 | tail -1
tf apply plan-a | grep -A3 Error; cat release.txt; echo
```

```text
Plan: 1 to add, 0 to change, 1 to destroy.
Apply complete! Resources: 1 added, 0 changed, 1 destroyed.
Error: Saved plan is stale
The given plan file can no longer be applied because the state was changed by
another operation after the plan was created.
1.5
```

**Check:** the state changed between the plan and the apply, and the old plan was refused. It must be built again.

## Part 5. Drift

```bash
echo manual > release.txt
tf plan -input=false -var version_tag=1.5 -detailed-exitcode >/dev/null; echo "exit code $?"
tf apply -auto-approve -var version_tag=1.5 | tail -1
tf plan -input=false -var version_tag=1.5 -detailed-exitcode >/dev/null; echo "exit code $?"
```

```text
exit code 2
Apply complete! Resources: 1 added, 0 changed, 0 destroyed.
exit code 0
```

**Check:** 0 means no changes, 2 means there are some, 1 is an error. Such a check is run on a schedule.

## Part 6. Secrets in a plan

```bash
cat > secret.tf <<'EOT'
variable "token" {
  type      = string
  sensitive = true
}
resource "terraform_data" "s" { input = var.token }
EOT
docker exec -e TF_VAR_token=learn-token tf-practice terraform plan -out=p >/dev/null
tf show p | grep 'input'; tf show -json p | grep -c learn-token
```

```text
      + input  = (sensitive value)
1
```

**Check:** the value is hidden on the screen but is present in the plan file. Keep a plan file for a short time and with limited access.

## Cleaning up

```bash
docker rm -f -v tf-practice
cd .. && rm -r tf-practice
```

```text
tf-practice
```

## Related materials

- [Overview](overview.en.md)
- [Basic theory](basics.en.md)
- [Advanced theory](advanced.en.md)
- [Expert theory](expert.en.md)
- [Exercises](exercises.en.md)
