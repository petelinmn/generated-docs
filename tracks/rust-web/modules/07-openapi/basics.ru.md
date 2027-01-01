---
title: "07 · OpenAPI: базовая теория"
lang: ru
track: rust-web
kind: module
doc: basics
slug: 07-openapi
part: 2
tags: [rust, axum, openapi, api-design, documentation]
versions: "Rust 1.101, axum 0.8, utoipa 6.0, utoipa-axum 0.3"
status: draft
updated: 2026-12-31
---

# 07 · OpenAPI: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 02](../02-extractors-and-responses/basics.ru.md), [модуль 05](../05-errors-and-validation/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Мобильное приложение «Лавки чая» пишет другая команда. Они спрашивают: какие есть адреса, какие поля обязательны, что придёт при ошибке? Документ в вики устаревает через неделю. К концу модуля читатель умеет:

- получать описание API из кода;
- раздавать его и показывать как страницу;
- понимать, что в описании проверяет компилятор, а что нет.

## Модель: меню и кухня

Меню в ресторане обещает блюда. Если меню пишет один человек, а готовит другой, однажды в меню останется блюдо, которого нет. Надёжнее печатать меню из карточек, по которым готовит кухня.

**OpenAPI** — формат такого меню: файл JSON или YAML с перечнем адресов, параметров, тел и ответов. Файл называют **спецификацией** (specification), а описание одного типа данных в нём — **схемой** (schema).

```mermaid
flowchart LR
  T[Rust types] --> S[openapi.json]
  H[handlers] --> S
  S --> D[documentation page]
  S --> C[generated clients]
  S --> K[compatibility check]
```

## Подготовка

Проект из [модуля 01](../01-axum-hyper-tower/basics.ru.md):

```bash
cargo add utoipa --features axum_extras
cargo add utoipa-axum serde_json anyhow
cargo add serde --features derive
```

## Описание из кода

```rust
use axum::{Json, extract::Path, http::StatusCode, routing::get};
use serde::{Deserialize, Serialize};
use utoipa::{OpenApi, ToSchema};
use utoipa_axum::{router::OpenApiRouter, routes};

/// A tea in the catalogue.
#[derive(Serialize, Deserialize, ToSchema)]
struct Tea {
    id: u32,
    /// Name shown to customers
    #[schema(example = "Sencha")]
    name: String,
    /// Price in kopecks
    price: u32,
    origin: Option<String>,
}

/// One tea by its number
#[utoipa::path(
    get,
    path = "/teas/{id}",
    params(("id" = u32, Path, description = "Tea number")),
    responses(
        (status = 200, description = "Found", body = Tea),
        (status = 404, description = "No such tea"),
    )
)]
async fn get_tea(Path(id): Path<u32>) -> Result<Json<Tea>, StatusCode> {
    if id != 1 {
        return Err(StatusCode::NOT_FOUND);
    }
    Ok(Json(Tea { id, name: "Sencha".into(), price: 45000, origin: None }))
}

#[derive(OpenApi)]
#[openapi(info(title = "Tea Stall", version = "1.0.0"))]
struct ApiDoc;

fn main() -> anyhow::Result<()> {
    let (router, api) = OpenApiRouter::with_openapi(ApiDoc::openapi())
        .routes(routes!(get_tea))
        .split_for_parts();

    let text = api.to_pretty_json()?;
    let _app: axum::Router = router.route("/openapi.json", get(|| async { Json(api) }));

    let spec: serde_json::Value = serde_json::from_str(&text)?;
    println!("openapi {}", spec["openapi"]);
    println!("{}", serde_json::to_string_pretty(&spec["components"]["schemas"]["Tea"])?);
    let operation = &spec["paths"]["/teas/{id}"]["get"];
    println!("{}: {}", operation["operationId"], operation["summary"]);
    for (status, answer) in operation["responses"].as_object().unwrap() {
        println!("{status}: {}", answer["description"]);
    }
    Ok(())
}
```

