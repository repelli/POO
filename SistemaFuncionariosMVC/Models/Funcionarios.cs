
using System.ComponentModel.DataAnnotations;

namespace SistemaFuncionariosMVC.Models
{
    public abstract class Funcionarios
    {
        [Key] //chave primaria
        public int Id { get; set; }

        [Required] // obriga a passar um atributo

        public string Nome { get; set; } = string.Empty;

        [Range(0, 10000)] // determina que o salario vai de 0 10000

        public double SalarioBase { get; set; }


        public Funcionarios() { } //metodo construtor vazio exigido



        public Funcionarios(string NomeConstrutor, double SalarioBaseConstrutor)
        {
            Nome = NomeConstrutor;
            SalarioBase = SalarioBaseConstrutor;
        }


        public abstract double CalcularSalario();




    }
}