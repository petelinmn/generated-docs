# Generated Docs — база знаний

🌐 **Русский** · [English](README.en.md)

Учебные материалы по технологиям, сгенерированные Claude по единым правилам и проверенные на практике. Каждая тема описана на русском и английском и генерируется до нужного уровня детализации: от базовой теории до запускаемых примеров с тестами.

## Треки

### Computer Science

| Трек | О чём |
|---|---|
| [Алгоритмы и структуры данных](tracks/algorithms/overview.ru.md) | сложность, массивы и списки, хеш-таблицы, сортировки, деревья, графы, динамическое программирование |
| [Архитектура компьютера](tracks/computer-architecture/overview.ru.md) | представление данных, процессор, ассемблер, кеши, конвейер, модели памяти |
| [Операционные системы](tracks/operating-systems/overview.ru.md) | процессы, планирование, синхронизация, виртуальная память, файловые системы |
| [Компьютерные сети](tracks/networks/overview.ru.md) | IP, TCP и UDP, DNS, HTTP, TLS, сокеты, диагностика |
| [Дискретная математика и теория вычислений](tracks/theory-of-computation/overview.ru.md) | логика, графы, автоматы, вычислимость, P и NP |
| [Компиляторы и языки программирования](tracks/compilers/overview.ru.md) | лексер и парсер, типы, байт-код, оптимизации, сборка мусора, JIT |

### Языки

