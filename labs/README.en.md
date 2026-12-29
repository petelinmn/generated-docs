# Lab: running the examples

🌐 [Русский](README.ru.md) · **English**

These scripts start the servers you need and turn the code of the documents into runnable files. The documents are the source of the code: after changing them, just export again.

## System requirements

### Common

| What | Requirement | Tested with |
|---|---|---|
| OS | Windows 10/11, macOS or Linux, 64-bit | Windows 11 |
| Python | 3.12 or newer; it runs `lab.py` itself | 3.15.2 |
| Docker | Docker Desktop or Engine with Compose v2, for tracks with a server | 29.6.1, Compose 5.3.0 |
| Editor | VS Code; the Python and Jupyter extensions for `# %%` cells | — |
| Memory | 8 GB minimum, 16 GB to keep several servers running | 32 GB |
| Disk | about 15 GB for all images and the environment; 1–4 GB for one track | — |

You do not need to install `psql`, `clickhouse-client` or `sqlcmd`: the ones inside the containers are used.

### Tracks with a server

| Track | Images, size on disk | Container memory | Ports |
|---|---|---|---|
| `postgresql` | `postgres:17-alpine`, 0.4 GB | 0.1 GB | 5432 (if busy, the next free one) |
| `clickhouse` (2 nodes) | `clickhouse:26.8`, 1.2 GB | 0.9 GB | 8123, 9000 |
| `opensearch` | `opensearch:3.10.1`, 2.9 GB | 1.6 GB | 9200 |
| `mssql` | `mssql/server:2022-latest`, 2.3 GB; x86-64 only | 1.2 GB (needs at least 2 GB) | 1433 |
| `kafka` | `apache/kafka:4.3.1`, 0.7 GB | 0.35 GB | 9092 |
| `rabbitmq` | `rabbitmq:4-management`, 0.45 GB | 0.2 GB | 5672, 15672 |

The ClickHouse module `13-integrations` needs neighbours: `python labs/lab.py up clickhouse 13` starts, along with the two nodes, PostgreSQL, Kafka and the S3-compatible storage SeaweedFS (`chrislusf/seaweedfs:4.57`, a 1.1 GB image, port 8333, keys `learn` / `learn-secret`). The whole stand needs about 2.5 GB of memory.

Separate OpenSearch stands (they all use port 9200, so only one runs at a time):

| Material | What starts | In addition |
|---|---|---|
| `07-cluster-and-shards` | three nodes | about 3.5 GB of memory |
| `11-security` | a node with the security plugin | — |
| `15-elasticsearch` | `elasticsearch:9.6.0` and an OpenSearch node on 9202 for comparison | a 2.3 GB image |
| `opensearch-dashboards` | a node and Dashboards on 5601 | a 2.6 GB image |
| `hybrid-search` | the ordinary node | the `sentence-transformers` package and a model, several GB |

Start such a stand with `python labs/lab.py up opensearch 07`.

### Other tracks

| Track | What you need | How to run |
|---|---|---|
| `python`, `algorithms`, `computer-architecture`, `operating-systems`, `cryptography`, `software-design` | Python only (`up` installs the packages) | `lab.py` |
| `claude` | Python; for requests to the real API, the `ANTHROPIC_API_KEY` variable; requests are paid | `lab.py` |
| `llm` | Python, several GB for `torch` and models; some examples expect Ollama, PostgreSQL with pgvector or Qdrant | `lab.py`, not checked as a whole |
| `javascript`, `typescript`, `rxjs` | Node.js 24 | `lab.py` |
| `golang` | Go 1.27 | `lab.py` |
| `rust` | `rustup`, Rust 1.100, edition 2024 | `lab.py` |
| `csharp`, `system-design` | .NET 11 SDK | ready projects: `dotnet test` in the material's `code/` folder |
| `cloud` | .NET 11 SDK; Azure CLI and Azurite for some examples | by hand, following the text |
| `react`, `angular` | Node.js 24 and a Vite or Angular CLI project | by hand, following the text |
| `wpf` | Windows and the .NET 10 SDK | by hand, following the text |
| `winforms` | Windows and the .NET 10 SDK | by hand, following the text |
| `docker` | Docker | the commands from the text |
| `kubernetes` | Docker, `kubectl`, `kind`, `helm` | the commands and manifests from the text |
| `linux` | Linux: WSL, a virtual machine or a container | the commands from the text |
| `cicd` | a GitHub repository; `act` and `actionlint` for local checks | the workflows from the text |

## Quick start

Run the commands from the repository root.

```bash
python labs/lab.py up postgresql              # start the server and install the Python clients
python labs/lab.py run postgresql 05 basics   # run the examples of module 05
python labs/lab.py shell postgresql           # interactive psql on the same database
python labs/lab.py down                       # stop everything and delete the data
```

