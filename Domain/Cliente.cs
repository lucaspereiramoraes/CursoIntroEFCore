using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

// Usando DataAnotations

namespace CursoEFCore.Domain
{
    [Table("Clientes")] // Para informar que a classe Cliente será mapeada para a tabela Clientes do banco de dados
    public class Cliente
    {
        [Key] // Para informar que a propriedade Id é a chave primária da tabela Cliente
        public int Id { get; set; }
        [Required] // Para informar que a propriedade Nome é obrigatória (NOT NULL)
        public string Nome { get; set; }
        [Column("Phone")] // Para informar que a propriedade Telefone será mapeada para a coluna Phone da tabela Cliente
        public string Telefone { get; set; }
        public string CEP { get; set; }
        public string Estado { get; set; }
        public string Cidade { get; set; }
        
    }
}