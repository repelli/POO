
using Microsoft.EntityFrameworkCore;
using SistemaFuncionariosMVC.Models;


namespace SistemaFuncionariosMVC.Data
{
    public class APPDbContext : DbContext
    {
        //recebe as opções de configuração do banco
        public APPDbContext(DbContextOptions<APPDbContext> options) : base(options)
        {

        }
        //direciona a classe Funcionario para a tabela TabelaFuncionario
        public DbSet<Funcionarios> TabelaFuncionario { get; set; }



        //sobreescreve o mpaeamento do modelo( uma unica tabela para guncionarios)

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<Funcionarios>() //começa a configurar a entidade base Funcionario
            .HasDiscriminator<string>("Cargo") // cria uma unica tabela, diferenciaando Gerente e Vendedor por cargo
            .HasValue<Gerente>("Gerente") // quando a instacia for gerente, grava "gerente em cargo
            .HasValue<Vendedor>("Vendedor"); // quando a instancia for vendedor, grava "vendedor" em cargo

        }



    }
}