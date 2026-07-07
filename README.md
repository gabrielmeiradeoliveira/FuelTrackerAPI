# FuelTrackerAPI

## Rodar com Docker

Suba PostgreSQL e API:

```bash
docker compose up --build
```

A API fica disponivel em:

```text
http://localhost:5137
```

As migrations do DbUp rodam automaticamente na inicializacao da API.

## Rodar testes com Docker

```bash
docker compose --profile tests run --rm tests
```

## Rodar somente o PostgreSQL

```bash
docker compose up postgres
```

Connection string local equivalente:

```text
Host=localhost;Port=5432;Database=fuel_tracker;Username=fueltracker;Password=fueltracker_password
```

## Limpar banco Docker

```bash
docker compose down -v
```
