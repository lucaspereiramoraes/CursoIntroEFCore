using CursoEFCore.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

// Método Fluent API

namespace CursoEFCore.Configuration
{
    public class ClienteConfiguration : IEntityTypeConfiguration<Cliente>
    {
        public void Configure(EntityTypeBuilder<Cliente> builder)
        {
            builder.ToTable("Clientes"); // Define o nome da tabela no banco de dados como "Clientes"
            builder.HasKey(p => p.Id); // Define a propriedade Id como chave primária da entidade Cliente
            builder.Property(p => p.Nome).HasMaxLength(80).IsRequired(); // Define a propriedade Nome como obrigatória e com tamanho máximo de 80 caracteres
            builder.Property(p => p.Telefone).HasColumnType("VARCHAR(11)"); // Define a propriedade Telefone como do tipo VARCHAR com tamanho máximo de 11 caracteres
            builder.Property(p => p.CEP).HasColumnType("CHAR(8)").IsRequired(); // Define a propriedade CEP como do tipo CHAR com tamanho fixo de 8 caracteres
            builder.Property(p => p.Estado).HasColumnType("CHAR(2)").IsRequired(); // Define a propriedade Estado como do tipo CHAR com tamanho fixo de 2 caracteres
            builder.Property(p => p.Cidade).HasMaxLength(60).IsRequired(); // Define a propriedade Cidade como obrigatória e com tamanho máximo de 60 caracteres

            builder.HasIndex(i => i.Telefone).HasName("idx_cliente_telefone");
        }
    }
}