For a track without a server, `up` only installs packages into `labs/.venv`:

```bash
python labs/lab.py up cryptography
python labs/lab.py run cryptography 03 advanced
```

## Commands

| Command | What it does |
|---|---|
| `up <track> [material]` | starts the right stand and installs packages |
| `export [track] [material]` | creates files in `labs/work/` |
| `run <track> <material> [doc]` | exports and runs; doc: `overview`, `basics` (default), `advanced`, `expert`, `exercises` |
| `shell <track>` | a `psql`, `clickhouse-client` or `sqlcmd` console |
| `check <track> [material]` | runs every file and reports unexpected errors |
| `down` | removes the lab containers together with their data |

A material is given by a part of its folder name: `05`, `indexes`, `outbox`.

## Opening the queries and running them one by one

1. `python labs/lab.py export postgresql 05`
2. Open a file from `labs/work/postgresql/05-indexes/`.

- **SQL.** A file starts with a block that creates an empty database `lab`. Run the whole file with `run`, or run parts of it in a VS Code extension for PostgreSQL, ClickHouse or SQL Server. Lines with `\` (`\c`, `\gexec`, `\d`) are understood only by `psql`.
- **Python.** In VS Code run the `# %%` cells with Shift+Enter. Run the `setup` cell first.
- **JavaScript, TypeScript, Go, Rust.** Every block is a separate file `NN.js`, `NN.go` and so on.

How to connect to the stands:

| Server | Connection |
|---|---|
| PostgreSQL | `localhost:5432` (or the port from `labs/.env`), user `postgres`, password `learn`, database `lab` |
| ClickHouse | `localhost:8123` (HTTP) or `9000`, user `default` without a password |
| OpenSearch | `http://localhost:9200` without authentication; the security stand: `https`, `admin` / `Violet-Kettle-7q!Zx9` |
| SQL Server | `localhost,1433`, `sa` / `Learn_Passw0rd!`, trust the certificate |
| RabbitMQ | `amqp://guest:guest@localhost:5672`, web UI `http://localhost:15672` |
| Kafka | `localhost:9092` |

The `docker exec …` commands in the text expect a container with another name: replace it with `learn-postgres`, `learn-ch`, `learn-kafka`, `learn-rabbit` or `learn-mssql`.

These passwords are fit only for a disposable local stand: the ports are open on `127.0.0.1` only.

## What has been checked

Every file was run on 8 December 2026. "Without errors" means the file ran, and any error in it is intended.

| Track | Result |
|---|---|
| `postgresql` (97), `clickhouse` (76 and module 13), `mssql` (85) | every file; PostgreSQL replication needs a second server |
| `opensearch` | modules and stands pass; `hybrid-search` needs `sentence-transformers` and was not checked |
| `algorithms` (80), `computer-architecture` (50), `operating-systems` (55), `cryptography` (65), `software-design` (65, Python), `rxjs` (204) | every file without errors |
| `csharp`, `system-design` | `dotnet test` passed in all 39 `code/` projects |
| `python` | 146 of 165 files; the rest mostly show errors on purpose |
| `javascript`, `typescript`, `golang` | 488 of 579, 521 of 651, 190 of 262; the rest are intended errors and fragments, not reviewed one by one |
| `rust` | only module 01 was checked |
| `rabbitmq` | 34 of 48 files |
| `kafka` | **only about a quarter** (at least 14 of 55): most examples rely on helper functions that the text does not show |
| `claude` | without `ANTHROPIC_API_KEY`, mostly the examples with the `FakeAPI` stub work |
| `llm` | not checked |

## Errors that are intended

Many examples show what the server or the language **rejects**: a constraint violation, a denied access, a type error. Such an error in the output is part of the lesson; usually there is an `ERROR` comment next to it. The reviewed SQL errors are listed in `labs/expected/`, and `check` reports only new ones.

What one command cannot run:

- scenarios with two sessions (`-- A` and `-- B`) are commented out in the file: open two terminals with `shell`;
- PostgreSQL replication (module 11) needs a second server;
- fragments that are not a complete program in the text.

> ⚠️ Every file starts from a clean state. The setup for PostgreSQL, SQL Server, OpenSearch and Elasticsearch deletes databases, roles or indexes, so it first checks that it is connected to the lab stand and stops on any other server. Do not remove this check. ClickHouse files recreate only the database `lab`; before a file of module 13 the tables `ch_customers` and `ch_city_totals` in PostgreSQL, the `ch_*` topics in Kafka and the `lab` bucket in the storage are cleared as well, all inside the lab containers.
