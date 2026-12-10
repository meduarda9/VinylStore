# Vinyl Store — Loja de discos

**Integrante:** [coloque seu nome completo]  
**Domínio:** loja de discos de música.

## Sobre o projeto

A Vinyl Store é uma aplicação acadêmica desenvolvida em C# com ASP.NET Core MVC, API REST, Entity Framework Core e PostgreSQL. O projeto está dividido em quatro camadas: Domain, Application, Infrastructure e Web.

O domínio possui exatamente duas entidades principais, com relacionamento 1:N:

- **GeneroMusical**: um gênero pode estar associado a vários discos.
- **Disco**: cada disco pertence a um gênero musical.

A aplicação contém CRUD MVC para as duas entidades e endpoints REST para discos.

## Requisitos

O ambiente de desenvolvimento recomendado é o GitHub Codespaces, usando o Dev Container incluído neste repositório. O PostgreSQL é executado em um container separado.

## Como executar no GitHub Codespaces

1. Abra o repositório no GitHub.
2. Clique em **Code > Codespaces > Create codespace on main**.
3. Aguarde a criação do ambiente. O container de desenvolvimento usa .NET 8 SDK e o PostgreSQL é iniciado pelo Docker Compose.
4. No terminal do Codespaces, na raiz do repositório, execute:

```bash
dotnet tool install --global dotnet-ef --version 8.*
export PATH="$PATH:$HOME/.dotnet/tools"
dotnet restore VinylStore.sln
dotnet build VinylStore.sln
dotnet ef database update --project VinylStore.Infrastructure --startup-project VinylStore.Web
dotnet run --project VinylStore.Web --urls http://0.0.0.0:5000
```

5. Quando o Codespaces identificar a porta **5000**, abra a aba **Ports** e clique no endereço encaminhado para visualizar a aplicação.

O PostgreSQL está configurado no `docker-compose.yml` com banco `trabalho_dotnet`, usuário `postgres` e senha de desenvolvimento `postgres`. Essas credenciais são apenas para o ambiente acadêmico local/Codespaces; não reutilize essa senha em uma hospedagem pública.

## Comandos úteis

Criar uma nova migration depois de alterar o modelo:

```bash
dotnet ef migrations add NomeDaMigration --project VinylStore.Infrastructure --startup-project VinylStore.Web
```

Atualizar o banco:

```bash
dotnet ef database update --project VinylStore.Infrastructure --startup-project VinylStore.Web
```

## API REST

A documentação Swagger fica disponível em `/swagger` quando a aplicação está em execução.

### GET — listar discos

`GET /api/discos`

### GET — buscar um disco

`GET /api/discos/1`

### POST — cadastrar disco

`POST /api/discos`

```json
{
  "titulo": "Blurryface",
  "artista": "Twenty One Pilots",
  "preco": 129.90,
  "quantidadeEstoque": 8,
  "generoMusicalId": 1
}
```

### PUT — atualizar disco

`PUT /api/discos/1`

```json
{
  "titulo": "Blurryface (Edição especial)",
  "artista": "Twenty One Pilots",
  "preco": 139.90,
  "quantidadeEstoque": 5,
  "generoMusicalId": 1
}
```

### DELETE — remover disco

`DELETE /api/discos/1`

Para cadastrar um disco, primeiro cadastre um gênero musical pela interface web ou pela API `api/generosmusicais`.

## Regras de negócio

- O preço e a quantidade em estoque não podem ser negativos.
- Não é permitido excluir um gênero musical enquanto houver discos associados a ele.

As regras são verificadas na camada Application, fora dos controllers.

## Observações

- As migrations ficam versionadas em `VinylStore.Infrastructure/Migrations`.
- A base de dados é criada/atualizada por `dotnet ef database update`.
- Para entregar, substitua `[coloque seu nome completo]` pelo seu nome antes de enviar o repositório.
