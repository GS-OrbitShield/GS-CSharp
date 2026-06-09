# Shield

Shield é uma PoC em .NET para monitoramento de risco orbital. O sistema sincroniza TLEs do CelesTrak, permite cadastrar alvos de analise, executa uma analise de proximidade contra grupos de satelites/detritos e persiste alertas com pontos de simulacao. Alertas tambem podem ser emitidos para webhooks cadastrados.

## Integrantes

| Nome | RM |
| --- | --- |
| Arthur Cotrick Pagani | RM554510 |
| Diogo Leles Franciulli | RM558487 |
| Felipe Sousa de Oliveira | RM559085 |
| Ryan Brito Pereira Ramos | RM554497 |
| Vitor Chaves | RM557067 |

## Arquitetura

```text
src/
  Shield.Domain/              Entidades, value objects, interfaces e contratos do dominio
  Shield.Application/         Casos de uso, regras de aplicacao e analise orbital
  Shield.Infrastructure/      SQLite, cliente CelesTrak e propagacao SGP4
  Shield.Api/                 Endpoints HTTP, contratos e validacoes
  Shield.Worker.Sync/         Worker de ingestao de TLEs
  Shield.Worker.Analysis/     Worker de analise de risco e disparo de webhooks
```

Fluxo principal:

```text
CelesTrak -> Worker Sync -> SQLite -> Worker Analysis -> Alerts/Simulations -> API/Webhooks
```

O diagrama detalhado esta em [docs/flow.md](docs/flow.md).

## Requisitos atendidos

### Modelagem de dominio e POO

O dominio possui entidades publicas para representar conceitos do desafio:

- `Tle`: objeto orbital sincronizado do CelesTrak.
- `AnalysisTarget`: alvo ficticio cadastrado para analise.
- `AnalysisAlert`: alerta gerado a partir de uma aproximacao.
- `AnalysisAlertSimulationPoint`: historico da simulacao do alerta.
- `WebhookSubscription`: endpoint externo para receber notificacoes.

Tambem ha uso de encapsulamento por camadas: a API nao acessa SQLite diretamente, e os workers orquestram casos de uso e repositorios.

### Abstracao, interfaces e injecao de dependencia

O projeto usa interfaces para desacoplar dominio/aplicacao de infraestrutura:

- `ITleRepository`
- `IGroupSyncRepository`
- `IAnalysisTargetRepository`
- `IAnalysisAlertRepository`
- `IAnalysisAlertSimulationRepository`
- `IWebhookRepository`
- `ICelesTrakClient`
- `IOrbitPropagationService`

As implementacoes concretas sao registradas por DI nos arquivos `Program.cs` da API e dos workers.

### Logica de fluxo, metodos e datas

O worker de sync executa em intervalo configuravel e atualiza TLEs. O worker de analise executa em ciclos, propaga orbitas em uma janela de tempo, calcula aproximacoes, classifica severidade e persiste alertas. O projeto usa `DateTime` em UTC para epoch dos alvos, horarios de aproximacao, sincronizacao e criacao de registros.

### Tratamento de excecoes

- A API valida entradas e retorna `ProblemDetails` com HTTP 400.
- O worker de analise captura falhas gerais e registra erro sem encerrar o processo.
- O envio de webhook captura falhas por endpoint e continua a analise.
- O sync trata grupos sem atualizacao do CelesTrak sem considerar isso falha geral.

### Structs

O projeto usa `readonly record struct GeoPoint` para representar um ponto geografico imutavel da simulacao, com latitude, longitude e altitude. Esse tipo funciona como value object simples para dados calculados.

## Banco de dados

O banco usado e SQLite, criado automaticamente em:

```text
data/shield.db
```

Tabelas principais:

- `tles`
- `group_syncs`
- `analysis_targets`
- `analysis_alerts`
- `analysis_alert_simulation_points`
- `webhooks`

## Como rodar

Restaurar/buildar:

```bash
dotnet build Shield.slnx
```

Rodar a API:

```bash
dotnet run --project src/Shield.Api/Shield.Api.csproj
```

URL local:

```text
http://127.0.0.1:5017
```

Rodar o worker de ingestao:

```bash
dotnet run --project src/Shield.Worker.Sync/Shield.Worker.Sync.csproj
```

Rodar o worker de analise:

```bash
dotnet run --project src/Shield.Worker.Analysis/Shield.Worker.Analysis.csproj
```

## Exemplos de API

Cadastrar target:

```bash
curl -X POST http://127.0.0.1:5017/targets \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Demo Target",
    "epochUtc": "2026-06-05T00:00:00Z",
    "inclinationDeg": 74.0413,
    "eccentricity": 0.0023077,
    "meanMotionRevPerDay": 14.77324234,
    "raanDeg": 357.7339,
    "argumentOfPerigeeDeg": 71.7404,
    "meanAnomalyDeg": 288.6255
  }'
```

Listar targets:

```bash
curl http://127.0.0.1:5017/targets
```

Listar alertas:

```bash
curl http://127.0.0.1:5017/alerts
```

Consultar simulacao de um alerta:

```bash
curl http://127.0.0.1:5017/alerts/{alertId}/simulation
```

Cadastrar webhook:

```bash
curl -X POST http://127.0.0.1:5017/webhooks \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Local Webhook",
    "url": "http://127.0.0.1:5999/alerts"
  }'
```

## Configuracoes

Worker de sync:

- Intervalo: `TleSync:Interval`
- Grupos: `TleSync:Groups`

Worker de analise:

- Grupos candidatos: `RiskAnalysis:CandidateGroups`
- Janela: `RiskAnalysis:Window`
- Passo de simulacao: `RiskAnalysis:Step`
- Intervalo: `RiskAnalysis:Interval`
- Severidades: `CriticalDistanceKm`, `HighDistanceKm`, `MediumDistanceKm`, `LowDistanceKm`

