# Diagrama de fluxo

```mermaid
flowchart TD
    A[CelesTrak] --> B[Shield.Worker.Sync]
    B --> C[(SQLite data/shield.db)]
    C --> D[Shield.Api]
    D --> E[Targets cadastrados]
    E --> C
    C --> F[Shield.Worker.Analysis]
    F --> G[Analise SGP4 e proximidade]
    G --> H[Alertas]
    G --> I[Pontos de simulacao]
    H --> C
    I --> C
    H --> J[Webhooks cadastrados]
    C --> D
    D --> K[Consulta de targets, alertas, simulacoes e webhooks]
```

## Descricao

1. O worker de sync busca TLEs no CelesTrak e salva os dados no SQLite.
2. A API permite cadastrar alvos ficticios e webhooks.
3. O worker de analise le os alvos e os TLEs, propaga orbitas e calcula aproximacoes.
4. Alertas e pontos de simulacao sao persistidos.
5. A API expoe os resultados para consulta.
6. Webhooks cadastrados recebem notificacoes quando alertas sao gerados.