```text
openapi "3.1.0"
{
  "description": "A tea in the catalogue.",
  "properties": {
    "id": {
      "format": "int32",
      "minimum": 0,
      "type": "integer"
    },
    "name": {
      "description": "Name shown to customers",
      "example": "Sencha",
      "type": "string"
    },
    "origin": {
      "type": [
        "string",
        "null"
      ]
    },
    "price": {
      "description": "Price in kopecks",
      "format": "int32",
      "minimum": 0,
      "type": "integer"
    }
  },
  "required": [
    "id",
    "name",
    "price"
  ],
  "type": "object"
}
"get_tea": "One tea by its number"
200: "Found"
404: "No such tea"
```

Разбор:

- `ToSchema` превратил структуру в схему. Комментарии `///` стали описаниями, `Option` — необязательным полем: его нет в `required`, а тип допускает `null`.
- `#[utoipa::path]` описывает обработчик: метод, путь, параметры и ответы. Имя функции стало `operationId`: по нему называют методы сгенерированного клиента.
- `routes!(get_tea)` добавляет и маршрут, и описание. Забыть одно из двух нельзя.
- `split_for_parts` отдаёт обычный `Router` и готовую спецификацию. Её раздают по `/openapi.json`.

## Что проверяет компилятор

| Утверждение | Проверяется? |
|---|---|
| поля и типы схемы | да, из самой структуры |
| путь и метод | да, при `routes!` маршрут строится из описания |
| коды ответов | **нет**: `404` написан рукой |
| тип параметра | нет, если указан строкой в `params` |

Поэтому описание ошибок подкрепляют [тестами](../05-errors-and-validation/basics.ru.md): запрос несуществующего чая обязан вернуть 404.

## Страница документации

Спецификацию показывают Swagger UI, Scalar или Redoc. Для axum есть готовые крейты `utoipa-swagger-ui` и `utoipa-scalar`: они добавляют маршрут со страницей.

> ⚠️ Проверить: крейты со страницами документации описаны по их документации и в модуле не запускались.

## Когда использовать

| Критерий | Из кода | Спецификация вручную |
|---|---|---|
| расхождение с кодом | маловероятно | нужна проверка |
| договориться до разработки | неудобно | удобно |
| порог входа | атрибуты | знание формата |
| один договор на несколько языков | нет | да |

Аналоги: [FastAPI](../../../fastapi/overview.ru.md) строит описание сам по аннотациям; в [ASP.NET Core](../../../aspnet-core/modules/11-openapi-and-versioning/overview.ru.md) это встроенная возможность. В Rust атрибуты пишут явно.

## Попробуйте сами

<details>
<summary>Уберите `Option` у `origin`. Что изменится в схеме?</summary>


`origin` попадёт в `required`, а тип станет просто `string`.


</details>

<details>
<summary>Удалите из атрибута строку `status = 404`. Сломается ли сборка?</summary>


Нет. Обработчик по-прежнему вернёт 404, но клиенты об этом не узнают.


</details>

## Ошибки новичка

- ❌ Верить, что описание ответов проверено → ✅ тесты.
- ❌ Отдавать сущность базы как схему ответа → ✅ отдельный тип ответа.
- ❌ Менять имя функции, не думая об `operationId` → ✅ задать его явно.

## Итоги

- Спецификация — договор с клиентами.
- Типы и маршруты попадают в неё из кода.
- Ответы и ошибки описывает человек, и их проверяют тестами.

**Дальше:** сервис сам становится клиентом чужого API — [модуль 08](../08-http-client/overview.ru.md).

## Связанные материалы

- [Ошибки и проверка данных](../05-errors-and-validation/overview.ru.md)
- [Аутентификация и безопасность](../06-authentication/overview.ru.md)
- [OpenAPI в ASP.NET Core](../../../aspnet-core/modules/11-openapi-and-versioning/overview.ru.md)
- [Проектирование API](../../../system-design/modules/05-api-design/overview.ru.md)

## Источники

- [utoipa](https://docs.rs/utoipa/6.0.0/utoipa/)
- [utoipa-axum](https://docs.rs/utoipa-axum/0.3.0/utoipa_axum/)
- [OpenAPI 3.1](https://spec.openapis.org/oas/v3.1.0.html)
