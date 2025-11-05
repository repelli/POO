

namespace SistemaFuncionariosMVC.Models
{
    public class Vendedor : Funcionarios
    {
        public Vendedor()
        {

        }


        public Vendedor(string NomeConstrutor, double SalarioBaseConstrutor) : base(NomeConstrutor, SalarioBaseConstrutor)
        {

        }


        public override double CalcularSalario() => SalarioBase * 1.2;
    }
}