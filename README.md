# Catálogo de Produtos — API

ASP.NET Core 10 Web API + EF Core + SQL Server local, com Basic Auth (Base64).

## Configuração segura (sem segredos no Git)

`appsettings.json` contém apenas a conexão padrão para o **SQL Server LocalDB** com autenticação integrada do Windows (sem usuário/senha). As credenciais de administrador ficam somente nos **User Secrets** do `dotnet user-secrets` (fora do repositório).

Referência de chaves: `appsettings.Example.json` (somente placeholders).

```powershell
# Credenciais de admin (Basic Auth) — configure com valores próprios
dotnet user-secrets set "Admin:Usuario" "admin"
dotnet user-secrets set "Admin:Senha" "SUA_SENHA_FORTE"

# Opcional: apontar para outra instância local (ex.: SQLEXPRESS)
dotnet user-secrets set "ConnectionStrings:Catalogo" "Server=localhost\SQLEXPRESS;Database=CatalogoProdutos;Integrated Security=True;TrustServerCertificate=True"

# Verificar chaves configuradas
dotnet user-secrets list
```

> Nunca coloque `Admin:Senha` ou connection strings com senha em `appsettings*.json`.

## Banco de dados (SQL Server local)

```powershell
# 1. Iniciar o SQL Server LocalDB (não exige elevação de administrador)
& "C:\Program Files\Microsoft SQL Server\170\Tools\Binn\SqlLocalDB.exe" start MSSQLLocalDB

# 2. Aplicar as migrations (cria o banco CatalogoProdutos e a tabela Produtos)
dotnet ef database update

# Para regenerar migrations do zero (somente em base local sem dados importantes):
# Remove-Item Migrations\*.cs
# dotnet ef migrations add InitialCreate
# dotnet ef database update
```

Se preferir usar o serviço `SQL Server (SQLEXPRESS)` em vez do LocalDB, inicie-o com privilégios de administrador (`Start-Service 'MSSQL$SQLEXPRESS'`) e configure a connection string via `dotnet user-secrets` como no exemplo acima.

## Executar a API

```powershell
dotnet run --launch-profile http
# Swagger (Development): http://localhost:5053/swagger
# Endpoint público:      GET  http://localhost:5053/api/produtos
# Login (Basic Auth):    POST http://localhost:5053/api/login
# CRUD admin:            /api/admin/produtos
```
