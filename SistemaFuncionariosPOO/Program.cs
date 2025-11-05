namespace sistema_de_funcionarios;

class Program
{
    static void Main(string[] args)
    {
        List<Funcionario> funcionarios = new List<Funcionario>{
            new Gerente("kessia", 5000),
            new Vendedor("Thiago", 3000)
        };

        //Console.Writeln(funcionarios[1])

        foreach (var funcionario in funcionarios)
        {
            funcionario.ExibirResumo();
        }
    }
}
