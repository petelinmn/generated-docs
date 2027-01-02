---
title: "Practicum: State"
lang: en
track: terraform
kind: module
doc: practice
slug: 04-state
part: 1
tags: [terraform, state, remote-backend, state-locking, secrets]
versions: "Terraform 1.17"
status: draft
updated: 2027-01-02
---

# Practicum: State

🌐 [Русский](practice.ru.md) · **English**

The state file is examined, lost and restored, and two runs at once run into the lock.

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
resource "local_file" "a" {
  filename = "${path.module}/a.txt"
  content  = "a"
}
resource "local_file" "b" {
  filename = "${path.module}/b.txt"
  content  = "b"
}
EOT
tf init | grep success; tf apply -auto-approve | tail -1
```

```text
Terraform has been successfully initialized!
Apply complete! Resources: 2 added, 0 changed, 0 destroyed.
```

## Part 1. What is inside

```bash
tf state list
tf state show local_file.a | grep -E 'filename|content  '
grep -E '"(version|serial|terraform_version)"' terraform.tfstate
```

```text
local_file.a
local_file.b
    content              = "a"
    filename             = "./a.txt"
  "version": 4,
  "terraform_version": "1.17.3",
  "serial": 3,
```

The state links a name in the code with a real object.

## Part 2. Losing the state

```bash
mv terraform.tfstate lost.json; mv terraform.tfstate.backup lost.backup 2>/dev/null
tf plan | grep Plan:; ls *.txt
mv lost.json terraform.tfstate; tf plan | head -3 | tail -1
```

```text
Plan: 2 to add, 0 to change, 0 to destroy.
a.txt
b.txt
No changes. Your infrastructure matches the configuration.
```

**Check:** the files are there, but without the state Terraform knows nothing of them and wants to create them again. In a cloud this would give a second set or "already exists" errors.

## Part 3. Two runs at once

```bash
cat > slow.tf <<'EOT'
resource "terraform_data" "slow" {
  provisioner "local-exec" { command = "sleep 8" }
}
EOT
tf apply -auto-approve > first.log & sleep 4
tf apply -auto-approve | grep -E 'Error|Operation'
wait; tail -1 first.log
```

```text
Error: Error acquiring the state lock
Error message: resource temporarily unavailable
  Operation: OperationTypeApply
Apply complete! Resources: 1 added, 0 changed, 0 destroyed.
```

**Check:** the second run was stopped by the lock. `-lock-timeout=60s` makes it wait, and `force-unlock` is needed only if the first run has died.

## Part 4. Stopping management

```bash
rm slow.tf; tf apply -auto-approve | tail -1
tf state rm local_file.b | tail -1
tf plan | grep -E '^  #|Plan:'
```

```text
Apply complete! Resources: 0 added, 0 changed, 1 destroyed.
Successfully removed 1 resource instance(s).
  # local_file.b will be created
Plan: 1 to add, 0 to change, 0 to destroy.
```

**Check:** the file `b.txt` remains, but Terraform forgot it and wants to create it again. So the block is removed from the code along with the command.

## Part 5. Another place of storage

```bash
cat > backend.tf <<'EOT'
terraform {
  backend "local" { path = "shared/shop.tfstate" }
}
EOT
tf plan | grep -E 'Error|Backend' | head -2
echo yes | tf init -migrate-state | grep -E 'success|Successfully' | head -1
ls shared; tf state list
```

```text
Error: Backend initialization required, please run "terraform init"
Successfully configured the backend "local"! Terraform will automatically
shop.tfstate
local_file.a
```

**Check:** the state was moved. A team moves to shared storage with locking, such as S3, in the same way.

## Part 6. A copy

```bash
tf state pull > copy.json; grep -c '"type"' copy.json
```

```text
2
```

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
