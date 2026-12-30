---
title: "Практикум: OpenTelemetry Collector"
lang: ru
track: observability
kind: module
doc: practice
slug: 11-collector
part: 3
tags: [opentelemetry, collector, pipelines, otlp]
versions: "Prometheus 3.17, Alertmanager 0.35, OpenTelemetry Python 1.46, Collector 0.167"
status: draft
updated: 2026-12-30
---

# Практикум: OpenTelemetry Collector

🌐 **Русский** · [English](practice.en.md)

Collector принимает трассы по OTLP, обрабатывает и печатает их в свой лог. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Нужны: Docker, Python 3.13+. Порт 14318 должен быть свободен.

```bash
mkdir obs-practice && cd obs-practice   # папка для файлов практикума
python -m venv .venv                    # Windows: py -m venv .venv
source .venv/Scripts/activate           # Linux, WSL, macOS: source .venv/bin/activate
pip install -q "opentelemetry-sdk==1.46.*" "opentelemetry-exporter-otlp-proto-http==1.46.*"
export MSYS_NO_PATHCONV=1               # Git Bash на Windows: не переписывать пути внутри контейнеров
W=$(pwd -W 2>/dev/null || pwd)          # путь к папке в виде, понятном Docker
```

## Часть 1. Конфигурация и запуск

`collector.yaml`:

```bash
cat > collector.yaml <<'EOF'
receivers:
  otlp:
    protocols:
      http:
        endpoint: 0.0.0.0:4318

processors:
  memory_limiter:
    check_interval: 1s
    limit_mib: 200
  filter/health:
    error_mode: ignore
    traces:
      span:
        - attributes["url.path"] == "/health"
  attributes/secrets:
    actions:
      - key: user.email
        action: delete

exporters:
  debug:
    verbosity: detailed

service:
  pipelines:
    traces:
      receivers: [otlp]
      processors: [memory_limiter, filter/health, attributes/secrets]
      exporters: [debug]
EOF
```

```bash
docker run -d --name learn-otelcol -p 127.0.0.1:14318:4318 -v "$W/collector.yaml:/etc/otelcol-contrib/config.yaml:ro" otel/opentelemetry-collector-contrib:0.167.0 > /dev/null
sleep 3
docker logs learn-otelcol 2>&1 | grep -o "Everything is ready.*"
```

```text
Unable to find image 'otel/opentelemetry-collector-contrib:0.167.0' locally
0.167.0: Pulling from otel/opentelemetry-collector-contrib
Digest: sha256:f563e1c93442c64c14b6922c9ec92ef611b74af509987e17014e685d64f2b8d0
Status: Downloaded newer image for otel/opentelemetry-collector-contrib:0.167.0
Everything is ready. Begin running and processing data.	{"resource": {"service.instance.id": "e9b36f10-bfd9-48f5-bfb5-2eb9ba245403", "service.name": "otelcol-contrib", "service.version": "0.167.0"}}
```

## Часть 2. Отправка трасс

`send.py`:

```bash
cat > send.py <<'EOF'
from opentelemetry.exporter.otlp.proto.http.trace_exporter import OTLPSpanExporter
from opentelemetry.sdk.resources import Resource
from opentelemetry.sdk.trace import TracerProvider
from opentelemetry.sdk.trace.export import BatchSpanProcessor

provider = TracerProvider(resource=Resource.create({"service.name": "shop"}))
provider.add_span_processor(BatchSpanProcessor(OTLPSpanExporter("http://127.0.0.1:14318/v1/traces")))
tracer = provider.get_tracer("demo")

with tracer.start_as_current_span("GET /orders", attributes={"url.path": "/orders", "user.email": "ann@example.com"}):
    pass
with tracer.start_as_current_span("GET /health", attributes={"url.path": "/health"}):
    pass
provider.shutdown()                      # flushes the batch
print("sent 2 spans")
EOF
```

```bash
python send.py
sleep 3
docker logs learn-otelcol 2>&1 | grep -E "^ +(Name +:|-> )"
```

```text
sent 2 spans
     -> telemetry.sdk.language: Str(python)
     -> telemetry.sdk.name: Str(opentelemetry)
     -> telemetry.sdk.version: Str(1.46.2)
     -> service.instance.id: Str(e053a3e5-4266-4cd3-a192-fea7d66f6e95)
     -> service.name: Str(shop)
    Name           : GET /orders
     -> url.path: Str(/orders)
```

**Проверка:** В логе видны span после обработчиков из конфигурации.

## Убрать за собой

```bash
docker rm -f learn-otelcol
deactivate
cd .. && rm -r obs-practice
```

## Связанные материалы

- [OpenTelemetry Collector](overview.ru.md)
