using Microsoft.EntityFrameworkCore;
using ProjetoGS.ApiService.Models;

namespace ProjetoGS.ApiService.Data;

/// <summary>
/// Garante a criação do schema (EnsureCreated) e popula dados iniciais.
/// Cria um Administrador e um Pesquisador padrão com senha hasheada via BCrypt.
/// </summary>
public static class DbInitializer
{
    public static async Task SeedAsync(AppDbContext db)
    {
        await db.Database.EnsureCreatedAsync();

        if (!await db.Usuarios.AnyAsync())
        {
            db.Usuarios.AddRange(
                new Usuario
                {
                    Nome = "Administrador Reentry",
                    Email = "admin@reentry.space",
                    Perfil = "Administrador",
                    SenhaHash = BCrypt.Net.BCrypt.HashPassword("Admin@123")
                },
                new Usuario
                {
                    Nome = "Pesquisador Reentry",
                    Email = "pesquisador@reentry.space",
                    Perfil = "Pesquisador",
                    SenhaHash = BCrypt.Net.BCrypt.HashPassword("Pesq@123")
                });
            await db.SaveChangesAsync();
        }

        if (!await db.Categorias.AnyAsync())
        {
            db.Categorias.AddRange(
                new CategoriaImpacto { Nome = "Saúde", Descricao = "Medicina, diagnósticos e equipamentos hospitalares." },
                new CategoriaImpacto { Nome = "Agricultura", Descricao = "Monitoramento agrícola, sensores e precisão." },
                new CategoriaImpacto { Nome = "Consumo", Descricao = "Produtos e tecnologias do dia a dia." },
                new CategoriaImpacto { Nome = "Energia", Descricao = "Geração, eficiência e armazenamento de energia." },
                new CategoriaImpacto { Nome = "Transporte", Descricao = "Mobilidade, segurança e logística." });
            await db.SaveChangesAsync();
        }

        if (!await db.Tecnologias.AnyAsync())
        {
            var saude = await db.Categorias.FirstAsync(c => c.Nome == "Saúde");
            var agro = await db.Categorias.FirstAsync(c => c.Nome == "Agricultura");
            var consumo = await db.Categorias.FirstAsync(c => c.Nome == "Consumo");
            var energia = await db.Categorias.FirstAsync(c => c.Nome == "Energia");
            var transporte = await db.Categorias.FirstAsync(c => c.Nome == "Transporte");

            db.Tecnologias.AddRange(
                new Tecnologia { Nome = "Espuma Viscoelástica", Descricao = "Material de absorção de impacto desenvolvido para assentos de astronautas, hoje em colchões e travesseiros.", MissaoOrigem = "Apollo", AnoReentrada = 1991, NivelMaturidade = 9, CategoriaImpactoId = consumo.Id },
                new Tecnologia { Nome = "Sensor CMOS de Imagem", Descricao = "Sensores compactos de câmera criados para sondas, base das câmeras de smartphones.", MissaoOrigem = "JPL Deep Space", AnoReentrada = 1995, NivelMaturidade = 9, CategoriaImpactoId = consumo.Id },
                new Tecnologia { Nome = "Purificador de Água Avançado", Descricao = "Tecnologia de filtragem da ISS aplicada a purificadores domésticos e regiões sem saneamento.", MissaoOrigem = "ISS", AnoReentrada = 2006, NivelMaturidade = 8, CategoriaImpactoId = saude.Id },
                new Tecnologia { Nome = "Termômetro de Ouvido Infravermelho", Descricao = "Medição de temperatura por infravermelho derivada de sensores estelares.", MissaoOrigem = "Observação Astronômica", AnoReentrada = 1991, NivelMaturidade = 9, CategoriaImpactoId = saude.Id },
                new Tecnologia { Nome = "Monitoramento Agrícola por Satélite", Descricao = "Imagens multiespectrais para precisão no agronegócio e previsão de safra.", MissaoOrigem = "Landsat", AnoReentrada = 2000, NivelMaturidade = 8, CategoriaImpactoId = agro.Id },
                new Tecnologia { Nome = "Células Solares de Alta Eficiência", Descricao = "Painéis fotovoltaicos otimizados para satélites, adaptados à geração terrestre.", MissaoOrigem = "Satélites GEO", AnoReentrada = 2003, NivelMaturidade = 7, CategoriaImpactoId = energia.Id },
                new Tecnologia { Nome = "Ferramentas Sem Fio", Descricao = "Ferramentas elétricas portáteis criadas para coleta de amostras lunares.", MissaoOrigem = "Apollo", AnoReentrada = 1983, NivelMaturidade = 9, CategoriaImpactoId = consumo.Id },
                new Tecnologia { Nome = "Sistema Anticolisão de Aeronaves", Descricao = "Algoritmos de navegação espacial aplicados à segurança do transporte aéreo.", MissaoOrigem = "NASA Aviation", AnoReentrada = 1998, NivelMaturidade = 8, CategoriaImpactoId = transporte.Id });
            await db.SaveChangesAsync();
        }
    }
}
