using System;
using CursoEFCore.Domain;
using CursoEFCore.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace CursoEFCore
{
    class Program
    {
        static void Main(string[] args)
        {
            /*using var db = new Data.ApplicationContext();

            var existe = db.Database.GetPendingMigrations().Any();
            if(existe)
            {
                // Forma para verificar se existem Migrations pendentes
            }*/

            //InserirDados();
            //InserirDadosEmMassa();
            //ConsultaDados();
            //CadastrarPedido();
            //ConsultarPedidoCarregamentoAdiantado();
            //AtualizarDados();
            //AtualizandoClienteDesconectado();
            RemoverRegistro();
        }

        private static void InserirDados() // Método para inserir registros na tabela
        {
            var produto = new Produto
            {
                Descricao = "Produto teste",
                CodigoBarras = "14312423089574",
                Valor = 10m,
                TipoProduto = ValueObjects.TipoProduto.MercadoriaParaRevenda,
                Ativo = true
            };

            using var db = new Data.ApplicationContext();
            db.Produtos.Add(produto); // ou
            // db.Set<Produto>().Add(produto); // Inserindo pelo DbSet da entidade Produto
            //db.Entry(produto).State = EntityState.Added; // Inserindo pelo Entry do contexto, informando que o estado da entidade é Added (adicionado)
            //db.Add(produto); // inserindo pelo contexto, informando que a entidade é do tipo Produto

            var registros = db.SaveChanges(); // Salva as alterações no banco de dados e retorna o número de registros afetados
            Console.WriteLine($"Total de registros: {registros}"); // Retorna o total de registros afetados no banco de dados
        }

        private static void InserirDadosEmMassa()
        {
            var produto = new Produto
            {
                Descricao = "Produto teste",
                CodigoBarras = "54320697245360",
                Valor = 10m,
                TipoProduto = TipoProduto.MercadoriaParaRevenda,
                Ativo = true
            };

            var cliente = new Cliente
            {
                Nome = "Lucas Moraes",
                CEP = "63020300",
                Cidade = "Juazeiro do Norte",
                Estado = "CE",
                Telefone = "88999994455"
            };

            var listaClientes = new [] // Inserindo uma lista de clientes
            {
              new Cliente
              {
                  Nome = "Wanessa Pereira",
                  CEP = "63049350",
                  Cidade = "Juazeiro do Norte",
                  Estado = "CE",
                  Telefone = "88999954563"
              },
              new Cliente
              {
                  Nome = "Scarllet Laurenn",
                  CEP = "63022300",
                  Cidade = "Juazeiro do Norte",
                  Estado = "CE",
                  Telefone = "88999956112"
              }
            };

            using var db = new Data.ApplicationContext();
            //db.AddRange(produto, cliente);
            db.AddRange(listaClientes);


            var registros = db.SaveChanges();
        }

        public static void ConsultaDados() // Método para consultar via terminal
        {
            using var db = new Data.ApplicationContext();
            // var consultaPorSintaxe = (from c in db.Clientes where c.Id>0 select c).ToList();
            //var consultaPorMetodo = db.Clientes.Where(p=>p.Id>0).ToList(); // Com Tracking, será mapeado os dados da memória
            var consultaPorMetodo = db.Clientes
                .AsNoTracking() // Sem Tracking, será mapeado diretamente no banco de dados
                .OrderBy(p=>p.Id>0)
                .Where(p=>p.Id>0)
                .ToList();

            foreach(var cliente in consultaPorMetodo) 
            {
                Console.WriteLine("$Consultando cliente: {registros}");
                // db.Clientes.Find(cliente.Id); // Percorrendo clientes pela memória restreada utilizando o método Find
                db.Clientes.FirstOrDefault(p=>p.Id == cliente.Id); // Percorrendo clientes acessando diretamente o banco de dados
            }
        }

        private static void CadastrarPedido()
        {
            using var db = new Data.ApplicationContext();

            var cliente = db.Clientes.FirstOrDefault();
            var produto = db.Produtos.FirstOrDefault();

            var pedido = new Pedido
            {
                ClienteId = cliente.Id,
                IniciadoEm = DateTime.Now,
                FinalizadoEm = DateTime.Now,
                Observacao = "Observação teste",
                Status = StatusPedido.Analise,
                TipoFrete = TipoFrete.SemFrete,
                Itens = new List<PedidoItem>
                {
                    new PedidoItem
                    {
                        ProdutoId = produto.Id,
                        Desconto = 0,
                        Quantidade = 1,
                        Valor = 10
                    }
                }
            };

            db.Pedidos.Add(pedido);

            db.SaveChanges();
        }

        private static void ConsultarPedidoCarregamentoAdiantado()
        {
            using var db = new Data.ApplicationContext();
            var pedidos = db.Pedidos
                // Utilizando o método Include para retornar os dados do item cadastrado
                .Include(p=>p.Itens) // Mostra o primeiro nivel do include
                .ThenInclude(p=>p.Produto) // Mostra o segundo nível
                .ToList();

            Console.WriteLine(pedidos.Count);
        }

        private static void AtualizarDados()
        {
            using var db = new Data.ApplicationContext();

            // Atualizando um cadastro ja existeste
            var cliente1 = db.Clientes.Find(1);
            cliente1.Nome = "Lucas Moraes"; // Basta apenas informar o novo dado, o EFCore atualizará sem necessidade de digitar o comando Update

            //db.Clientes.Update(cliente);
            db.SaveChanges();
        }

        private static void AtualizandoClienteDesconectado()
        {
            using var db = new Data.ApplicationContext();

            //Atualizando um cliente desconectado
            var cliente = new Cliente
            {
                Id = 1
            };

            var clienteDesconectado = new
            {
                Nome = "Cliente desconectado",
                Telefone = "88999945567"
            };

            db.Attach(cliente); // Anexando o cliente ao contexto, informando que ele já existe no banco de dados
            db.Entry(cliente).CurrentValues.SetValues(clienteDesconectado); // Atualizando os valores do cliente desconectado para o cliente conectado

            db.SaveChanges();
        }

        private static void RemoverRegistro()
        {
            using var db = new Data.ApplicationContext();

            //var cliente = db.Clientes.Find(2); // Localizando o cliente de id 2 no banco de dados na tabela Clientes
            var cliente1 = new Cliente { Id = 3}; // Removendo o cliente do banco de necessidade do comando Select
            //Opções de remoção dos dados desejados
            //db.Clientes.Remove(cliente); //ou
            //db.Remove(cliente); //ou
            db.Entry(cliente1).State = EntityState.Deleted;

            db.SaveChanges();
        }
    }
}
