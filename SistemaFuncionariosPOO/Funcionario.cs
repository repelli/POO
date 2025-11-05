namespace sistema_de_funcionarios
{
    public abstract class Funcionario
    {
        public string Nome { get; set; } = string.Empty;
        public double SalarioBase { get; set; }


        //construtor

        public Funcionario(string NomeConstrutor, double SalarioBaseConstrutor)
        {
            Nome = NomeConstrutor;
            SalarioBase = SalarioBaseConstrutor;
        }


        public abstract double CalcularSalario();

        public virtual void ExibirResumo()
        {
            Console.WriteLine($"Funcionario: {Nome}");
            Console.WriteLine($"Salário base: R${SalarioBase:F2}");
            Console.WriteLine($"Salário final: R${CalcularSalario():F2}");

        }

    }
}