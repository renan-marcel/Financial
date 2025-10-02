# Docker Networking

Rede
- Nome: `insurance-network` (bridge)
- Descoberta de serviços por hostname dentro da rede:
  - `postgres` (5432)
  - `rabbitmq` (5672 / mgmt 15672)
  - `keycloak` (8080 interno)
  - `propostaservice` (8080 interno)
  - `contratacaoservice` (8080 interno)
  - `seq` (80 interno)

Mapeamentos de porta (host ? container)
- PropostaService: `${PROPOSTA_SERVICE_PORT}` ? 8080
- ContratacaoService: `${CONTRATACAO_SERVICE_PORT}` ? 8080
- PostgreSQL: `${POSTGRES_EXTERNAL_PORT}` ? 5432
- RabbitMQ: `${RABBITMQ_EXTERNAL_PORT}` ? 5672, `${RABBITMQ_MANAGEMENT_PORT}` ? 15672
- Keycloak: 8085 ? 8080
- Seq: 8089 ? 80

URLs internas (entre containers)
- DB: `Host=postgres;Port=5432`
- RabbitMQ: `Host=rabbitmq;Port=5672;VHost=/`
- Keycloak: `http://keycloak:8080/realms/insurance`

URLs externas (navegador)
- PropostaService: `http://localhost:${PROPOSTA_SERVICE_PORT}`
- ContratacaoService: `http://localhost:${CONTRATACAO_SERVICE_PORT}`
- Keycloak: `http://localhost:8085`
- RabbitMQ Mgmt: `http://localhost:${RABBITMQ_MANAGEMENT_PORT}`
- Seq: `http://localhost:8089`

Split-horizon para Keycloak
- Containers usam `http://keycloak:8080/realms/insurance`.
- Browser usa `http://localhost:8085/realms/insurance`.
- O código atual usa uma única variável `KEYCLOAK_AUTHORITY` para ambos os contextos.
