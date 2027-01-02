---
title: "Practicum: Testing and policy"
lang: en
track: terraform
kind: module
doc: practice
slug: 08-testing-and-policy
part: 2
tags: [terraform, testing, validation, policy-as-code, linting]
versions: "Terraform 1.17"
status: draft
updated: 2027-01-02
---

# Practicum: Testing and policy

🌐 [Русский](practice.ru.md) · **English**

The rules of a configuration are checked with tests without creating resources, and then a test catches a mistake.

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
variable "environment" { type = string }
variable "replicas" { type = number }

resource "terraform_data" "app" {
  input = { name = "shop-${var.environment}", replicas = var.replicas }

  lifecycle {
    precondition {
      condition     = var.environment != "prod" || var.replicas >= 2
      error_message = "Production needs at least two replicas."
    }
  }
}
output "name" { value = terraform_data.app.input.name }
EOT
tf init | grep success
```

```text
Terraform has been successfully initialized!
```

## Part 1. Quick checks

```bash
tf fmt -check && tf validate
tf plan -var environment=prod -var replicas=1 | grep -E 'Error|two replicas'
```

```text
Success! The configuration is valid.
Error: Resource precondition failed
Production needs at least two replicas.
```

## Part 2. Tests

```bash
mkdir tests
cat > tests/app.tftest.hcl <<'EOT'
run "name_has_prefix" {
  command = plan
  variables {
    environment = "dev"
    replicas    = 1
  }
  assert {
    condition     = output.name == "shop-dev"
    error_message = "unexpected name: ${output.name}"
  }
}

run "prod_needs_two_replicas" {
  command = plan
  variables {
    environment = "prod"
    replicas    = 1
  }
  expect_failures = [terraform_data.app]
}
EOT
tf test
```

```text
tests/app.tftest.hcl... in progress
  run "name_has_prefix"... pass
  run "prod_needs_two_replicas"... pass
tests/app.tftest.hcl... tearing down
tests/app.tftest.hcl... pass
Success! 2 passed, 0 failed.
```

**Check:** the second test checks that a bad setting is refused. `command = plan` creates nothing.

## Part 3. Break and catch

```bash
sed -i 's/>= 2/>= 1/; s/shop-/store-/' main.tf
tf test | grep -E 'fail$|unexpected name|expected failure|Failure'; echo "exit code ${PIPESTATUS[0]}"
sed -i 's/>= 1$/>= 2/; s/store-/shop-/' main.tf; tf test | tail -1
```

```text
  run "name_has_prefix"... fail
unexpected name: store-dev
  run "prod_needs_two_replicas"... fail
tests/app.tftest.hcl... fail
Failure! 0 passed, 2 failed.
Error: Missing expected failure
exit code 1
Success! 2 passed, 0 failed.
```

**Check:** the tests found both the renaming and the weakened rule.

## Part 4. Real creation

```bash
cat > tests/apply.tftest.hcl <<'EOT'
run "create" {
  variables {
    environment = "test"
    replicas    = 2
  }
  assert {
    condition     = terraform_data.app.id != ""
    error_message = "no id"
  }
}
EOT
tf test -filter=tests/apply.tftest.hcl; ls terraform.tfstate
```

```text
tests/apply.tftest.hcl... in progress
  run "create"... pass
tests/apply.tftest.hcl... tearing down
tests/apply.tftest.hcl... pass
Success! 1 passed, 0 failed.
ls: cannot access 'terraform.tfstate': No such file or directory
```

**Check:** without `command = plan` a test creates resources and removes them itself. It does not touch your state.

## Part 5. A mock provider

```bash
cat > file.tf <<'EOT'
terraform {
  required_providers {
    local = { source = "hashicorp/local", version = "~> 2.5" }
  }
}
resource "local_file" "config" {
  filename = "${path.module}/app.conf"
  content  = "name=${terraform_data.app.input.name}"
}
EOT
cat > tests/mock.tftest.hcl <<'EOT'
mock_provider "local" {}
run "config_has_name" {
  variables {
    environment = "dev"
    replicas    = 1
  }
  assert {
    condition     = local_file.config.content == "name=shop-dev"
    error_message = "wrong config"
  }
}
EOT
tf init | grep success; tf test -filter=tests/mock.tftest.hcl | tail -1; ls app.conf
```

```text
Terraform has been successfully initialized!
Success! 1 passed, 0 failed.
ls: cannot access 'app.conf': No such file or directory
```

**Check:** the test passed but there is no file: the provider was a mock. This is how cloud code is checked without a cloud.

## Part 6. A check after deployment

```bash
cat > check.tf <<'EOT'
check "enough_replicas" {
  assert {
    condition     = terraform_data.app.input.replicas >= 3
    error_message = "Three replicas are recommended."
  }
}
EOT
tf apply -auto-approve -var environment=dev -var replicas=1 | grep -E 'Warning|recommended|Apply'
```

```text
Warning: Check block assertion failed
Three replicas are recommended.
Apply complete! Resources: 2 added, 0 changed, 0 destroyed.
```

**Check:** `check` warns but does not stop the apply.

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
