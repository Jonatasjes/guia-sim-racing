# Guia Sim Racing

API em .NET 10 seguindo a arquitetura do pagoufacil-admin-api (Api, Application, Domain, Infrastructure, Communication e Exceptions).

## Rodando localmente

1. Suba um PostgreSQL e ajuste `ConnectionStrings:PG_CONN` em `src/Backend/GuiaSimRacing.Api/appsettings.Development.json`.
2. Configure os [segredos](#segredos), uma vez por computador. Sem o `Jwt:SigningKey`, a API não sobe.
3. `dotnet run --project src/Backend/GuiaSimRacing.Api` — as migrations (FluentMigrator) rodam na inicialização e o Swagger abre na raiz.

## Segredos

Ficam fora do projeto e do Git, num arquivo por projeto. São configurados uma vez por computador e lidos sozinhos em desenvolvimento.

| Segredo | Onde | Para que serve |
| --- | --- | --- |
| `Jwt:SigningKey` | API | Assina o login do admin. Sem ele, a API não sobe; se trocar, é preciso entrar de novo |
| `Collection:ApiKey` | API e worker, com o mesmo valor | Libera a coleta de preços. Sem ela, só a coleta fica sem acesso |
| `MercadoLivre:ClientId` e `MercadoLivre:ClientSecret` | Worker | Acesso à API do Mercado Livre (veja [Coleta automática de preços](#coleta-automática-de-preços)) |

### Gerar

Num computador novo, ou se perder os valores, não precisa recuperar os antigos: é só gerar outros. No PowerShell, em `src/Backend`:

```powershell
$jwt = "$([guid]::NewGuid().ToString('N'))$([guid]::NewGuid().ToString('N'))"
dotnet user-secrets set "Jwt:SigningKey" $jwt --project GuiaSimRacing.Api

$chave = "$([guid]::NewGuid().ToString('N'))$([guid]::NewGuid().ToString('N'))"
dotnet user-secrets set "Collection:ApiKey" $chave --project GuiaSimRacing.Api
dotnet user-secrets set "Collection:ApiKey" $chave --project GuiaSimRacing.Worker
```

Depois, reinicie a API e o worker.

### Conferir ou editar

Os comandos abaixo mostram os valores na tela:

```powershell
dotnet user-secrets list --project GuiaSimRacing.Api
dotnet user-secrets list --project GuiaSimRacing.Worker
```

No Visual Studio, botão direito no projeto > **Gerenciar Segredos do Usuário** abre o arquivo. No Windows, eles ficam em:

- API: `%APPDATA%\Microsoft\UserSecrets\guia-sim-racing-api\secrets.json`
- Worker: `%APPDATA%\Microsoft\UserSecrets\guia-sim-racing-worker\secrets.json`

### Produção

Use variáveis de ambiente, com valores diferentes dos locais: `Jwt__SigningKey` na API e `Collection__ApiKey` na API e no worker.

Se o PostgreSQL de produção tiver o JIT ligado (padrão no Linux), acrescente `Options=-c jit=off` à connection string. As consultas de produtos juntam muitas tabelas, e o JIT leva mais tempo para compilar do que para buscar: num teste, a lista de setups caiu de 1 s para 0,04 s.

## Autenticação

O admin entra com e-mail e senha em `POST /api/v1/auth/login` e recebe um JWT de 8 horas.

Todo endpoint nasce fechado e exige o token do admin. As exceções são marcadas uma a uma nos controllers:

| Quem | Como se identifica | O que acessa |
| --- | --- | --- |
| Visitante do site (`[AllowAnonymous]`) | Não se identifica | `home`, `products`, `products/filter`, `products/{id}`, `products/slug/{slug}`, `products/{id}/comparisons`, `products/{id}/prices`, `products/{id}/prices/history`, `comparisons`, `comparisons/slug/{slug}`, `setups`, `setups/slug/{slug}` e `reviews` |
| Coleta de preços | Header `X-Api-Key` | Listar anúncios, lançar preço e registrar erro da coleta |
| Admin | `Authorization: Bearer <token>` | Tudo |

Nos endpoints do site, quem não tem login não recebe produtos desativados, anúncios inativos, preços suspeitos, erros da coleta, nem comparações e setups em rascunho ou pendentes. Com o token do admin, os mesmos endpoints devolvem tudo, menos `home` e `reviews`, que são sempre iguais aos do visitante.

### Criar o usuário

Não há cadastro pela API. Depois que as migrations rodarem, insira direto no banco, com uma senha temporária aleatória:

```sql
CREATE EXTENSION IF NOT EXISTS pgcrypto;

INSERT INTO "Users" ("Id", "Email", "PasswordHash")
VALUES (gen_random_uuid(), 'seu@email.com', crypt('senha-temporaria', gen_salt('bf', 12)));
```

O primeiro login só permite trocar a senha. Não guarde esse `INSERT` no repositório.

### Esqueci a senha

```sql
UPDATE "Users"
SET "PasswordHash" = crypt('outra-senha-temporaria', gen_salt('bf', 12)),
    "MustChangePassword" = true,
    "FailedLoginAttempts" = 0,
    "LockedUntil" = NULL
WHERE lower("Email") = lower('seu@email.com');
```

## Links do site (slug)

O slug é o nome que aparece no endereço da página, no lugar do id. Exemplo: "Volante Logitech G923 TRUEFORCE para Xbox e PC" vira `volante-logitech-g923-trueforce-para-xbox-e-pc`. Ficam só letras minúsculas sem acento, números e hífens (`Domain/Links/Slug.cs`).

| | Produto | Comparação |
| --- | --- | --- |
| De onde vem | Do nome, quando a importação cria o produto | Do título, ou do que for digitado no admin |
| Se já existir um igual | Acrescenta o SKU no fim e, se ainda repetir, um número | A API recusa e pede outro |
| Se o nome ou o título mudar | Continua o mesmo | Continua o mesmo, a não ser que seja trocado no admin |
| Como buscar | `GET /api/v1/products/slug/{slug}` | `GET /api/v1/comparisons/slug/{slug}` |

O slug do produto não muda sozinho para não quebrar links já divulgados nem o que o Google já conhece. Ele não faz parte da planilha. Se o produto for excluído e importado de novo, o slug é criado outra vez, a partir do nome daquele momento.

### Trocar o slug de um produto

Não há tela para isso; é direto no banco. Use só letras minúsculas sem acento, números e hífens. O banco recusa um slug repetido, mas não confere o formato.

```sql
UPDATE "Products" SET "Slug" = 'base-moza-r5' WHERE "Sku" = 'SKU-DO-PRODUTO';
```

O endereço antigo deixa de funcionar na hora, sem redirecionar. Prefira trocar antes de o site ir ao ar.

Para revisar todos:

```sql
SELECT "Sku", "Name", "Slug" FROM "Products" ORDER BY "Name";
```

## Setups prontos

Um setup é um conjunto de produtos escolhido no admin (`/api/v1/setups`, tabelas `Setups` e `SetupProducts`).

- **Total:** não fica no banco. É a soma do melhor preço à vista de cada produto, sem frete. Se um produto está sem preço atual, o total vem `null`, para não parecer mais barato do que é.
- **Opcionais (`options`):** outra opção para uma peça ou algo para depois, com uma observação. Não entram no total e, se forem desativados, só somem do setup.
- **Pendente (`isPending`):** se um produto (que não seja opcional) é excluído ou desativado, o setup sai do site até ser salvo de novo.
- **Avisos (`issues`), só para o admin:** falta base, volante ou pedais; produto sem preço; peça sem compatibilidade cadastrada com a base; peça obrigatória fora do setup; plataforma não confirmada. Não bloqueiam a publicação. As regras estão em `UseCases/Setups/SetupChecker.cs`.

## Coleta automática de preços

O projeto `GuiaSimRacing.Worker` lê o preço dos anúncios cadastrados e grava pelos mesmos endpoints do admin. Por enquanto só coleta do Mercado Livre; nas outras lojas o preço continua sendo lançado à mão.

1. Crie um aplicativo no [portal de developers do Mercado Livre](https://developers.mercadolivre.com.br/pt_br/crie-uma-aplicacao-no-mercado-livre) com o fluxo Client Credentials e permissão de leitura.
2. Guarde as credenciais fora do repositório, na pasta `src/Backend/GuiaSimRacing.Worker`:

   ```bash
   dotnet user-secrets set "MercadoLivre:ClientId" "<client id>"
   dotnet user-secrets set "MercadoLivre:ClientSecret" "<client secret>"
   ```

3. Gere a `Collection:ApiKey`, a mesma na API e no worker (seção [Segredos](#segredos)).
4. Na pasta do worker:

| Comando | O que faz |
| --- | --- |
| `dotnet run -- check "<link>"` | Mostra o que seria coletado de um link, sem gravar nada |
| `dotnet run -- once` | Coleta todos os anúncios uma vez e termina (a API precisa estar rodando) |
| `dotnet run` | Fica rodando e coleta cada anúncio de 12 em 12 horas (`Collection:IntervalHours`) |

O anúncio precisa ser cadastrado com o link de catálogo (`/p/MLB...`): a API do Mercado Livre não mostra o preço de anúncio avulso. O link de afiliado é gerado à mão no portal de afiliados e vai em campo próprio; a coleta não mexe nele.

## Testes

```bash
dotnet test GuiaSimRacing.slnx --settings tests/coverlet.runsettings
```
