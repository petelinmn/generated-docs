---
title: "Practicum: Infrastructure as code"
lang: en
track: terraform
kind: module
doc: practice
slug: 01-infrastructure-as-code
part: 1
tags: [terraform, infrastructure-as-code, plan-apply, drift, idempotency]
versions: "Terraform 1.17"
status: draft
updated: 2027-01-02
---

# Practicum: Infrastructure as code

🌐 [Русский](practice.ru.md) · **English**

One file is created, changed and removed through Terraform. Then it is spoiled by hand, and Terraform finds the difference.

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

## Part 1. The first resource

```bash
cat > main.tf <<'EOT'
terraform {
  required_providers {
    local = { source = "hashicorp/local", version = "~> 2.5" }
  }
}

resource "local_file" "motd" {
  filename = "${path.module}/motd.txt"
  content  = "Welcome to the shop\n"
}
EOT
tf init | grep -E 'Install|success'
tf plan | grep -E '^  #|Plan:|content  '
```

```text
- Installing hashicorp/local v2.9.1...
- Installed hashicorp/local v2.9.1 (signed by HashiCorp)
Terraform has been successfully initialized!
  # local_file.motd will be created
      + content              = <<-EOT
Plan: 1 to add, 0 to change, 0 to destroy.
```

**Check:** the plan shows what will be created. The file itself does not exist yet.

```bash
tf apply -auto-approve | tail -1
cat motd.txt; tf state list
tf plan | tail -3
```

```text
Apply complete! Resources: 1 added, 0 changed, 0 destroyed.
Welcome to the shop
local_file.motd
No changes. Your infrastructure matches the configuration.
Terraform has compared your real infrastructure against your configuration
and found no differences, so no changes are needed.
```

**Check:** the second plan is empty: the desired and the real state match.

## Part 2. A change

```bash
sed -i 's/the shop/the tea shop/' main.tf
tf plan | grep -E 'must be|content  .*forces|Plan:'
tf apply -auto-approve | tail -1
```

```text
  # local_file.motd must be replaced
      ~ content              = <<-EOT # forces replacement
Plan: 1 to add, 0 to change, 1 to destroy.
Apply complete! Resources: 1 added, 0 changed, 1 destroyed.
```

**Check:** `forces replacement` means the resource will be deleted and created again. For a database that is data loss, so read the plan to the end.

## Part 3. A manual edit

```bash
echo "hacked" > motd.txt
tf plan -detailed-exitcode | grep -E 'Plan:|will be'; echo "exit code ${PIPESTATUS[0]}"
tf apply -auto-approve | tail -1; cat motd.txt
```

```text
  # local_file.motd will be created
Plan: 1 to add, 0 to change, 0 to destroy.
exit code 2
Apply complete! Resources: 1 added, 0 changed, 0 destroyed.
Welcome to the tea shop
```

**Check:** Terraform noticed the edit and restored what the code describes. Exit code 2 means "there are changes"; automated checks use it.

## Part 4. Order in the files

```bash
printf 'resource "terraform_data" "x" {\ninput="a"\n}\n' > extra.tf
tf fmt -check; echo "exit code $?"
tf fmt; cat extra.tf
sed -i 's/input/inputs/' extra.tf; tf validate | grep -A1 Error; rm extra.tf
```

```text
extra.tf
exit code 3
extra.tf
resource "terraform_data" "x" {
  input = "a"
}
Error: Unsupported argument
  on extra.tf line 2, in resource "terraform_data" "x":
```

## Part 5. What to keep in git

```bash
ls -A
```

```text
.terraform
.terraform.lock.hcl
main.tf
motd.txt
terraform.tfstate
terraform.tfstate.backup
```

`*.tf` and `.terraform.lock.hcl` go to git. The `.terraform` folder and the `terraform.tfstate*` files do not: the state may contain passwords.

## Part 6. Destroying

```bash
tf plan -destroy | grep Plan:
tf destroy -auto-approve | tail -1      # DANGER: removes everything that is in the state
ls motd.txt
```

```text
Plan: 0 to add, 0 to change, 1 to destroy.
Destroy complete! Resources: 1 destroyed.
ls: cannot access 'motd.txt': No such file or directory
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