| Трек | О чём |
|---|---|
| [C#](tracks/csharp/overview.ru.md) | язык, async, ASP.NET Core, EF Core, тестирование, производительность<br>↳ [Внутреннее устройство .NET](tracks/dotnet-internals/overview.ru.md): IL и JIT, сборки, память и сборщик мусора, потоки, дампы и трассы<br>↳ [Roslyn](tracks/roslyn/overview.ru.md): синтаксические деревья, семантика, анализаторы, исправления кода, генераторы<br>↳ [AI на .NET](tracks/dotnet-ai/overview.ru.md): Microsoft.Extensions.AI, вызов инструментов, RAG, MCP, агенты<br>↳ [ASP.NET Core](tracks/aspnet-core/overview.ru.md): хостинг, middleware, маршрутизация, Minimal API и MVC, аутентификация, кэширование, Kestrel, развёртывание<br>↳ [Entity Framework Core](tracks/entity-framework-core/overview.ru.md): DbContext, моделирование, LINQ-запросы, связи, миграции, отслеживание изменений, конкурентность, производительность, тесты<br>↳ [Blazor](tracks/blazor/overview.ru.md): компоненты Razor, режимы отрисовки, формы, DI, JS interop, аутентификация, bUnit, производительность<br>↳ [Unity](tracks/unity/overview.ru.md): редактор, компоненты и скрипты на C#, физика, интерфейс, рендеринг, производительность, DOTS, сборка<br>↳ [WPF](tracks/wpf/overview.ru.md): XAML, компоновка, привязка данных, MVVM, стили и шаблоны, производительность, тесты<br>↳ [Windows Forms](tracks/winforms/overview.ru.md): формы и элементы, события, компоновка, привязка данных, DataGridView, GDI+, DPI, тесты |
| [Веб-платформа](tracks/web-platform/overview.ru.md) | HTML, семантика, CSS и каскад, раскладка, доступность, рендеринг, загрузка, Core Web Vitals |
| [JavaScript](tracks/javascript/overview.ru.md) | язык, прототипы, асинхронность, модули, Node.js, браузер<br>↳ [TypeScript](tracks/typescript/overview.ru.md): система типов, дженерики, условные типы, конфигурация, vitest<br>↳ [React](tracks/react/overview.ru.md): компоненты, JSX, состояние, хуки, производительность, тестирование<br>↳ [RxJS](tracks/rxjs/overview.ru.md): потоки и подписки, операторы, комбинирование, Subject, ошибки, тестирование<br>↳ [Angular](tracks/angular/overview.ru.md): компоненты, сигналы, DI, маршрутизация, формы, HTTP, SSR, производительность<br>↳ [Vue](tracks/vue/overview.ru.md): реактивность, компоненты, маршрутизация, Pinia, тесты, SSR |
| [Python](tracks/python/overview.ru.md) | язык, типизация, asyncio, pytest, FastAPI, работа с данными<br>↳ [Django](tracks/django/overview.ru.md): ORM и миграции, представления и шаблоны, формы, админка, аутентификация, REST framework, производительность<br>↳ [FastAPI](tracks/fastapi/overview.ru.md): параметры и модели, зависимости, асинхронность, база, аутентификация, тесты, ASGI, эксплуатация<br>↳ [SQLAlchemy](tracks/sqlalchemy/overview.ru.md): Core и ORM, сессия, связи и загрузка, Alembic, async, конкурентность, производительность<br>↳ [NumPy](tracks/numpy/overview.ru.md): массивы, индексация, broadcasting, типы, производительность<br>↳ [pandas и анализ данных](tracks/pandas/overview.ru.md): NumPy, DataFrame, очистка, группировки и соединения, временные ряды, графики, Polars |
| [Go](tracks/golang/overview.ru.md) | типы и интерфейсы, ошибки, горутины и каналы, HTTP-сервисы, память и профилирование<br>↳ [Go: конкурентность](tracks/go-concurrency/overview.ru.md): паттерны, отмена, конвейеры, обратное давление, модель памяти, отладка<br>↳ [Go: веб-сервисы](tracks/go-web/overview.ru.md): net/http, middleware, chi, Gin и Echo, OpenAPI, тесты, надёжность, наблюдаемость<br>↳ [Go: базы данных](tracks/go-databases/overview.ru.md): database/sql, pgx, sqlc, GORM, транзакции, миграции, тесты, производительность<br>↳ [Go: микросервисы](tracks/go-microservices/overview.ru.md): gRPC, брокеры, outbox и саги, устойчивость, наблюдаемость<br>↳ [Операторы Kubernetes на Go](tracks/kubernetes-operators/overview.ru.md): client-go, CRD, controller-runtime, Kubebuilder, согласование, webhooks, тесты |
| [Rust](tracks/rust/overview.ru.md) | владение и заимствование, трейты, ошибки, многопоточность и async, unsafe, производительность<br>↳ [Rust: async и Tokio](tracks/rust-async/overview.ru.md): Future и исполнитель, задачи, каналы, отмена, остановка, потоки, Pin<br>↳ [Rust: веб-сервисы](tracks/rust-web/overview.ru.md): axum, hyper и Tower, извлекатели, middleware, ошибки, безопасность, наблюдаемость<br>↳ [Rust: базы данных](tracks/rust-databases/overview.ru.md): sqlx, Diesel, SeaORM, транзакции, миграции, тесты, производительность<br>↳ [Rust: консольные утилиты](tracks/rust-cli/overview.ru.md): clap, ошибки, конфигурация, TUI, распространение<br>↳ [Rust: системное программирование](tracks/rust-systems/overview.ru.md): unsafe, FFI, атомики, аллокаторы, lock-free<br>↳ [Rust и WebAssembly](tracks/rust-wasm/overview.ru.md): wasm-bindgen, Web API, WASI, компонентная модель<br>↳ [Rust: встраиваемые системы](tracks/rust-embedded/overview.ru.md): no_std, регистры и HAL, прерывания, Embassy, RTIC |

### Реляционные базы данных

| Трек | О чём |
|---|---|
| [SQL](tracks/sql/overview.ru.md) | SELECT и соединения, агрегация, оконные функции, CTE, индексы и планы, транзакции, проектирование схемы, диалекты |
| [PostgreSQL](tracks/postgresql/overview.ru.md) | реляционная модель, SQL, схема и DDL, индексы, транзакции, репликация, резервное копирование |
| [Microsoft SQL Server](tracks/mssql/overview.ru.md) | T-SQL, схема и DDL, индексы, транзакции и блокировки, планы запросов, эксплуатация |
| [Oracle Database](tracks/oracle/overview.ru.md) | архитектура, типы и ограничения, транзакции и undo, индексы, оптимизатор, резервное копирование, высокая доступность<br>↳ [PL/SQL](tracks/plsql/overview.ru.md): блоки, SQL в коде, курсоры, исключения, пакеты, массовая обработка, триггеры |
| [Устройство баз данных](tracks/databases-internals/overview.ru.md) | страницы и буферный пул, B-деревья и LSM, WAL, MVCC, блокировки, оптимизатор, репликация, шардирование |

### NoSQL и аналитика

| Трек | О чём |
|---|---|
| [MongoDB](tracks/mongodb/overview.ru.md) | документная модель, CRUD, моделирование данных, индексы, aggregation pipeline, транзакции, репликация, шардирование, change streams |
| [Redis](tracks/redis/overview.ru.md) | структуры данных, кеширование, персистентность, транзакции и скрипты, потоки, репликация и кластер, вероятностные типы, JSON и поиск, безопасность, внутреннее устройство |
| [OpenSearch](tracks/opensearch/overview.ru.md) | индексы и отображения, анализ текста, поисковые запросы, агрегации, шарды, векторный поиск |
| [ClickHouse](tracks/clickhouse/overview.ru.md) | колоночная аналитика, типы, MergeTree и первичный ключ, материализованные представления, репликация |
| [Data engineering](tracks/data-engineering/overview.ru.md) | конвейеры данных, ETL и ELT, хранилища, форматы, оркестрация, потоки, качество |

### Сообщения и API

| Трек | О чём |
|---|---|
| [REST API](tracks/rest/overview.ru.md) | ресурсы и методы, коды и ошибки, пагинация, кэширование, безопасность, OpenAPI, версионирование |
| [Kafka](tracks/kafka/overview.ru.md) | журнал, темы и партиции, группы потребителей, семантика доставки, репликация, Kafka Connect |
| [RabbitMQ](tracks/rabbitmq/overview.ru.md) | модель AMQP, обменники и очереди, надёжность, кворумные очереди, кластер, безопасность |
| [gRPC и Protocol Buffers](tracks/grpc-and-protobuf/overview.ru.md) | Protocol Buffers, унарные вызовы и стриминг, ошибки и дедлайны, эволюция схемы, перехватчики, безопасность, балансировка, производительность |
| [GraphQL](tracks/graphql/overview.ru.md) | схема и типы, запросы и мутации, резолверы, N+1, авторизация, эволюция API |

### Инфраструктура и DevOps

| Трек | О чём |
|---|---|
| [Linux](tracks/linux/overview.ru.md) | shell, права, процессы, bash-скрипты, systemd, сеть, диагностика |
| [PowerShell](tracks/powershell/overview.ru.md) | конвейер объектов, скрипты и модули, ошибки, удалённое управление, тесты |
| [Git](tracks/git/overview.ru.md) | коммиты, ветки и слияния, удалённые репозитории, rebase, восстановление, внутреннее устройство |
| [Docker](tracks/docker/overview.ru.md) | контейнеры, образы, Dockerfile, тома, сети, Compose, безопасность |
| [Kubernetes](tracks/kubernetes/overview.ru.md) | контейнеры, workload-ы, сеть, Helm, безопасность, GitOps |
| [Terraform и инфраструктура как код](tracks/terraform/overview.ru.md) | HCL, ресурсы и провайдеры, state, модули, окружения, CI, тесты |
| [CI/CD](tracks/cicd/overview.ru.md) | конвейеры, GitHub Actions, тесты и артефакты, секреты, релизы, стратегии развёртывания, GitOps, безопасность цепочки поставок |
| [Облака](tracks/cloud/overview.ru.md) | Azure (с соответствиями AWS и GCP): идентичность, вычисления, хранилище, сети, базы, сообщения, IaC, надёжность и стоимость |
| [Observability](tracks/observability/overview.ru.md) | метрики, логи и трассы: Prometheus, Grafana, Loki, OpenTelemetry, алертинг, SLO |

### Архитектура

| Трек | О чём |
|---|---|
| [Проектирование ПО](tracks/software-design/overview.ru.md) | SOLID, базовые принципы, паттерны GoF, внедрение зависимостей, рефакторинг, архитектурные шаблоны; примеры на C# и Python |
| [Архитектура и system design](tracks/system-design/overview.ru.md) | требования и оценки, масштабирование, кэширование, согласованность, надёжность; примеры на .NET |
| [Распределённые системы](tracks/distributed-systems/overview.ru.md) | сбои и время, модели согласованности, CAP, консенсус (Raft, Paxos), репликация, транзакции, CRDT, тестирование |
| [Микросервисная архитектура](tracks/microservices/overview.ru.md) | монолит и микросервисы, декомпозиция, взаимодействие, данные, устойчивость, саги, наблюдаемость, безопасность, тестирование, развёртывание, миграция, антипаттерны |
| [Тестирование](tracks/testing/overview.ru.md) | виды тестов, юнит-тесты, тестовые дублёры, TDD, интеграционные и контрактные тесты, property-based, мутационное, E2E, нагрузка, стратегия |

### Безопасность

| Трек | О чём |
|---|---|
| [Криптография](tracks/cryptography/overview.ru.md) | хеши и MAC, симметричное и асимметричное шифрование, подписи, PKI и TLS, управление ключами |
| [Безопасность приложений](tracks/application-security/overview.ru.md) | модель угроз, инъекции, XSS, контроль доступа, SSRF, цепочка поставок, безопасная разработка |
| [Идентичность: аутентификация и авторизация](tracks/identity/overview.ru.md) | сессии и токены, JWT, модели авторизации, OAuth 2.0, OpenID Connect, SSO, провайдеры идентичности, атаки и защита |
| [Безопасность инфраструктуры](tracks/infrastructure-security/overview.ru.md) | укрепление хостов, сети, секреты, контейнеры и Kubernetes, облако, IaC, уязвимости, обнаружение и реагирование на инциденты |

### ИИ

| Трек | О чём |
|---|---|
| [Основы машинного обучения](tracks/machine-learning/overview.ru.md) | модели на данных, признаки, обучение и оценка, классические алгоритмы, нейросети |
| [LLM](tracks/llm/overview.ru.md) | как работают LLM, API, tool use, RAG, агенты, MCP, evals<br>↳ [Claude](tracks/claude/overview.ru.md): Claude API, Claude Code, tool use, MCP, агенты и production |

Новую технологию можно добавить в любой момент: `/learn <технология>` создаст трек по тем же правилам.

## Уровни детализации

У каждой темы всегда есть `overview` — краткая версия и карта уровней. Дальше тема генерируется до нужного уровня:

| Уровень | Что | Файлы |
|---|---|---|
| 1 | Базовая теория | `basics.ru.md`, `basics.en.md` |
| 2 | Продвинутая теория | `advanced.ru.md`, `advanced.en.md` |
| 3 | Экспертная теория: почти полный справочник по теме, подвохи, вопросы с собеседований с ответами | `expert.ru.md`, `expert.en.md` |
| 4 | Самопроверка: квиз и упражнения | `quiz.*.md`, `exercises.*.md` |
| 5 | Запускаемые примеры — для нетривиального | `code/examples/`, `code/solutions/` |
| 6 | Тесты — для важного | `code/tests/` |

- На уровнях 1–4 код только внутри md, но перед публикацией он проверяется запуском.
- `level N` — все уровни до N включительно; можно перечислить отдельные уровни: `levels 1,4`.
- Уровень по умолчанию задан для каждого трека: C# и system design — 6 (исчерпывающе, с тестами), остальные — 4.
- Уровень можно поднять в любой момент: недостающие уровни добавятся, существующие файлы не перепишутся.

## Структура

```text
generated-docs/
├── README.md               выбор языка
├── README.ru.md / .en.md   ты здесь
├── PLAN.md                 порядок изучения, этапы, бэклог
├── CLAUDE.md               правила генерации (Claude читает автоматически)
├── _templates/             шаблоны документов
├── tools/check-docs.ps1    автопроверка документации
├── tools/build-epub.ps1    сборка EPUB из трека
├── .claude/skills/         команды /learn, /quiz-me, /verify
└── tracks/<track>/
    ├── overview.ru.md / .en.md   кратко о технологии + дорожная карта
    ├── modules/NN-slug/          темы по порядку изучения
    ├── libraries/<name>/         библиотеки (в kubernetes, docker и linux — tools/)
    ├── recipes/<feature>/        «как реализовать фичу X»
    └── projects/<name>/          ТЗ итоговых проектов + твоё решение в src/
```

## Как работать

1. `/learn python 14 level 2` или `/learn csharp` (уровень по умолчанию трека) — Claude генерирует материал (`status: draft`).
2. Читаешь `overview`, затем `basics`, `advanced`, `expert` — сколько нужно.
3. Если есть `code/`: запускаешь примеры и тесты, меняешь код и смотришь, что ломается.
4. Проходишь `quiz` или `/quiz-me python/14-asyncio` — интерактивный квиз в чате. Решаешь `exercises`.
5. Нужно глубже — `/learn python 14 level 4`: добавятся экспертная теория и самопроверка.
6. `/verify tracks/python/modules/14-asyncio` — независимая проверка → `verified`.

## Команды

| Команда | Что делает |
|---|---|
| `/learn <тема> [level N]` | документация по любой теме до уровня N, или повышение уровня существующей |
| `/quiz-me <track>/<модуль>` | интерактивный квиз: вопросы по одному, разбор ошибок |
| `/verify <путь>` | факты, тесты, перевод, ссылки → `verified` |
| `powershell -NoProfile -ExecutionPolicy Bypass -File tools/check-docs.ps1 [путь]` | автопроверка: пары ru/en, структура, front matter, битые ссылки |
| `powershell -NoProfile -ExecutionPolicy Bypass -File tools/build-epub.ps1 -Track csharp -Lang ru` | книга EPUB из трека для читалки (нужен pandoc); ответы и решения — в конце книги; `-Levels 1,2` ограничивает уровни; результат в `dist/epub/` |

## Запуск примеров

Серверы, скрипты и системные требования — в [лаборатории](labs/README.ru.md).

## Служебные файлы

Эти файлы ведутся только на русском: [PLAN.md](PLAN.md) (план и порядок изучения), [CLAUDE.md](CLAUDE.md) (правила генерации).
