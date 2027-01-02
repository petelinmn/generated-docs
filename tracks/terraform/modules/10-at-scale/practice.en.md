---
title: "Practicum: At scale"
lang: en
track: terraform
kind: module
doc: practice
slug: 10-at-scale
part: 3
tags: [terraform, state-splitting, performance, provider-upgrades]
versions: "Terraform 1.17"
status: draft
updated: 2027-01-02
---

# Practicum: At scale

🌐 [Русский](practice.ru.md) · **English**

One large configuration is measured and split in two, and the parts exchange data. Then the targeted commands for emergencies are applied.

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

## Part 1. A large state

```bash
cat > main.tf <<'EOT'
resource "terraform_data" "item" {
  count = 2000
  input = "item-${count.index}"
}
EOT
tf init | grep success; tf apply -auto-approve | tail -1
time_it() { local t=$(date +%s%N); "$@" >/dev/null; echo "$(( ($(date +%s%N) - t) / 1000000 )) ms"; }
time_it tf plan
time_it tf plan -refresh=false
ls -l terraform.tfstate | awk '{print $5 / 1024 " KB"}'
```

```text
Terraform has been successfully initialized!
Apply complete! Resources: 2000 added, 0 changed, 0 destroyed.
3133 ms
3079 ms
1032.27 KB
```

The check costs nothing here: the resources are not real. In a cloud every resource takes a request, and a plan grows to minutes.

## Part 2. Splitting

```bash
rm main.tf terraform.tfstate*; mkdir network app
cat > network/main.tf <<'EOT'
resource "terraform_data" "subnet" { input = "10.0.1.0/24" }
output "subnet" { value = terraform_data.subnet.output }
EOT
cat > app/main.tf <<'EOT'
data "terraform_remote_state" "network" {
  backend = "local"
  config  = { path = "../network/terraform.tfstate" }
}
resource "terraform_data" "app" { input = "app in ${data.terraform_remote_state.network.outputs.subnet}" }
output "app" { value = terraform_data.app.output }
EOT
for d in network app; do tf -chdir=$d init | grep success; done
tf -chdir=app plan | grep Error
for d in network app; do tf -chdir=$d apply -auto-approve | tail -1; done
```

```text
Terraform has been successfully initialized!
Terraform has been successfully initialized!
Error: Unable to find remote state
subnet = "10.0.1.0/24"
app = "app in 10.0.1.0/24"
```

**Check:** the application cannot be deployed before the network: its outputs do not exist yet.

## Part 3. A change goes part by part

```bash
sed -i 's/10.0.1.0/10.0.9.0/' network/main.tf
tf -chdir=app plan | tail -1
tf -chdir=network apply -auto-approve | tail -1
tf -chdir=app plan | grep -E 'input|Plan:'
```

```text
and found no differences, so no changes are needed.
subnet = "10.0.9.0/24"
      ~ input  = "app in 10.0.1.0/24" -> "app in 10.0.9.0/24"
Plan: 0 to add, 1 to change, 0 to destroy.
```

**Check:** the application saw the new network only after it was applied. You or a pipeline take care of the order between the parts.

## Part 4. Targeted commands

```bash
cat > main.tf <<'EOT'
resource "terraform_data" "a" { input = "a" }
resource "terraform_data" "b" { input = terraform_data.a.output }
resource "terraform_data" "c" { input = "c" }
EOT
tf apply -auto-approve -target=terraform_data.b | grep -E 'Creating|Warning|Apply'
tf plan | grep -E '^  #|Plan:'
```

```text
terraform_data.a: Creating...
terraform_data.b: Creating...
Warning: Resource targeting is in effect
Warning: Applied changes may be incomplete
Apply complete! Resources: 2 added, 0 changed, 0 destroyed.
  # terraform_data.c will be created
Plan: 1 to add, 0 to change, 0 to destroy.
```

**Check:** `-target` took `b` and what it depends on, and `c` was left uncreated. This is a tool for emergencies, not for everyday work.

```bash
tf apply -auto-approve | tail -1
tf apply -auto-approve -replace=terraform_data.c | grep -E 'Destroying|Creating|Apply'
```

```text
Apply complete! Resources: 1 added, 0 changed, 0 destroyed.
terraform_data.c: Destroying... [id=26a0362d-69b1-102e-59d4-60b848cc4b95]
terraform_data.c: Creating...
Apply complete! Resources: 1 added, 0 changed, 1 destroyed.
```

`-replace` recreates a damaged resource.

## Part 5. Provider versions

```bash
cat > versions.tf <<'EOT'
terraform {
  required_providers {
    random = { source = "hashicorp/random", version = "3.5.1" }
  }
}
EOT
tf init | grep -E 'Installing'
sed -i 's/"3.5.1"/"~> 3.5"/' versions.tf
tf init | grep -E 'Using|Reusing'
tf init -upgrade | grep -E 'Installing'
grep version .terraform.lock.hcl
```

```text
- Installing hashicorp/random v3.5.1...
- Reusing version 3.5.1 of hashicorp/random from the dependency lock file
- Using previously-installed hashicorp/random v3.5.1
- Installing hashicorp/random v3.9.1...
  version     = "3.9.1"
```

**Check:** the lock file keeps the earlier version until it is updated with `-upgrade`.

## Part 6. A detailed log

```bash
docker exec -e TF_LOG=DEBUG tf-practice terraform plan 2>&1 >/dev/null | grep -oE '\[(DEBUG|INFO)\]' | sort | uniq -c | awk '{print $2}'
```

```text
[DEBUG]
[INFO]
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
