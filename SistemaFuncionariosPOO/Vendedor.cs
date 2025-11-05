namespace sistema_de_funcionarios
{
    public class Vendedor : Funcionario
    {
//construtor


 public Vendedor( string NomeConstrutor, double SalarioBaseConstrutor) : base(NomeConstrutor, SalarioBaseConstrutor){

 }
 //sobreescrever metodo
         public override double CalcularSalario()
        {
           return SalarioBase * 1.2; // 20% de bonus
        }


    }
}