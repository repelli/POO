namespace sistema_de_funcionarios
{
    public class Gerente : Funcionario
    {
        //construtor de gerente
        public Gerente(string NomeConstrutor, double SalarioBaseConstrutor) : base(NomeConstrutor, SalarioBaseConstrutor)
        { } // já tem as informações dentro do funcionario



        //sobreescrever o método


        public override double CalcularSalario()
        {
            return SalarioBase * 1.5; //50% bonus
        }
    }
}