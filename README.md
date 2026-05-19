# SistemaVendasPlus

SistemaVendasPlus é uma aplicação ASP.NET Core MVC para ponto de venda (PDV), cadastro de produtos, controle de lotes em estoque e consulta de vendas realizadas.

## Funcionalidades

- Tela inicial de ponto de venda.
- Busca de produtos com autocomplete via JavaScript.
- Montagem de carrinho no navegador antes de finalizar a venda.
- Validação de produto, quantidade, preço unitário e lotes selecionados.
- Finalização da venda em uma única requisição `POST`.
- Baixa automática da quantidade dos lotes vendidos.
- Cadastro, edição, listagem e remoção de produtos.
- Cadastro de lotes vinculados a produtos.
- Listagem de produtos com quantidade total em estoque somando todos os lotes.
- Histórico de vendas com filtro por data.
- Layout moderno com menu lateral.

## Tecnologias

- .NET 10
- ASP.NET Core MVC
- Entity Framework Core 10
- SQLite
- Bootstrap
- JavaScript

## Estrutura Principal

```text
SistemaVendasPlus/
  Controllers/
    ProductsController.cs
    SalesController.cs
  Data/
    ApplicationDbContext.cs
  Models/
    Product.cs
    Batch.cs
    Sale.cs
    SaleItem.cs
    SaleItemBatch.cs
    CreateBatchRequest.cs
    CreateSaleRequest.cs
    SalesIndexViewModel.cs
  Service/
    SaleService.cs
  Views/
    Products/
    Sales/
    Shared/
  wwwroot/
    css/site.css
```

## Modelo de Dados

### Product

Representa o produto vendido no sistema.

Campos principais:

- `Id`
- `Name`
- `Description`
- `Batches`
- `SaleItems`

### Batch

Representa um lote de estoque vinculado a um produto.

Campos principais:

- `Name`: chave primária do lote.
- `ManufactureDate`: data de fabricação opcional.
- `ExpirationDate`: data de validade obrigatória.
- `Quantity`: quantidade disponível.
- `ProductId`: produto vinculado ao lote.

### Sale

Representa uma venda realizada.

Campos principais:

- `Id`
- `SaleDate`
- `Quantity`
- `TotalPurchaseValue`
- `SoldProducts`

### SaleItem

Representa um produto vendido dentro de uma venda.

Campos principais:

- `Id`
- `SaleId`
- `ProductId`
- `Quantity`
- `SoldBatches`

### SaleItemBatch

Representa os lotes usados em cada item vendido.

Campos principais:

- `SaleItemId`
- `BatchName`
- `Quantity`

## Banco de Dados

O projeto usa SQLite.

A connection string está em `SistemaVendasPlus/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=SistemaVendasPlus.db"
  }
}
```

O arquivo do banco local é:

```text
SistemaVendasPlus/SistemaVendasPlus.db
```

## Como Executar

Na raiz da solução:

```powershell
dotnet restore
dotnet build .\SistemaVendasPlus.slnx
dotnet run --project .\SistemaVendasPlus\SistemaVendasPlus.csproj
```

Pelo `launchSettings.json`, a aplicação usa:

```text
http://localhost:5268
https://localhost:7068
```

A rota inicial abre diretamente a tela de PDV:

```text
/Sales/PointOfSale
```

## Migrations

As migrations existentes criam:

- Tabela `Products`
- Tabela `Batches`
- Tabela `Sales`
- Tabela `SaleItems`
- Tabela `SaleItemBatches`
- Coluna `SaleDate` em `Sales`

Para criar uma nova migration:

```powershell
dotnet ef migrations add NomeDaMigration --project .\SistemaVendasPlus\SistemaVendasPlus.csproj --startup-project .\SistemaVendasPlus\SistemaVendasPlus.csproj
```

Para aplicar as migrations no SQLite:

```powershell
dotnet ef database update --project .\SistemaVendasPlus\SistemaVendasPlus.csproj --startup-project .\SistemaVendasPlus\SistemaVendasPlus.csproj
```

## Rotas Principais

### Interface MVC

- `/Sales/PointOfSale`: tela principal do ponto de venda.
- `/Sales`: histórico de vendas com filtro por data.
- `/Products`: listagem de produtos com estoque total.
- `/Products/Add`: cadastro de produto.
- `/Products/Edit/{id}`: edição do produto e visualização dos lotes.
- `/Products/CreateBatch?productId={id}`: cadastro de lote para um produto.

### Endpoints JSON

- `GET /api/sales/products?term={texto}`: autocomplete de produtos.
- `GET /api/sales/products/{productId}/batches`: lotes disponíveis de um produto.
- `POST /api/sales`: finaliza uma venda.
- `GET /api/sales/{id}`: consulta uma venda por ID.

Exemplo de requisição para finalizar venda:

```json
{
  "items": [
    {
      "productId": 1,
      "quantity": 3,
      "unitPrice": 10.5,
      "batches": [
        {
          "batchName": "LOT-001",
          "quantity": 3
        }
      ]
    }
  ]
}
```

## Fluxo de Venda

1. O usuário acessa a tela de PDV.
2. Pesquisa um produto pelo autocomplete.
3. Informa quantidade e preço unitário.
4. Seleciona os lotes que serão usados na venda.
5. Adiciona o item ao carrinho.
6. Repete o processo para outros produtos, se necessário.
7. Clica em `Finish Sale`.
8. O sistema cria `Sale`, `SaleItem` e `SaleItemBatch`.
9. O estoque dos lotes é reduzido automaticamente.

## Observações

- Os nomes de classes, propriedades, controllers e views foram mantidos em inglês.
- O `SaleService` concentra a regra de processamento da venda.
- A interface usa menu lateral e a tela inicial do sistema é o ponto de venda.
