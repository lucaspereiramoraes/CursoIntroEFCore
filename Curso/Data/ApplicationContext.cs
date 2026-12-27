using CursoEFCore.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Logging;

namespace CursoEFCore.Data
{
    public class ApplicationContext : DbContext // Classe herdando DbContext
    {
        private static readonly ILoggerFactory _Logger = LoggerFactory.Create(p=>p.AddConsole());
        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<Produto> Produtos { get; set; }
        public DbSet<Cliente> Clientes { get; set; }

        // DbSet é uma coleção de entidades do tipo especificado, que podem ser consultadas e salvas no banco de dados.
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) // Método que configura o contexto do banco de dados
        {
            optionsBuilder
                .UseLoggerFactory(_Logger)
                .EnableSensitiveDataLogging()
            // Configura a conexão com o banco de dados SQL Server usando a string de conexão fornecida.
                .UseSqlServer("Server=localhost;Database=CursoEFCore;Trusted_Connection=True;TrustServerCertificate=True;", // Configura a conexão com o banco de dados SQL Server usando a string de conexão fornecida.
                 p=>p.EnableRetryOnFailure( // Configura a política de retry para falhas de conexão com o banco de dados, permitindo até 2 tentativas com um atraso máximo de 5 segundos entre elas.
                    maxRetryCount: 2, // Número máximo de tentativas de retry em caso de falha na conexão com o banco de dados
                    maxRetryDelay: TimeSpan.FromSeconds(5), // Tempo máximo de espera entre tentativas de retry em caso de falha na conexão com o banco de dados
                    errorNumbersToAdd: null) // Lista de códigos de erro adicionais que devem ser tratados como falhas transitórias, permitindo retry
                    .MigrationsHistoryTable("curso_ef_core")); // Configura o nome da tabela que armazenará o histórico de migrações do Entity Framework Core, permitindo que o EF Core rastreie quais migrações foram aplicadas ao banco de dados.
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder) // Método que configura o modelo de dados
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationContext).Assembly);
            MapearPropriedadesEsquecidas(modelBuilder);

            // Método ApplyConfigurationsFromAssembly carrega todas as configurações de entidades (como ClienteConfiguration) do assembly atual, aplicando-as ao modelo de dados.
            // Assemble é o conjunto de arquivos compilados que formam a aplicação, e typeof(ApplicationContext).Assembly obtém o assembly onde a classe ApplicationContext está definida.
        }

        //Configurando propriedades que foram esquecidas
        private void MapearPropriedadesEsquecidas(ModelBuilder modelBuilder)
        {
            foreach(var entity in modelBuilder.Model.GetEntityTypes())
            {
                var properties = entity.GetProperties().Where(p=>p.ClrType == typeof(string));
                
                foreach(var property in properties)
                {
                    if(string.IsNullOrEmpty(property.GetColumnType()) && !property.GetMaxLength().HasValue)
                    {
                        //property.SetMaxLength(100);
                        property.SetColumnType("VARCHAR(100)");
                    }
                }
            }
        }
    }
}