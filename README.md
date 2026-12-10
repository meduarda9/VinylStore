VinylStore — Loja Virtual de Discos

1. Identificação:

Aluna: Maria Eduarda de Oliveira
Domínio: Loja virtual de discos de vinil.

2. Comandos de execução:

Pré-requisitos: .NET SDK 8 e PostgreSQL configurado.

Na raiz do projeto, execute:

dotnet restore

Para aplicar as migrations:

dotnet ef database update --project VinylStore.Infrastructure --startup-project VinylStore.Web

Para iniciar a aplicação:

dotnet run --project VinylStore.Web --urls http://0.0.0.0:5000

No GitHub Codespaces, abra a porta 5000 na aba Ports e acesse o Swagger pelo endereço disponibilizado, acrescentando /swagger, ou clicando em ApiSwagger pela Home.

3. Exemplos de requisição JSON:

POST — Cadastrar disco

Endpoint: /api/Discos

{
  "titulo": "Minutes to Midnight",
  "artista": "Linkin Park",
  "preco": 189.90,
  "quantidadeEstoque": 10,
  "generoMusicalId": 3
}

PUT — Atualizar disco

Endpoint: /api/Discos/1

{
  "id": 1,
  "titulo": "Clancy",
  "artista": "Twenty One Pilots",
  "preco": 351.03,
  "quantidadeEstoque": 8,
  "generoMusicalId": 4
}

Observação: os IDs utilizados devem existir no banco de dados. No exemplo de PUT, o ID 1 deve corresponder ao disco que será atualizado.

