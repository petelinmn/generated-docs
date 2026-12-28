---
title: "Секреты и окружения: базовая теория"
lang: ru
track: cicd
kind: module
doc: basics
slug: 06-secrets-and-environments
part: 1
tags: [github-actions,secrets,environments,github-token,permissions,deployment]
versions: "GitHub Actions, act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-28
---

# Секреты и окружения: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [05 · Синтаксис workflow](../05-workflow-syntax/basics.ru.md). Workflow проверены actionlint 1.7.12 и запущены локально через act 0.2.99 (`act -P ubuntu-latest=catthehacker/ubuntu:act-latest`). В выводе — строки лога act (`[Workflow/job] | …`): на GitHub лог оформлен иначе, но шаги выполняются те же. Длинные пути сокращены до `…`. В act секреты и переменные передаются флагами `--secret` и `--var`, окружения и их защита не эмулируются.

## О чём этот модуль

Конвейеру нужны пароли, токены и адреса, которые нельзя хранить в коде: утечка в репозитории означает компрометацию. В GitHub Actions для этого есть секреты, переменные и окружения (environments) с правилами защиты. Модуль объясняет, чем секрет отличается от переменной, как уровни хранения переопределяют друг друга, что делает маскирование в журнале и чего оно не делает, и как окружение требует одобрения; сквозной сценарий моделирует эти правила на Python. Опирается на [модуль 05](../05-workflow-syntax/basics.ru.md): секреты и переменные доступны через контексты `secrets` и `vars` и вычисляются выражениями.

К концу модуля читатель умеет:

- отличить секрет от переменной и выбрать, что куда класть;
- объяснить приоритет организации, репозитория и окружения;
- понимать пределы маскирования секретов в журнале;
- защитить выпуск правилом одобрения окружения.

## Секреты и переменные

| | Секрет (`secrets`) | Переменная (`vars`) |
|---|---|---|
| Хранение | зашифрован, значение после сохранения не показывается | открытым текстом |
| В логах | маскируется `***` | печатается как есть |
| В `if` | недоступен | доступна |
| Уровни | организация, репозиторий, окружение | организация, репозиторий, окружение |
| Где задать | Settings → Secrets and variables → Actions или `gh secret set` | там же или `gh variable set` |

```yaml
name: Secrets
on: workflow_dispatch
permissions:
  contents: read
jobs:
  deploy:
    runs-on: ubuntu-latest
    environment: staging
    env:
      HAS_TOKEN: ${{ secrets.API_TOKEN != '' }}
    steps:
      - run: echo "region=${{ vars.REGION }}"
      - name: Use the secret
        env:
          API_TOKEN: ${{ secrets.API_TOKEN }}
        run: |
          echo "token: $API_TOKEN"
          echo "length: ${#API_TOKEN}"
          echo "base64: $(printf %s "$API_TOKEN" | base64)"
      - if: env.HAS_TOKEN == 'true'
        run: echo "token is configured"
      - run: echo "missing secret is '${{ secrets.NOT_SET }}'"
```

```console
$ act workflow_dispatch -W .github/workflows/secrets.yml --secret API_TOKEN=s3cr3t-value --var REGION=eu-west
[Secrets/deploy]   | region=eu-west
[Secrets/deploy]   | token: ***
[Secrets/deploy]   | length: 12
[Secrets/deploy]   | base64: czNjcjN0LXZhbHVl
[Secrets/deploy]   | token is configured
[Secrets/deploy]   | missing secret is ''
[Secrets/deploy] 🏁  Job succeeded
```

