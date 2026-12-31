---
title: "07 · OpenAPI: продвинутая теория"
lang: ru
track: rust-web
kind: module
doc: advanced
slug: 07-openapi
part: 2
tags: [rust, axum, openapi, api-design, documentation]
versions: "Rust 1.101, axum 0.8, utoipa 6.0, utoipa-axum 0.3"
status: draft
updated: 2026-12-31
---

# 07 · OpenAPI: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Ограничения, ошибки, безопасность

```rust
use serde::{Deserialize, Serialize};
use utoipa::{
    IntoParams, Modify, OpenApi, ToSchema,
    openapi::security::{Http, HttpAuthScheme, SecurityScheme},
};

#[derive(Deserialize, ToSchema)]
#[serde(rename_all = "camelCase", deny_unknown_fields)]
struct NewOrder {
    #[schema(minimum = 1, maximum = 100)]
    quantity: u32,
    #[schema(min_length = 1, max_length = 200)]
    delivery_address: String,
    payment: Payment,
}

#[derive(Deserialize, ToSchema)]
#[serde(tag = "kind", rename_all = "lowercase")]
enum Payment {
    Cash,
    Card { token: String },
}

#[derive(Serialize, ToSchema)]
struct Problem {
    title: String,
    status: u16,
}

#[derive(Deserialize, IntoParams)]
#[into_params(parameter_in = Query)]
struct Paging {
    /// Page size
    #[param(minimum = 1, maximum = 100, default = 20)]
    limit: Option<u32>,
}

/// Place an order
#[utoipa::path(
    post,
    path = "/orders",
    params(Paging),
    request_body = NewOrder,
    responses(
        (status = 201, description = "Created", headers(("location" = String))),
        (status = 422, description = "Invalid order", body = Problem, content_type = "application/problem+json"),
    ),
    security(("token" = []))
)]
async fn create() {}

struct Security;

impl Modify for Security {
    fn modify(&self, openapi: &mut utoipa::openapi::OpenApi) {
        let bearer = SecurityScheme::Http(Http::new(HttpAuthScheme::Bearer));
        openapi.components.get_or_insert_default().add_security_scheme("token", bearer);
    }
}

#[derive(OpenApi)]
#[openapi(paths(create), modifiers(&Security))]
struct ApiDoc;

fn main() -> anyhow::Result<()> {
    let spec = serde_json::to_value(ApiDoc::openapi())?;
    let schemas = &spec["components"]["schemas"];
    println!("{}", schemas["NewOrder"]["properties"]);
    println!("required {}", schemas["NewOrder"]["required"]);
    println!("{}", schemas["Payment"]["oneOf"][1]);
    println!("{}", spec["paths"]["/orders"]["post"]["parameters"][0]);
    println!("{}", spec["components"]["securitySchemes"]);
    Ok(())
}
```

```text
{"deliveryAddress":{"maxLength":200,"minLength":1,"type":"string"},"payment":{"$ref":"#/components/schemas/Payment"},"quantity":{"format":"int32","maximum":100,"minimum":1,"type":"integer"}}
required ["quantity","deliveryAddress","payment"]
{"properties":{"kind":{"enum":["card"],"type":"string"},"token":{"type":"string"}},"required":["token","kind"],"type":"object"}
{"description":"Page size","in":"query","name":"limit","required":false,"schema":{"default":20,"format":"int32","maximum":100,"minimum":1,"type":"integer"}}
{"token":{"scheme":"bearer","type":"http"}}
```

Разбор:

- `utoipa` понимает атрибуты `serde`: `deliveryAddress` записан так, как его увидит клиент, а помеченное перечисление стало `oneOf` с полем `kind`.
- `minimum` и `max_length` только **описывают**. Проверяет их [слой проверки данных](../05-errors-and-validation/advanced.ru.md): без него запрос с `quantity: 1000` пройдёт. Держите числа в общих константах.
- `IntoParams` описывает строку запроса той же структурой, которую принимает `Query`.
- Схема безопасности добавляется через `Modify`; `security(…)` лишь сообщает о ней. Доступ по-прежнему проверяет [извлекатель](../06-authentication/basics.ru.md).

## Спецификация в репозитории

Тест сравнивает текущее описание с сохранённым файлом:

```rust
#[test]
fn specification_is_up_to_date() {
    let current = ApiDoc::openapi().to_pretty_json().unwrap();
    let saved = std::fs::read_to_string("openapi.json").unwrap_or_default();
    if std::env::var_os("UPDATE_SPEC").is_some() {
        std::fs::write("openapi.json", current).unwrap();
    } else {
        assert!(current.trim() == saved.trim(), "run UPDATE_SPEC=1 cargo test");
    }
}
```

Изменение договора становится видимым в ревью: в pull request меняется `openapi.json`. Дальше несовместимые изменения находят автоматически. Принцип:

```rust
use serde_json::{Value, json};
use std::collections::BTreeSet;

fn names(list: &Value) -> BTreeSet<&str> {
    list.as_array().into_iter().flatten().filter_map(Value::as_str).collect()
}

/// Changes that break existing clients. A demo: real tools check much more.
fn breaking(old: &Value, new: &Value) -> Vec<String> {
    let mut problems = Vec::new();
    for (path, methods) in old["paths"].as_object().unwrap() {
        for method in methods.as_object().unwrap().keys() {
            if new["paths"][path][method].is_null() {
                problems.push(format!("removed {method} {path}"));
            }
        }
    }
    let new_schemas = &new["components"]["schemas"];
    for (name, schema) in old["components"]["schemas"].as_object().unwrap() {
        let required = names(&schema["required"]);
        for field in names(&new_schemas[name]["required"]).difference(&required) {
            problems.push(format!("{name}.{field} became required"));
        }
    }
    problems
}

fn main() {
    let old = json!({
        "paths": { "/teas": { "get": {} }, "/teas/{id}": { "get": {}, "delete": {} } },
        "components": { "schemas": { "NewOrder": { "required": ["quantity"] } } }
    });
    let new = json!({
        "paths": { "/teas": { "get": {}, "post": {} }, "/teas/{id}": { "get": {} } },
        "components": { "schemas": { "NewOrder": { "required": ["quantity", "address"] } } }
    });
    for problem in breaking(&old, &new) {
        println!("{problem}");
    }
}
```

```text
removed delete /teas/{id}
NewOrder.address became required
```

Добавленный `POST` не мешает никому. Удалённый `DELETE` и новое обязательное поле ломают существующих клиентов. Готовые инструменты, например `oasdiff`, знают сотни таких правил, в том числе для ответов, где всё наоборот: там опасно **удалять** поля.

| Изменение | В запросе | В ответе |
|---|---|---|
| новое необязательное поле | безопасно | безопасно, если клиент терпит лишнее |
| новое обязательное поле | ломает | безопасно |
| удалить поле | ломает при `deny_unknown_fields` | ломает |
| новое значение перечисления | безопасно | может сломать |

## Связанные материалы

- [Ошибки и проверка данных](../05-errors-and-validation/overview.ru.md)
- [Аутентификация и безопасность](../06-authentication/overview.ru.md)
- [OpenAPI в ASP.NET Core](../../../aspnet-core/modules/11-openapi-and-versioning/overview.ru.md)
- [Проектирование API](../../../system-design/modules/05-api-design/overview.ru.md)

## Источники

- [ToSchema](https://docs.rs/utoipa/6.0.0/utoipa/derive.ToSchema.html)
- [Modify](https://docs.rs/utoipa/6.0.0/utoipa/trait.Modify.html)
- [oasdiff](https://github.com/oasdiff/oasdiff)
