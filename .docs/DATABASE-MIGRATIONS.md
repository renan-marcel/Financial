# Database Migrations

Estado atual
- Existem helpers de migrations em ambas as APIs.
- Em Development: `ConfigureDevelopmentDatabase<TDbContext>()` executa lógica de conexão/seed e chama `ApplyMigrations<TDbContext>()`.
- `ApplyMigrations<TDbContext>()` garante criação do banco com `EnsureCreated()` se não conectar e registra migrations aplicadas, porém NÃO chama `Database.Migrate()`.
- Em Produção (docker-compose), `ASPNETCORE_ENVIRONMENT=Production` ? helpers de Development não rodam.

Como obter o schema

Opção A: Aplicar EF Core migrations manualmente (recomendado)
1) Crie/atualize migrations em cada projeto de Infraestrutura:
   - PropostaService:
     - `dotnet ef migrations add Initial --project src/PropostaService/PropostaService.Infrastructure --startup-project src/PropostaService/PropostaService.Api`
     - `dotnet ef database update --project src/PropostaService/PropostaService.Infrastructure --startup-project src/PropostaService/PropostaService.Api`
   - ContratacaoService:
     - `dotnet ef migrations add Initial --project src/ContratacaoService/ContratacaoService.Infrastructure --startup-project src/ContratacaoService/ContratacaoService.Api`
     - `dotnet ef database update --project src/ContratacaoService/ContratacaoService.Infrastructure --startup-project src/ContratacaoService/ContratacaoService.Api`

2) Aponte para o PostgreSQL do Docker:
   - `Host=localhost;Port=${POSTGRES_EXTERNAL_PORT};Database=...;Username=${POSTGRES_USER};Password=${POSTGRES_PASSWORD}`
   - Garanta que o `docker-compose` esteja com o PostgreSQL saudável antes de atualizar.

Opção B: Habilitar migrações automáticas no startup
- Atualize `ApplyMigrations<TDbContext>()` para chamar `context.Database.Migrate()` e execute também em Produção.
- Cuidado: só faça se aceitar aplicar migrations automaticamente no boot.

Opção C: Executar migrations dentro dos containers
- Use `docker exec` para rodar `dotnet-ef` dentro dos containers (a imagem precisa ter o CLI/ef-tools).

Problemas comuns
- Pending migrations não aplicadas: chame `Migrate()` ou rode `database update` manualmente.
- Não conecta no DB: verifique `POSTGRES_HOST=postgres`, rede `insurance-network` e aguarde healthcheck OK.
- Nomes de DB divergentes: confira `PROPOSTAS_DB_NAME` e `CONTRATACOES_DB_NAME` no `.env`.
