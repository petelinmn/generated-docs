---
title: "Practicum: Environments"
lang: en
track: terraform
kind: module
doc: practice
slug: 06-environments
part: 2
tags: [terraform, environments, workspaces, state-isolation]
versions: "Terraform 1.17"
status: draft
updated: 2027-01-02
---

# Practicum: Environments

🌐 [Русский](practice.ru.md) · **English**

One configuration is deployed for dev and prod in two ways: with workspaces and with separate folders.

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

## Part 1. Workspaces

```bash
cat > main.tf <<'EOT'
locals {
  sizes = { dev = 1, prod = 3 }
}
resource "terraform_data" "app" {
  input = { name = "shop-${terraform.workspace}", replicas = local.sizes[terraform.workspace] }
}
output "app" { value = terraform_data.app.output }
EOT
tf init | grep success
tf workspace new dev | head -1; tf apply -auto-approve | tail -4
tf workspace new prod | head -1; tf state list; tf apply -auto-approve | tail -4
tf workspace list; find terraform.tfstate.d -name '*.tfstate'
```

```text
Terraform has been successfully initialized!
Created and switched to workspace "dev"!
app = {
  "name" = "shop-dev"
  "replicas" = 1
}
Created and switched to workspace "prod"!
No state file was found!
State management commands require a state file. Run this command
in a directory where Terraform has been run or use the -state flag
to point the command to a specific state location.
app = {
  "name" = "shop-prod"
  "replicas" = 3
}
  default
  dev
* prod
terraform.tfstate.d/dev/terraform.tfstate
terraform.tfstate.d/prod/terraform.tfstate
```

**Check:** every workspace has its own state: a new one is empty.

## Part 2. The danger

```bash
tf workspace show
tf plan -destroy | grep -E '  - name|Plan:'
```

```text
prod
          - name     = "shop-prod"
          - name     = "shop-prod"
Plan: 0 to add, 0 to change, 1 to destroy.
      - name     = "shop-prod"
```

> ⚠️ Verify: the command is the same for dev and prod, and the current workspace is not visible on the screen. It is easy to delete the wrong thing.

```bash
tf workspace select default | head -1; tf plan | grep -A3 Error
```

```text
Switched to workspace "default".
Error: Invalid index
  on main.tf line 5, in resource "terraform_data" "app":
   5:   input = { name = "shop-${terraform.workspace}", replicas = local.sizes[terraform.workspace] }
    ├────────────────
```

**Check:** a workspace with no settings is stopped with an error: the `sizes` map has no `default` key.

## Part 3. Separate folders

```bash
mkdir -p modules/app envs/dev envs/prod
cat > modules/app/main.tf <<'EOT'
variable "env" { type = string }
variable "replicas" { type = number }
resource "terraform_data" "app" { input = { name = "shop-${var.env}", replicas = var.replicas } }
output "app" { value = terraform_data.app.output }
EOT
for e in dev prod; do cat > envs/$e/main.tf <<EOT
module "app" {
  source   = "../../modules/app"
  env      = "$e"
  replicas = $([ $e = prod ] && echo 3 || echo 1)
}
output "app" { value = module.app.app }
EOT
tf -chdir=envs/$e init | grep success; tf -chdir=envs/$e apply -auto-approve | tail -4; done
```

```text
Terraform has been successfully initialized!
app = {
  "name" = "shop-dev"
  "replicas" = 1
}
Terraform has been successfully initialized!
app = {
  "name" = "shop-prod"
  "replicas" = 3
}
```

**Check:** the environment is in the path, the states are separate, and access to prod can be restricted.

## Part 4. Promoting a change

```bash
sed -i 's/shop-/store-/' modules/app/main.tf
tf -chdir=envs/dev apply -auto-approve | tail -4
tf -chdir=envs/prod plan | grep -E '~ name|Plan:'
```

```text
app = {
  "name" = "store-dev"
  "replicas" = 1
}
          ~ name     = "shop-prod" -> "store-prod"
Plan: 0 to add, 1 to change, 0 to destroy.
```

**Check:** in dev the change already works, in prod it is only seen in the plan. To keep prod independent of edits in the folder, take the module by version.

## Part 5. One file of values per environment

```bash
mkdir values && cd values
printf 'variable "replicas" { type = number }\noutput "replicas" { value = var.replicas }\n' > main.tf
echo 'replicas = 3' > prod.tfvars
cd ..; tf -chdir=values init | grep success; tf -chdir=values plan -var-file=prod.tfvars | grep 'replicas ='
tf -chdir=values plan -input=false | grep Error
```

```text
Terraform has been successfully initialized!
  + replicas = 3
Error: No value for required variable
```

**Check:** a forgotten file of values is an error, not a silent default. That is why important settings get no `default`.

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
