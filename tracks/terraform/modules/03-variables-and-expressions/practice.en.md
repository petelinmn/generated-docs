---
title: "Practicum: Variables and expressions"
lang: en
track: terraform
kind: module
doc: practice
slug: 03-variables-and-expressions
part: 1
tags: [terraform, variables, outputs, locals, for-each, validation]
versions: "Terraform 1.17"
status: draft
updated: 2027-01-02
---

# Practicum: Variables and expressions

🌐 [Русский](practice.ru.md) · **English**

Settings come from different places, are validated and turn into a set of resources.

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

## Part 1. Where a value comes from

```bash
cat > main.tf <<'EOT'
variable "env" {
  type    = string
  default = "default"
}
output "env" { value = var.env }
EOT
tf init | grep success
show() { tf plan "$@" | grep 'env ='; }
show
echo 'env = "from tfvars"' > terraform.tfvars; show
echo 'env = "from auto"' > z.auto.tfvars; show
show -var 'env=from command line'
rm *.tfvars
```

```text
Terraform has been successfully initialized!
  + env = "default"
  + env = "from tfvars"
  + env = "from auto"
  + env = "from command line"
```

**Check:** the one closest to the command wins: the command line, then `*.auto.tfvars`, then `terraform.tfvars`.

## Part 2. Validation

```bash
cat > main.tf <<'EOT'
variable "service" {
  type = object({
    name     = string
    replicas = optional(number, 1)
  })
  validation {
    condition     = var.service.replicas <= 10
    error_message = "No more than 10 replicas."
  }
}
output "service" { value = var.service }
EOT
tf plan -var 'service={name="shop"}' | grep -A3 'service ='
tf plan -var 'service={name="shop",replicas=50}' | grep -A3 Error
tf plan -var 'service={replicas=1}' | grep -E 'Error|required'
```

```text
  + service = {
      + name     = "shop"
      + replicas = 1
    }
Error: Invalid value for variable
  on main.tf line 1:
   1: variable "service" {
    ├────────────────
Error: Invalid value for input variable
"name" is required.
```

## Part 3. count and for_each

```bash
cat > main.tf <<'EOT'
variable "names" {
  type    = list(string)
  default = ["orders", "emails", "reports"]
}
resource "terraform_data" "by_count" {
  count = length(var.names)
  input = var.names[count.index]
}
resource "terraform_data" "by_key" {
  for_each = toset(var.names)
  input    = each.key
}
EOT
tf apply -auto-approve | tail -1
tf plan -var 'names=["emails","reports"]' | grep -E '^  #|Plan:'
```

```text
Apply complete! Resources: 6 added, 0 changed, 0 destroyed.
  # terraform_data.by_count[0] will be updated in-place
  # terraform_data.by_count[1] will be updated in-place
  # terraform_data.by_count[2] will be destroyed
  # (because index [2] is out of range for count)
  # terraform_data.by_key["orders"] will be destroyed
  # (because key ["orders"] is not in for_each map)
Plan: 0 to add, 2 to change, 2 to destroy.
```

**Check:** the first queue was removed from the list. With `for_each` only it is deleted, with `count` the numbers shifted and the others changed.

## Part 4. Transformations

```bash
cat > main.tf <<'EOT'
locals {
  services = {
    shop  = { port = 80, public = true }
    admin = { port = 8080, public = false }
  }
  public = { for name, s in local.services : name => s.port if s.public }
}
output "public" { value = local.public }
output "urls" { value = [for name, s in local.services : "http://${name}:${s.port}"] }
output "merged" { value = merge({ team = "core" }, { env = "dev" }) }
output "missing" { value = try(local.services.blog.port, "no such service") }
EOT
tf apply -auto-approve >/dev/null; tf output
```

```text
merged = {
  "env" = "dev"
  "team" = "core"
}
missing = "no such service"
public = {
  "shop" = 80
}
urls = [
  "http://admin:8080",
  "http://shop:80",
]
```

## Part 5. Trying in the console

```bash
echo 'cidrsubnet("10.0.0.0/16", 8, 5)' | tf console
echo 'format("%s-%03d", "web", 7)' | tf console
echo 'flatten([["a"], ["b", "c"]])' | tf console
```

```text
"10.0.5.0/24"
"web-007"
[
  "a",
  "b",
  "c",
]
```

## Part 6. Secrets

```bash
cat > main.tf <<'EOT'
variable "password" {
  type      = string
  sensitive = true
}
resource "terraform_data" "db" { input = var.password }
output "password" {
  value     = var.password
  sensitive = true
}
EOT
tf apply -auto-approve -var password=learn-secret | grep password
tf output -raw password; echo
grep -c learn-secret terraform.tfstate
```

```text
  + password = (sensitive value)
password = <sensitive>
learn-secret
3
```

**Check:** the value is hidden on the screen but written in clear text in the state file. That is why the state file is protected like a password.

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
