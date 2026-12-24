# Guia Sim Racing

API em .NET 10 seguindo a arquitetura do pagoufacil-admin-api (Api, Application, Domain, Infrastructure, Communication e Exceptions).

## Rodando localmente

1. Suba um PostgreSQL e ajuste `ConnectionStrings:PG_CONN` em `src/Backend/GuiaSimRacing.Api/appsettings.Development.json`.
2. `dotnet run --project src/Backend/GuiaSimRacing.Api` — as migrations (FluentMigrator) rodam na inicialização e o Swagger abre na raiz.

## Coleta automática de preços

O projeto `GuiaSimRacing.Worker` lê o preço dos anúncios cadastrados e grava pelos mesmos endpoints do admin. Por enquanto só coleta do Mercado Livre; nas outras lojas o preço continua sendo lançado à mão.

1. Crie um aplicativo no [portal de developers do Mercado Livre](https://developers.mercadolivre.com.br/pt_br/crie-uma-aplicacao-no-mercado-livre) com o fluxo Client Credentials e permissão de leitura.
2. Guarde as credenciais fora do repositório, na pasta `src/Backend/GuiaSimRacing.Worker`:

   ```bash
   dotnet user-secrets set "MercadoLivre:ClientId" "<client id>"
   dotnet user-secrets set "MercadoLivre:ClientSecret" "<client secret>"
   ```

3. Na mesma pasta:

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
