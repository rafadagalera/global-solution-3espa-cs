# Documento Arquitetural — Reentry (ProjetoGS)

**Reentry — Catálogo da Nova Economia Espacial**
Plataforma para catalogar, monitorar e analisar o impacto de tecnologias derivadas da exploração espacial (*spinoffs*) nos setores da Terra.

- **Disciplina:** C# Development (FIAP — Turma 3ESPS)
- **ODS:** 9 — Indústria, Inovação e Infraestrutura · Eixo *Space Connect*
- **Restrições atendidas:** arquitetura desacoplada baseada em serviços; .NET mais recente; **sem Docker**.

---

## 1. Visão geral

A solução é **uma plataforma única**, distribuída em serviços e orquestrada pelo **.NET Aspire**. O front-end (MVC) nunca acessa o banco diretamente — ele consome a API exclusivamente via HTTP (`HttpClient`).

```mermaid
flowchart TD
    subgraph AppHost[".NET Aspire AppHost — Orquestração, Logs e Telemetria"]
        direction LR
        Web["ProjetoGS.Web<br/>ASP.NET Core MVC + Bootstrap 5<br/>Cookies + Claims"]
        Api["ProjetoGS.ApiService<br/>Web API + EF Core + Repository<br/>BCrypt"]
        Dash["Aspire Dashboard<br/>(observabilidade)"]
    end
    DB[("MySQL 8.x<br/>schema: reentry")]
    User(["Usuário<br/>Pesquisador / Administrador"])

    User -->|HTTPS| Web
    Web -->|HTTP / HttpClient<br/>service discovery| Api
    Api -->|EF Core / Pomelo| DB
    Web -.->|OpenTelemetry| Dash
    Api -.->|OpenTelemetry| Dash
```

> O MySQL **não** é containerizado (restrição "sem Docker"). O AppHost referencia uma
> instância MySQL existente via *connection string* (`AddConnectionString("mysqldb")`).

---

## 2. Pilares do projeto (mapeamento dos requisitos)

### A. Orquestração e Monitoramento (.NET Aspire)
- `ProjetoGS.AppHost` orquestra o ciclo de vida da API, do Front MVC e a ligação com o banco.
- `ProjetoGS.ServiceDefaults` adiciona **OpenTelemetry** (logs/métricas/traces), **health checks** (`/health`, `/alive`), **service discovery** e **resiliência** de HTTP.
- Aspire Dashboard fornece logs e telemetria integrados.

### B. Camada de Dados e Back-End (`ProjetoGS.ApiService`)
- **Modelagem relacional** (MySQL): entidades `Tecnologias`, `Categorias` (Categorias de Impacto) e `Usuarios`.
- **Padrão Repository isolado por interfaces** (`IRepository<T>`, `ITecnologiaRepository`, `IUsuarioRepository`) sobre **Entity Framework Core** (provider **Pomelo MySQL**).
- **Segurança (criptografia):** nenhuma senha em texto plano — hash **BCrypt** no cadastro e na validação.
- **Endpoints:** CRUD de tecnologias + endpoint de estatísticas agregadas `/api/tecnologias/stats`.

### C. Interface e Consumo (`ProjetoGS.Web`)
- **Consumo desacoplado:** MVC consome a API somente via `HttpClient` (sem acesso direto ao banco).
- **Painel/Dashboard (Bootstrap 5):** cards de métricas (total de tecnologias, missões mapeadas, setores beneficiados), barras de progresso + gráfico (Chart.js) por setor, e tabela responsiva com os últimos cadastros.
- **Controle de acesso por Claims:** autenticação por **Cookies**; o perfil (`Pesquisador`/`Administrador`) é injetado via `Claims`. Rotas de criação/edição/exclusão protegidas por `[Authorize(Roles = "Administrador")]`.

---

## 3. Estrutura da solução

```
ProjetoGS/
 ├── ProjetoGS.AppHost/          # Orquestração .NET Aspire
 ├── ProjetoGS.ServiceDefaults/  # Telemetria, health checks, resiliência, service discovery
 ├── ProjetoGS.ApiService/       # API REST (Controllers, Services via Repository, EF Core)
 │    ├── Controllers/           # Auth, Categorias, Tecnologias (CRUD + stats)
 │    ├── Models/                # Tecnologia, CategoriaImpacto, Usuario
 │    ├── Data/                  # AppDbContext + DbInitializer (seed)
 │    ├── Repositories/          # IRepository<T> + implementações (padrão Repository)
 │    └── Dtos/
 ├── ProjetoGS.Web/              # ASP.NET Core MVC + Bootstrap 5
 │    ├── Controllers/           # Account (cookies/claims), Home (dashboard), Tecnologias
 │    ├── Services/              # IReentryApiClient (HttpClient tipado)
 │    ├── Models/                # ViewModels e DTOs espelhados
 │    └── Views/
 ├── database/script_mysql.sql   # Script de criação + carga inicial
 └── docs/ARQUITETURA.md         # Este documento
```

---

## 4. Modelo de dados

```mermaid
erDiagram
    CATEGORIAS ||--o{ TECNOLOGIAS : classifica
    CATEGORIAS {
        int Id PK
        string Nome
        string Descricao
    }
    TECNOLOGIAS {
        int Id PK
        string Nome
        string Descricao
        string MissaoOrigem
        int AnoReentrada
        int NivelMaturidade
        int CategoriaImpactoId FK
        datetime CriadoEm
    }
    USUARIOS {
        int Id PK
        string Nome
        string Email "único"
        string SenhaHash "BCrypt"
        string Perfil "Pesquisador/Administrador"
        datetime CriadoEm
    }
```

---

## 5. Endpoints da API

| Método | Rota | Descrição | Acesso |
|--------|------|-----------|--------|
| POST | `/api/auth/register` | Cadastra usuário (hash BCrypt) | público |
| POST | `/api/auth/login` | Valida credenciais (BCrypt) e retorna perfil | público |
| GET | `/api/categorias` | Lista categorias de impacto | autenticado (via Web) |
| GET | `/api/tecnologias` | Lista tecnologias | autenticado (via Web) |
| GET | `/api/tecnologias/{id}` | Detalhe de tecnologia | autenticado (via Web) |
| GET | `/api/tecnologias/stats` | Estatísticas agregadas do painel | autenticado (via Web) |
| POST | `/api/tecnologias` | Cria tecnologia | Administrador |
| PUT | `/api/tecnologias/{id}` | Atualiza tecnologia | Administrador |
| DELETE | `/api/tecnologias/{id}` | Remove tecnologia | Administrador |
| GET | `/health`, `/alive` | Observabilidade (Aspire) | infra |
| GET | `/swagger` | Documentação OpenAPI | dev |

> O controle por perfil (Administrador vs. Pesquisador) é aplicado na camada MVC via Claims/`[Authorize]`,
> que é quem mantém a sessão por Cookie. A API permanece sem estado (stateless).

---

## 6. Decisões de arquitetura

- **Plataforma única, não dois projetos soltos:** o MVC consome a API de fato (HttpClient + service discovery do Aspire), atendendo ao requisito de "consumo desacoplado".
- **Sem Docker:** MySQL provido por *connection string* em vez de contêiner — coerente com a restrição do enunciado.
- **net9 + Aspire 9.4 + EF Core 9 + Pomelo 9:** combinação estável e suportada (EF/Pomelo ainda não possuem build estável para net10).
- **Repository genérico + específicos:** reutilização (`Repository<T>`) sem perder consultas especializadas (includes, agregações de `stats`).
- **Resiliência/offline:** a Web trata indisponibilidade da API exibindo o painel zerado com aviso, em vez de quebrar.