- `token: ***` — точное значение секрета замаскировано.
- `length: 12` — длина и прочие свойства не секретны.
- `base64: czNjcjN0LXZhbHVl` — **утечка**: преобразованный секрет не маскируется, его легко декодировать. Как защищаться — в [продвинутой теории](advanced.ru.md#пределы-маскирования).
- `missing secret is ''` — несуществующий секрет даёт пустую строку без ошибки.
- `HAS_TOKEN` — флаг наличия секрета для условий (секрет в `if` использовать нельзя).

Правило передачи: секрет — в `env` шага, в скрипте — переменная оболочки (`"$API_TOKEN"` в кавычках). Подстановка `${{ secrets.X }}` прямо в `run` вставляет значение в текст скрипта.

## Имена секретов и переменных

- Только латинские буквы, цифры и `_`, без пробелов.
- Не начинаются с `GITHUB_` и с цифры.
- Регистр не важен: GitHub хранит имена секретов в верхнем регистре.

## Окружения

```yaml
jobs:
  deploy:
    runs-on: ubuntu-latest
    environment:
      name: production
      url: https://example.com
```

Окружение задаётся в Settings → Environments. У него есть:

| Что | Зачем |
|---|---|
| Секреты и переменные окружения | разные значения для `staging` и `production` под одним именем |
| Required reviewers | job ждёт одобрения человека |
| Wait timer | задержка перед запуском job |
| Deployment branches and tags | из каких веток и тегов можно разворачивать |
| `url` | ссылка на развёрнутое приложение в интерфейсе запуска |

Для приватных репозиториев на плане GitHub Free окружения недоступны (на Pro и Team — доступны, но required reviewers и wait timer — только в публичных репозиториях).

## Права GITHUB_TOKEN

Для каждого job GitHub создаёт `GITHUB_TOKEN` (`${{ secrets.GITHUB_TOKEN }}` или `${{ github.token }}`). Его права задают явно, по принципу минимальных привилегий:

```yaml
permissions:
  contents: read
```

Подробно — в [продвинутой теории](advanced.ru.md#права-github_token).

## Типичные ошибки новичков

- ❌ Секрет в YAML или в коде → ✅ только в Secrets.
- ❌ `run: deploy --token ${{ secrets.TOKEN }}` → ✅ `env: TOKEN: …` и `"$TOKEN"`.
- ❌ Печатать секрет «для отладки» в изменённом виде → ✅ печатать только факт наличия или длину.
- ❌ Не задавать `permissions` → ✅ права токена зависят от настроек репозитория и могут быть шире нужного.
- ❌ Ждать секреты в PR из форка → ✅ их там нет by design.

## Аналогия: сейф с ключами в офисе

Общий ключ от здания лежит в сейфе организации, у отдела — свой ключ от кабинета, а в серверной — отдельный. Когда один и тот же ключ запрашивают, выдаётся самый специфичный из доступных (окружение, затем репозиторий, затем организация). Охранник вычёркивает ключ из журнала посещений, но если кто-то записал его зашифрованным или перевёрнутым, запись останется.

```mermaid
flowchart TD
  R[request API_KEY in production] --> E{environment has it?}
  E -->|yes| V1[use environment value]
  E -->|no| P{repository has it?}
  P -->|yes| V2[use repository value]
  P -->|no| O[organization value or empty]
```

## Сценарий: приоритет, маска и одобрение

`resolve` ищет значение сначала в окружении, потом в репозитории, потом в организации и возвращает пустую строку, если ничего нет. `valid_name` проверяет правила имён. `Log` маскирует точные значения секретов, как делает раннер. `deploy` моделирует обязательных проверяющих окружения. Значения вымышленные. Скрипт `secrets.py` использует только стандартную библиотеку (Python 3.13):

```python
import base64
import re

# Three levels; the most specific one wins: environment > repository > organization.
ORG  = {"REGISTRY": "org.registry.local", "API_KEY": "org-key"}
REPO = {"API_KEY": "repo-key-123"}
ENV  = {"production": {"API_KEY": "prod-key-999"}, "staging": {}}

def resolve(name, environment=None):
    for level in (ENV.get(environment, {}), REPO, ORG):
        if name in level:
            return level[name]
    return ""            # missing secrets are empty strings, not errors

def valid_name(name):
    """Rule: letters, digits, underscore; no leading digit; no GITHUB_ prefix."""
    return bool(re.fullmatch(r"[A-Za-z_][A-Za-z0-9_]*", name)) and not name.upper().startswith("GITHUB_")

class Log:
    """Masks exact secret values in output, like the runner does."""
    def __init__(self, secrets): self.secrets, self.lines = secrets, []
    def write(self, line):
        for s in self.secrets:
            if s: line = line.replace(s, "***")
        self.lines.append(line)

print("staging  :", resolve("API_KEY", "staging"))
print("production:", resolve("API_KEY", "production"))
print("org only :", resolve("REGISTRY", "production"), "| missing:", repr(resolve("NOPE")))
print("names:", {n: valid_name(n) for n in ("API_KEY", "1KEY", "GITHUB_TOKEN2", "my-key")})

key = resolve("API_KEY", "production")
log = Log([key])
log.write(f"calling api with {key}")
log.write(f"encoded: {base64.b64encode(key.encode()).decode()}")     # derived value
log.write(f"reversed: {key[::-1]}")
print(*log.lines, sep="\n")

# Environment protection: a deployment waits for approval.
def deploy(environment, approved_by):
    required = {"production": 1, "staging": 0}[environment]
    return "deployed" if len(approved_by) >= required else "waiting for review"
print("staging:", deploy("staging", []), "| production:", deploy("production", []), "->", deploy("production", ["lead"]))
```

```text
staging  : repo-key-123
production: prod-key-999
org only : org.registry.local | missing: ''
names: {'API_KEY': True, '1KEY': False, 'GITHUB_TOKEN2': False, 'my-key': False}
calling api with ***
encoded: cHJvZC1rZXktOTk5
reversed: 999-yek-dorp
staging: deployed | production: waiting for review -> deployed
```

### Разбор

- Приоритет: для `staging` у окружения нет своего значения, поэтому берётся значение репозитория (`repo-key-123`); для `production` окружение переопределяет его (`prod-key-999`). `REGISTRY` задан только на уровне организации и виден везде. Отсутствующий секрет даёт пустую строку, а не ошибку: пропущенная настройка проявится позже как отказ в доступе.
- Имена: `API_KEY` подходит; `1KEY` (начинается с цифры), `GITHUB_TOKEN2` (зарезервированный префикс) и `my-key` (дефис) отвергаются.
- Маскирование: точное значение в журнале заменено на `***`, но производные формы — base64 (`cHJvZC1rZXktOTk5`) и перевёрнутая строка — остались. Поэтому секреты не печатают, не преобразуют и не передают в аргументах команд, которые выводят их сами.
- Окружение: `staging` выпускает сразу, а `production` ждёт проверяющего (`waiting for review`) и выпускает после одобрения. Секреты окружения доступны заданию только после этого одобрения.

## Когда что использовать

| Что хранить | Подходит | Не подходит, лучше |
|---|---|---|
| секрет | токены, пароли, ключи | несекретные настройки: переменная |
| переменная (`vars`) | адреса, флаги, версии | всё, что нельзя показывать в журнале |
| секрет окружения | ключи выпуска в production | общие значения всех окружений: репозиторий |
| OIDC вместо долгоживущего ключа | вход в облако без хранения пароля | система без поддержки OIDC |

Сравнение: внешние хранилища (HashiCorp Vault, облачные менеджеры секретов) дают ротацию и аудит, а секрет GitHub проще, но статичен; безопаснее всего короткоживущие токены по OIDC ([безопасность конвейера](../14-pipeline-security/basics.ru.md)). Права встроенного `GITHUB_TOKEN` описаны ниже в модуле.

## Попробуйте сами

1. Вызовите `resolve("API_KEY")` без окружения. Что вернётся?
2. Добавьте в `Log` второй секрет, равный части значения. Замаскируется ли оставшаяся часть?
3. Почему секрет в переменной `vars` — ошибка?

<details>
<summary>Ответы</summary>

1. `repo-key-123`: окружения нет, действует уровень репозитория.
2. Маскируется только то, что передано как секрет: часть значения, не зарегистрированная отдельно, остаётся видимой. Секреты регистрируют целиком, а не фрагментами.
3. Переменная хранится открытым текстом и печатается в журнале как есть; любой, кто видит журнал или настройки, получает значение.

</details>

## Итоги

- Секрет шифруется и маскируется в журнале, переменная — открытый текст.
- Побеждает самый специфичный уровень: окружение, репозиторий, организация.
- Маскирование покрывает точное значение; производные формы раскрывают секрет.
- Защита окружения (одобрение) ограничивает, кто и когда использует секреты выпуска.

**Дальше:** значения защищены; как не повторять одни и те же шаги в десятках репозиториев — переиспользуемые workflow и действия — в модуле [«Переиспользование»](../07-reusable-workflows-and-actions/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [05 · Синтаксис workflow](../05-workflow-syntax/overview.ru.md)
- Секреты в Kubernetes: [ConfigMap и Secret](../../../kubernetes/modules/07-config-and-secrets/overview.ru.md)

## Источники

- [GitHub Docs: Using secrets in GitHub Actions](https://docs.github.com/en/actions/how-tos/write-workflows/choose-what-workflows-do/use-secrets)
- [GitHub Docs: Secrets reference](https://docs.github.com/en/actions/reference/security/secrets)
- [GitHub Docs: Variables reference](https://docs.github.com/en/actions/reference/workflows-and-actions/variables)
- [GitHub Docs: Deployments and environments](https://docs.github.com/en/actions/reference/workflows-and-actions/deployments-and-environments)
- [GitHub Docs: Managing environments for deployment](https://docs.github.com/en/actions/how-tos/deploy/configure-and-manage-deployments/manage-environments)
