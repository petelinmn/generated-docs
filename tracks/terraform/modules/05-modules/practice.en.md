---
title: "Practicum: Modules"
lang: en
track: terraform
kind: module
doc: practice
slug: 05-modules
part: 2
tags: [terraform, modules, reuse, versioning, composition]
versions: "Terraform 1.17"
status: draft
updated: 2027-01-02
---

# Practicum: Modules

🌐 [Русский](practice.ru.md) · **English**

Repeated code moves to a module, the module is called several times and gets a new version.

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

## Part 1. Your own module

```bash
mkdir -p modules/queue
cat > modules/queue/main.tf <<'EOT'
variable "name" { type = string }
variable "retention_days" {
  type    = number
  default = 4
}
resource "terraform_data" "queue" {
  input = { name = var.name, retention_days = var.retention_days }
}
resource "terraform_data" "dead_letter" { input = "${var.name}-dlq" }
output "name" { value = terraform_data.queue.output.name }
EOT
cat > main.tf <<'EOT'
module "orders" {
  source = "./modules/queue"
  name   = "orders"
}
module "emails" {
  source         = "./modules/queue"
  name           = "emails"
  retention_days = 1
}
output "queues" { value = [module.orders.name, module.emails.name] }
EOT
tf plan | grep -m1 Error
tf init | grep -E ' in modules| in \.terr|success'
tf apply -auto-approve | tail -5; tf state list
```

```text
Error: Module not installed
- emails in modules/queue
- orders in modules/queue
Terraform has been successfully initialized!
Outputs:
queues = [
  "orders",
  "emails",
]
module.emails.terraform_data.dead_letter
module.emails.terraform_data.queue
module.orders.terraform_data.dead_letter
module.orders.terraform_data.queue
```

**Check:** a new module requires `init`. Two calls gave four resources with different addresses.

## Part 2. The inside is closed

```bash
echo 'output "x" { value = module.orders.dead_letter }' > x.tf; tf validate | grep -A4 Error; rm x.tf
```

```text
Error: Unsupported attribute
  on x.tf line 1, in output "x":
   1: output "x" { value = module.orders.dead_letter }
    ├────────────────
    │ module.orders is object with 1 attribute "name"
```

**Check:** only what the module gave out through `output` is visible from outside.

## Part 3. Many queues

```bash
cat > main.tf <<'EOT'
module "queue" {
  source         = "./modules/queue"
  for_each       = { orders = 4, emails = 1, reports = 30 }
  name           = each.key
  retention_days = each.value
}
moved {
  from = module.orders
  to   = module.queue["orders"]
}
moved {
  from = module.emails
  to   = module.queue["emails"]
}
EOT
tf init | grep success; tf plan | grep -E '^  #|Plan:'
tf apply -auto-approve | tail -1
```

```text
Terraform has been successfully initialized!
  # module.emails.terraform_data.dead_letter has moved to module.queue["emails"].terraform_data.dead_letter
  # module.emails.terraform_data.queue has moved to module.queue["emails"].terraform_data.queue
  # module.orders.terraform_data.dead_letter has moved to module.queue["orders"].terraform_data.dead_letter
  # module.orders.terraform_data.queue has moved to module.queue["orders"].terraform_data.queue
  # module.queue["reports"].terraform_data.dead_letter will be created
  # module.queue["reports"].terraform_data.queue will be created
Plan: 2 to add, 0 to change, 0 to destroy.
Apply complete! Resources: 2 added, 0 changed, 0 destroyed.
```

**Check:** the old queues were renamed without being recreated, only the new one was added.

## Part 4. A module version

The module is kept in git, and its version is a tag.

```bash
docker exec tf-practice sh -c 'mkdir /repo && cp -r modules/queue /repo/ && cd /repo && git init -q -b main && git config user.name learner && git config user.email learner@example.com && git add . && git commit -qm "v1" && git tag v1.0.0 && sed -i "s/default = 4/default = 14/" queue/main.tf && git commit -qam "v2" && git tag v2.0.0 && git tag'
cat > main.tf <<'EOT'
module "billing" {
  source = "git::file:///repo//queue?ref=v1.0.0"
  name   = "billing"
}
EOT
tf init | grep ' in .terr'; tf apply -auto-approve | tail -1
sed -i 's/v1.0.0/v2.0.0/' main.tf; tf init -upgrade | grep -E ' in modules| in \.terr|success'
tf plan | grep -E 'retention_days|Plan:'
```

```text
v1.0.0
v2.0.0
- billing in .terraform/modules/billing/queue
Apply complete! Resources: 2 added, 0 changed, 6 destroyed.
- billing in .terraform/modules/billing/queue
Terraform has been successfully initialized!
          ~ retention_days = 4 -> 14
          - retention_days = 4
Plan: 0 to add, 1 to change, 0 to destroy.
```

**Check:** the version is pinned, so the change in the module came only after `ref` was changed, and the plan showed the consequences beforehand.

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
