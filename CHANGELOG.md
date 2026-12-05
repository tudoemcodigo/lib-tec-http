# CHANGELOG.md

Sequência de versões do componente.

## [1.0.0] - 2026-12-05

- **Versão**: primeira versão estável (1.0.0). Sem mudança de código nesta versão.

## [0.1.0] - 2026-11-24

- SDK exato no global.json, sem referências externas nas convenções e Dependabot com cooldown de 14 dias.

## [Não lançado]

- **Alterado (BREAKING, 0.1.0)**: o 429 do limite de requisições sai por padrão como `application/problem+json` (RFC 9457) com `type = urn:tec:problema:limite-de-requisicoes`, `title = "Muitas requisições"`, `status`, `detail`, `instance` (caminho sem query), `codigo = LIMITE_DE_REQUISICOES`, `erros` e `traceId`, o mesmo formato dos demais componentes TEC. `Retry-After` e `Cache-Control: no-store` permanecem. O corpo nunca inclui IP, identidade nem chave de partição. **Migração**: clientes que liam `success`/`statusCode`/`errors[0].code = "http.rate_limit_exceeded"` devem ler `status`/`codigo`; para manter o envelope antigo sem mudar clientes, defina `Http:RateLimiting:ErrorFormat = "ApiResponse"` (ou `TecRateLimitingOptions.ErrorFormat = TecErrorFormat.ApiResponse`).
- **Adicionado**: `Http:RateLimiting:ErrorFormat` (`ProblemDetails`, padrão, ou `ApiResponse`); valor desconhecido derruba a subida. Enum público `TecErrorFormat`.

- **Adicionado**: `Http:Hsts:IncludeSubDomains` e `Http:Hsts:Preload` (padrão `false`, comportamento atual preservado). `Preload = true` exige `IncludeSubDomains = true` e `MaxAgeDays >= 365`, senão a subida falha. Valor ilegível derruba a subida.
- **Alterado**: EventIds do log passam de 4001/4002 para 6001/6002, a faixa 6000-6999 do TEC.Http (faixa de EventId por componente TEC); os antigos colidiam com o Outbox do TEC.Messaging. Quem filtra alertas por EventId deve atualizar o filtro.

## [0.0.1] - 2026-10-30

- **Adicionado**: Alvo único `net10.0`.
- **Adicionado**: `AddTecHttp()` e `UseTecHttp()`: proxy reverso confiável explícito (`Http:Forwarding`), HSTS fora de Development e headers de segurança.
- **Adicionado**: Limite de requisições em memória por IP (IPv6 agrupado em /64) e por identidade, com 429 no `ApiResponse` do TEC.Core, `Retry-After` e `traceId` (`UseTecRateLimitingPerIdentity()`).
- **Adicionado**: Sem IP remoto (ex.: Unix domain socket), o limite por IP vale por conexão, em vez de juntar todos esses clientes num balde só. Sem id de conexão, fica o balde compartilhado. Um aviso (EventId 6002) é registrado uma vez.
- **Adicionado**: CORS por allowlist, fechado por padrão; `*` só em Development e sem credenciais. `UseTecHttp()` aplica o CORS antes do limite por IP: o 429 de uma origem liberada sai com os headers CORS (o navegador consegue lê-lo) e o preflight `OPTIONS` é respondido pelo CORS sem consumir o limite. Para o navegador ler o `Retry-After`, inclua-o em `Cors:ExposedHeaders`.
- **Adicionado**: Validação na subida de `AllowedHosts`, proxy, CORS e limites; configuração insegura derruba a aplicação. A validação de CORS confere `Methods`, `Headers` e `ExposedHeaders`: cada item precisa ser token HTTP; `*` só como item único e nunca com `AllowCredentials`.
- **Adicionado**: Lista configurada com valor único (ex.: `Http__Cors__Origins=https://a,https://b`) derruba a subida com a chave esperada na mensagem, em vez de ficar vazia sem aviso.
- **Adicionado**: Métricas `tec.http.ratelimit.rejected` e `tec.http.forwarded_headers.ignored`.

Veja o histórico de versões nas tags do repositório.
