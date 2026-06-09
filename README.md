# ◤ Reentry — Catálogo da Nova Economia Espacial

> Plataforma para catalogar, monitorar e analisar o impacto de tecnologias derivadas da exploração espacial (*spinoffs*) nos setores da Terra — Saúde, Agricultura, Consumo, Energia e Transporte.
>
> **"Tecnologia que sai da órbita e volta para transformar a Terra."**

Projeto da disciplina **C# Development** (FIAP — Engenharia de Software, Turma 3ESPS). Arquitetura desacoplada baseada em serviços, orquestrada com **.NET Aspire**, alinhada à **ODS 9** e ao eixo **Space Connect**.

---

## 🚀 Stack

| Camada | Tecnologia |
|--------|-----------|
| Orquestração | **.NET Aspire 9.4** (AppHost + ServiceDefaults) |
| Back-End | **ASP.NET Core Web API** (.NET 9), **EF Core 9** + **Pomelo MySQL**, padrão **Repository** |
| Segurança | **BCrypt** (hash de senha) · autenticação por **Cookies + Claims** (perfis Pesquisador/Administrador) |
| Front-End | **ASP.NET Core MVC** + **Bootstrap 5** + Chart.js (consome a API via `HttpClient`) |
| Banco | **MySQL 8.x** (sem Docker) |
| Observabilidade | OpenTelemetry, health checks, Aspire Dashboard, Swagger |

## 🧩 Projetos

```
ProjetoGS.AppHost          → orquestrador Aspire (API + Web + MySQL)
ProjetoGS.ServiceDefaults  → telemetria, health checks, resiliência, service discovery
ProjetoGS.ApiService       → API REST + EF Core + Repository + BCrypt
ProjetoGS.Web              → MVC + Bootstrap 5 (Cookies/Claims, HttpClient)
```

Detalhes em [`docs/ARQUITETURA.md`](docs/ARQUITETURA.md).

---

## ⚙️ Pré-requisitos

- **.NET SDK 9.0**
- **MySQL 8.x** em execução (ex.: instalado pelo MySQL Workbench)
- Aspire workload não é necessário (o AppHost usa o SDK `Aspire.AppHost.Sdk` via NuGet)

## 🗄️ Banco de dados

1. Suba o MySQL e crie um usuário/senha de acesso.
2. (Opcional) Rode o script para criar o schema com dados iniciais:
   ```bash
   mysql -u root -p < database/script_mysql.sql
   ```
   > Mesmo sem rodar o script, a API cria o schema e popula os dados automaticamente
   > na primeira execução (EF Core `EnsureCreated` + seed).
3. Ajuste a connection string em **`ProjetoGS.AppHost/appsettings.json`**:
   ```json
   "ConnectionStrings": {
     "mysqldb": "server=localhost;port=3306;database=reentry;user=root;password=SUA_SENHA"
   }
   ```

## ▶️ Executando (recomendado — via Aspire)

```bash
cd ProjetoGS
dotnet run --project ProjetoGS.AppHost
```
Abra o **Aspire Dashboard** (URL exibida no console) para acessar Web, API, logs e telemetria.

### Executando os serviços isoladamente (sem Aspire)

```bash
# Terminal 1 — API
ConnectionStrings__mysqldb="server=localhost;port=3306;database=reentry;user=root;password=SUA_SENHA" \
  dotnet run --project ProjetoGS.ApiService
# Swagger: http://localhost:5001/swagger

# Terminal 2 — Web (aponte para a API)
ApiBaseUrl="http://localhost:5001" dotnet run --project ProjetoGS.Web
```

## 👤 Usuários de demonstração

| Perfil | E-mail | Senha |
|--------|--------|-------|
| Administrador | `admin@reentry.space` | `Admin@123` |
| Pesquisador | `pesquisador@reentry.space` | `Pesq@123` |

- **Administrador:** pode criar, editar e excluir tecnologias.
- **Pesquisador:** acessa o painel e consulta o catálogo (sem alterar).

---

## 📡 Principais endpoints da API

| Método | Rota | Descrição |
|--------|------|-----------|
| `POST` | `/api/auth/register` · `/api/auth/login` | Cadastro/login (BCrypt) |
| `GET` | `/api/tecnologias` · `/api/tecnologias/{id}` | Listagem / detalhe |
| `GET` | `/api/tecnologias/stats` | Estatísticas do painel |
| `POST`/`PUT`/`DELETE` | `/api/tecnologias` | CRUD (Administrador) |
| `GET` | `/api/categorias` | Categorias de impacto |
| `GET` | `/health` · `/swagger` | Observabilidade / docs |

## ✅ Funcionalidades

- Dashboard com cards de métricas, gráfico de distribuição e tabela de últimos cadastros.
- CRUD de tecnologias com busca por nome/missão.
- Catálogo classificado por setor da Terra beneficiado.
- Autenticação por cookies com perfis via Claims e rotas protegidas por diretiva.
- Resiliência: se a API estiver indisponível, o painel é exibido com aviso em vez de quebrar.

---

## 📄 Licença / Acadêmico

Projeto acadêmico FIAP. Veja `equipes.txt` para os integrantes (RMs).
