# Curso Entity Framework Core

Projeto console em C# desenvolvido para estudar o Entity Framework Core com SQL Server. O exemplo utiliza Code First, Fluent API, Data Annotations, migrations, rastreamento de entidades e carregamento relacionado.

## Tecnologias

- .NET 11
- C#
- Entity Framework Core 11
- SQL Server
- SQL Server Express ou LocalDB
- dotnet CLI

## Funcionalidades estudadas

- Configuração do `DbContext`
- Mapeamento de entidades com Data Annotations e Fluent API
- Entidades: `Cliente`, `Produto`, `Pedido` e `PedidoItem`
- Relacionamentos entre cliente, pedido e produto
- Inserção simples e em massa
- Consultas com LINQ
- Rastreamento e `AsNoTracking`
- Atualização de entidades conectadas e desconectadas
- Remoção de registros
- Carregamento adiantado com `Include` e `ThenInclude`
- Migrations e scripts SQL
- Política de retry para falhas transitórias

## Estrutura do projeto

```text
IntroEntityFramework/
|-- Curso/
|   |-- Data/
|   |   |-- ApplicationContext.cs
|   |   `-- Configuration/
|   |-- Migrations/
|   |-- Program.cs
|   `-- CursoEFCore.csproj
|-- Domain/
|   |-- Cliente.cs
|   |-- Pedido.cs
|   |-- PedidoItem.cs
|   `-- Produto.cs
|-- ValueObjects/
|   |-- StatusPedido.cs
|   |-- TipoFrete.cs
|   `-- TipoProduto.cs
|-- PrimeiraMigracao.SQL
|-- Idempotente.SQL
`-- Curso.slnx
```

## Pré-requisitos

- .NET SDK 11
- SQL Server ou SQL Server Express
- Permissão para criar o banco de dados `CursoEFCore`
- Ferramenta global `dotnet-ef`

Instale a ferramenta do Entity Framework, caso ainda não esteja disponível:

```powershell
dotnet tool install --global dotnet-ef --version 11.0.1
```

## Configuração do banco

A conexão está configurada em `Curso/Data/ApplicationContext.cs`:

```text
Server=localhost;
Database=CursoEFCore;
Trusted_Connection=True;
TrustServerCertificate=True;
```

Essa configuração usa autenticação integrada do Windows. Se o SQL Server estiver em outra instância ou exigir autenticação SQL, altere a string de conexão no `ApplicationContext`.

## Restaurar e executar

Na raiz da solução:

```powershell
dotnet restore
dotnet build
dotnet run --project .\Curso\CursoEFCore.csproj
```

Por padrão, o método ativo em `Program.cs` executa a remoção de um registro. Os outros exemplos estão disponíveis como métodos privados e podem ser ativados comentando/descomentando a chamada desejada no método `Main`.

> Atenção: os exemplos realizam operações reais no banco de dados. Antes de executar, confira o método ativo em `Main` e confirme se os dados usados existem.

## Aplicar as migrations

Na raiz do projeto, execute:

```powershell
dotnet ef database update --project .\Curso\CursoEFCore.csproj
```

Para criar uma nova migration após alterar o modelo:

```powershell
dotnet ef migrations add NomeDaMigracao --project .\Curso\CursoEFCore.csproj
```

Para desfazer a última atualização:

```powershell
dotnet ef database update NomeDaMigracaoAnterior --project .\Curso\CursoEFCore.csproj
```

Para remover a migration criada mais recentemente e que ainda não foi aplicada:

```powershell
dotnet ef migrations remove --project .\Curso\CursoEFCore.csproj
```

## Gerar scripts SQL

Script da migration:

```powershell
dotnet ef migrations script --project .\Curso\CursoEFCore.csproj --output .\PrimeiraMigracao.SQL
```

Script idempotente:

```powershell
dotnet ef migrations script --project .\Curso\CursoEFCore.csproj --output .\Idempotente.SQL --idempotent
```
