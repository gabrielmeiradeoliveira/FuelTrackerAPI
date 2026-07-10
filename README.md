# FuelTrackerAPI

## Rodar com Docker

Suba PostgreSQL e API:

```bash
docker compose up --build
```

A API fica disponivel apenas no host local em:

```text
http://127.0.0.1:5137
```

O PostgreSQL tambem fica acessivel apenas no host em `127.0.0.1:5432` para desenvolvimento local.

As migrations do DbUp rodam automaticamente na inicializacao da API.

## Producao

No servidor, crie `FuelTrackerAPI/appsettings.Production.json` a partir de `appsettings.Production.example.json` e preencha a connection string, `Jwt:Key` e `Encryption:Key` com valores reais. Esse arquivo e ignorado pelo Git e deve ter permissoes restritas.

Publique HTTPS por um proxy reverso e encaminhe-o para `127.0.0.1:5137`.

## Rodar testes com Docker

```bash
docker compose --profile tests run --rm tests
```

## Limpar banco Docker

```bash
docker compose down -v
```
