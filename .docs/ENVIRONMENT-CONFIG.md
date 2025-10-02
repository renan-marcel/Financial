# Configuração de Ambiente (.env)

Crie um arquivo `.env` na raiz com as variáveis abaixo (ajuste conforme necessário).

Aplicação
- PROPOSTA_SERVICE_PORT=8081
- CONTRATACAO_SERVICE_PORT=8082

PostgreSQL
- POSTGRES_CONTAINER_NAME=postgres
- POSTGRES_USER=postgres
- POSTGRES_PASSWORD=postgres
- POSTGRES_EXTERNAL_PORT=5432
- POSTGRES_HOST=postgres
- POSTGRES_PORT=5432
- PROPOSTAS_DB_NAME=propostasdb
- CONTRATACOES_DB_NAME=contratacoesdb
- DB_CONNECTION_TIMEOUT=15

RabbitMQ
- RABBITMQ_CONTAINER_NAME=rabbitmq
- RABBITMQ_USER=guest
- RABBITMQ_PASSWORD=guest
- RABBITMQ_HOST=rabbitmq
- RABBITMQ_PORT=5672
- RABBITMQ_MANAGEMENT_PORT=15672
- RABBITMQ_VHOST=/
- RABBITMQ_EXCHANGE=propostas.exchange
- RABBITMQ_ROUTING_KEY=propostas.aprovada
- RABBITMQ_QUEUE_NAME=contratacao.propostas.aprovadas

Logging
- LOG_LEVEL=Information
- ASPNETCORE_LOG_LEVEL=Information

Keycloak
- KEYCLOAK_ADMIN=admin
- KEYCLOAK_ADMIN_PASSWORD=admin
- KEYCLOAK_CLIENT_ID_PROPOSTA=proposta-api
- KEYCLOAK_CLIENT_ID_CONTRATACAO=contratacao-api
- KEYCLOAK_AUTHORITY=http://localhost:8085/realms/insurance

Observações sobre KEYCLOAK_AUTHORITY
- Containers (APIs) devem usar: http://keycloak:8080/realms/insurance.
- Navegador/Swagger (externo) usa: http://localhost:8085/realms/insurance.
- O código usa uma única variável para ambos os cenários; ajuste se necessário.

Connection strings
- PropostaService: `ConnectionStrings__PropostasDb=Host=${POSTGRES_HOST};Port=${POSTGRES_PORT};Database=${PROPOSTAS_DB_NAME};Username=${POSTGRES_USER};Password=${POSTGRES_PASSWORD};Timeout=${DB_CONNECTION_TIMEOUT};`
- ContratacaoService: `ConnectionStrings__ContratacoesDb=Host=${POSTGRES_HOST};Port=${POSTGRES_PORT};Database=${CONTRATACOES_DB_NAME};Username=${POSTGRES_USER};Password=${POSTGRES_PASSWORD};Timeout=${DB_CONNECTION_TIMEOUT};`
- RabbitMQ: `ConnectionStrings__RabbitMQ=amqp://${RABBITMQ_USER}:${RABBITMQ_PASSWORD}@${RABBITMQ_HOST}:${RABBITMQ_PORT}${RABBITMQ_VHOST}`
