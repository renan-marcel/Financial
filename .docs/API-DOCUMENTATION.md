# API Documentation (Estado Atual)

Autenticação
- PropostaService: JWT Bearer (Keycloak) configurado e exigido nos endpoints (`RequireAuthorization()`).
- ContratacaoService: Endpoints com `RequireAuthorization()`, mas sem `AddAuthentication`/`UseAuthentication`/`UseAuthorization` — autenticação não é aplicada.

Como obter tokens no Swagger
- Via botão “Authorize” (quando UI está habilitada em Development) usando o fluxo Authorization Code do Keycloak.
- Clientes do realm: `proposta-api` e `contratacao-api`.
- Escopos: `openid`, `profile`.

Bases de URL
- PropostaService: http://localhost:${PROPOSTA_SERVICE_PORT}
- ContratacaoService: http://localhost:${CONTRATACAO_SERVICE_PORT}

OpenAPI/Swagger/Scalar
- PropostaService: `/swagger`, `/scalar/v1`, `/api-docs/v1/swagger.json`
- ContratacaoService: `/swagger`, `/scalar/v1`, `/api-docs/v1/swagger.json`
- Observação: UIs só em Development/Staging. No compose padrão (Production), as UIs não são expostas.

PropostaService (/api/propostas)
- POST `/api/propostas`
  - Cria proposta.
  - Body: `CriarPropostaCommand`.
  - 201 com `{ id }`.
- GET `/api/propostas`
  - Lista propostas (pagina).
  - Query: `page`, `pageSize`, `dataInicial?`, `dataFinal?`.
  - 200 `{ total, items }`.
- GET `/api/propostas/{id}`
  - 200 proposta ou 404.
- PUT `/api/propostas/{id}/status`
  - Atualiza status.
  - Body: `AlterarStatusPropostaModel { novoStatus }`.
  - 204.

ContratacaoService (/api/contratacoes)
- POST `/api/contratacoes`
  - Contrata uma proposta aprovada.
  - Body: `ContratarPropostaCommand`.
  - 200 `{ id }`.
- GET `/api/contratacoes`
  - Lista contratos (pagina).
  - Query: `page`, `pageSize`, `dataInicial?`, `dataFinal?`.
  - 200.
- GET `/api/contratacoes/{id}`
  - 200 contrato ou 404.
- GET `/api/contratacoes/propostas-disponiveis`
  - Lista propostas contratáveis locais.
  - 200.

Health
- Ambos: GET `/healthz` ? 200 quando saudável.

Eventos
- PropostaService publica `PropostaAprovada` no RabbitMQ.
- ContratacaoService consome e persiste como “proposta contratável” para leitura local.
