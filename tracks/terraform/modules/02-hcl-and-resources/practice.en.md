---
title: "Practicum: HCL and resources"
lang: en
track: terraform
kind: module
doc: practice
slug: 02-hcl-and-resources
part: 1
tags: [terraform, hcl, resources, data-sources, dependency-graph]
versions: "Terraform 1.17"
status: draft
updated: 2027-01-02
---

# Practicum: HCL and resources

🌐 [Русский](practice.ru.md) · **English**

Several linked resources are created in the right order, and lifecycle rules protect them from deletion and unneeded changes.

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

## Part 1. Links set the order

```bash
cat > main.tf <<'EOT'
resource "terraform_data" "app" {
  input = "app uses ${terraform_data.db.output}"
}

resource "terraform_data" "db" {
  input = "shop-db"
}

resource "terraform_data" "monitoring" {
  input      = "monitoring"
  depends_on = [terraform_data.app]
}

output "app" { value = terraform_data.app.output }
EOT
tf init | grep success
tf apply -auto-approve | grep -E 'Creating|app ='
tf graph | grep -- '->'
```

```text
Terraform has been successfully initialized!
  + app = (known after apply)
terraform_data.db: Creating...
terraform_data.app: Creating...
terraform_data.monitoring: Creating...
app = "app uses shop-db"
  "terraform_data.app" -> "terraform_data.db";
  "terraform_data.monitoring" -> "terraform_data.app";
```

**Check:** the database was created first although it is second in the file: the reference sets the order. `depends_on` states a link that is not visible in the code.

## Part 2. The order of removal

```bash
tf destroy -auto-approve | grep -E 'Destroying'
```

```text
terraform_data.monitoring: Destroying... [id=fdeed213-bf48-f989-316d-f6b906729198]
terraform_data.app: Destroying... [id=8b601780-2464-165f-ad24-632d935d106e]
terraform_data.db: Destroying... [id=402edb1e-8699-fc5c-59a3-f0888046e009]
```

**Check:** removal goes in the reverse order.

## Part 3. A loop

```bash
cat > loop.tf <<'EOT'
resource "terraform_data" "a" { input = terraform_data.b.output }
resource "terraform_data" "b" { input = terraform_data.a.output }
EOT
tf plan | grep Cycle; rm loop.tf
```

```text
Error: Cycle:
```

## Part 4. Protection from deletion

```bash
cat > main.tf <<'EOT'
variable "size" { default = 1 }

resource "terraform_data" "db" {
  input            = "shop-db"
  triggers_replace = var.size

  lifecycle {
    prevent_destroy = true
  }
}
EOT
tf apply -auto-approve | tail -1
tf plan -var size=2 | grep -E 'Error|prevent_destroy' | head -2
```

```text
Apply complete! Resources: 1 added, 0 changed, 0 destroyed.
Error: Instance cannot be destroyed
Resource terraform_data.db has lifecycle.prevent_destroy set, but the plan
```

**Check:** a change that would delete the database was stopped at the planning stage.

## Part 5. First the new one, then the old

```bash
sed -i 's/prevent_destroy = true/create_before_destroy = true/' main.tf
tf apply -auto-approve -var size=2 | grep -E 'Creating|Destroying'
```

```text
terraform_data.db: Creating...
terraform_data.db (deposed object e494a5c4): Destroying... [id=f4707f64-d9d1-666f-84e1-ed3515cae0ae]
```

**Check:** the new resource was created before the old one was removed, so there is no gap.

## Part 6. Leaving somebody else's changes alone

```bash
cat > main.tf <<'EOT'
variable "replicas" { default = 2 }

resource "terraform_data" "service" {
  input = { name = "shop", replicas = var.replicas }

  lifecycle {
    ignore_changes = [input]
  }
}
EOT
tf apply -auto-approve | tail -1
tf plan -var replicas=5 | grep -E 'Plan:|No changes'
```

```text
Apply complete! Resources: 1 added, 0 changed, 1 destroyed.
No changes. Your infrastructure matches the configuration.
```

**Check:** there is a difference, but Terraform does not fix it. This is done when automation changes the number of copies.

## Part 7. Data from outside

```bash
echo '{"region":"eu"}' > settings.json
cat > main.tf <<'EOT'
terraform {
  required_providers {
    local = { source = "hashicorp/local", version = "~> 2.5" }
  }
}

data "local_file" "settings" { filename = "${path.module}/settings.json" }

output "region" { value = jsondecode(data.local_file.settings.content).region }
EOT
tf init | grep success; tf apply -auto-approve | tail -1
```

```text
Terraform has been successfully initialized!
region = "eu"
```

A `data` block reads what Terraform does not manage.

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
