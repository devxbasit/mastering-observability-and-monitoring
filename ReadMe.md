# Mastering observability and monitoring

# Commands
- `docker compose -f docker-compose.infra.yaml up`
- `docker compose -f docker-compose.infra.yaml down`

# prerequisites

- Sql Server
- Jaeger

# SQL Server

- Run Sql Server docker container

`docker run -e "ACCEPT_EULA=1" -e "MSSQL_SA_PASSWORD=PASSWORD_HERE" \
-p 1433:1433 --name sql-edge --hostname sql-edge \
-d mcr.microsoft.com/azure-sql-edge
`

# Jaeger

- Run Jaeger docker container

`docker run -d --name jaeger \
  -p 16686:16686 \
  -p 4317:4317 \
  -p 4318:4318 \
  -p 5778:5778 \
  jaegertracing/jaeger:latest
`

# Prometheus

prometheus config file location `/opt/homebrew/etc/prometheus.yml`
