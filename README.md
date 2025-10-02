# Insurance Platform (.NET 8)

Plataforma de seguros baseada em microsservi�os com dois servi�os principais:
- PropostaService: ciclo de vida de propostas (criar, listar, aprovar, etc.).
- ContratacaoService: contrata propostas aprovadas pelo PropostaService.

Tecnologias
- .NET 8, Minimal APIs, MediatR (CQRS), FluentValidation
- EF Core + PostgreSQL
- RabbitMQ (event-driven)
- Serilog + Seq
- OpenAPI via Swashbuckle + Scalar UI
- Keycloak (OIDC)

Arquitetura
- Clean Architecture + Hexagonal (Ports & Adapters) por servi�o.
- Integra��o ass�ncrona: PropostaService publica eventos; ContratacaoService consome e persiste �propostas contrat�veis�.

Estado atual (importante)
- Autentica��o:
  - PropostaService: JWT Bearer habilitado (Keycloak) e exigido nos endpoints (`RequireAuthorization()`).
  - ContratacaoService: Endpoints usam `RequireAuthorization()` mas a API n�o registra/usa `AddAuthentication`/`UseAuthentication`/`UseAuthorization` no pipeline, logo a autentica��o N�O � efetivamente aplicada.
- Documenta��o (Swagger/Scalar): habilitadas apenas em ambientes Development/Staging. No `docker-compose` atual, `ASPNETCORE_ENVIRONMENT=Production`, ent�o UIs de Swagger/Scalar N�O ficam dispon�veis nos containers por padr�o.
- Migrations: n�o s�o aplicadas automaticamente. H� helpers de banco para Development (logam migrations e chamam `EnsureCreated` se n�o conectar), mas o c�digo N�O chama `Database.Migrate()`. Em Produ��o (docker), esses helpers n�o rodam.

Como executar (Docker)
1) Pr�?requisitos
- Docker Desktop e .NET 8 SDK
- Criar um arquivo `.env` na raiz do reposit�rio (veja `.docs/ENVIRONMENT-CONFIG.md`)

2) Subir tudo
- `docker-compose up --build`

3) Endere�os
- PropostaService: http://localhost:${PROPOSTA_SERVICE_PORT}
- ContratacaoService: http://localhost:${CONTRATACAO_SERVICE_PORT}
- PostgreSQL: localhost:${POSTGRES_EXTERNAL_PORT}
- RabbitMQ Mgmt: http://localhost:${RABBITMQ_MANAGEMENT_PORT}
- Seq: http://localhost:8089
- Keycloak: http://localhost:8085

Documenta��o de API
- Veja `.docs/API-DOCUMENTATION.md`.
- Observa��o: UIs de Swagger/Scalar ficam acess�veis apenas em Development. Em Produ��o (compose padr�o), n�o s�o expostas.

Migra��es de banco
- Veja `.docs/DATABASE-MIGRATIONS.md` para op��es (executar `dotnet ef`, habilitar `Migrate()` no startup, etc.).

Solu��o de problemas
- 401 no PropostaService: garanta tokens do realm �insurance� e confira `KEYCLOAK_AUTHORITY`.
- Auth �n�o aplicada� no ContratacaoService: o pipeline de auth n�o est� habilitado.
- Esquema ausente no banco: aplique migrations manualmente ou ajuste o startup para usar `Database.Migrate()`.
- Swagger/Scalar n�o aparecem no Docker: alterar `ASPNETCORE_ENVIRONMENT` para `Development` (apenas para uso local) se desejar expor a UI dentro dos containers.
