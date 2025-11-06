using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using SistemaFuncionariosMVC.Data;
using SistemaFuncionariosMVC.Models;

namespace SistemaFuncionariosMVC.Controllers
{
    public class FuncionarioController : Controller
    {
        private readonly APPDbContext _context;

        public FuncionarioController(APPDbContext contextConstrutor)
        {
            _context = contextConstrutor;
        }
        // método listas
        // assinc /await -> vai ao banco procurar a lista de funcionarios e enquanto isso as coisas funcionam normalmente
        public async Task<IActionResult> Index()
        {

            //ToLista - lista as informações dentro da tabela funcionario.
            var lista = await _context.TabelaFuncionario.ToListAsync();
            //retorna a view com a lista de funconariosno index.
            return View(lista);
        }
        //Formulario 

        [HttpGet] //listar - como se fosse um select no banco - retorna o formulário vazio
        public IActionResult Criar() => View();


        // Para cadastrar as informações do formulário
        [HttpPost]
        public async Task<IActionResult> Criar(string NomeConstrutor, double SalarioBaseConstrutor, string CargoConstrutor)
        {
            Funcionarios? novoFuncionario = null;
            if (CargoConstrutor == "Gerente")
            {
                novoFuncionario = new Gerente(NomeConstrutor, SalarioBaseConstrutor);
            }
            else if (CargoConstrutor == "Vendedor")
            {

                novoFuncionario = new Vendedor(NomeConstrutor, SalarioBaseConstrutor);
            }
            else
            {

                return BadRequest("Cargo inválido.");
            }
            _context.TabelaFuncionario.Add(novoFuncionario);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");

        }
        // Método para excluir

        public async Task<IActionResult> Deletar(int id)
        {
            //variavel que vai armazenar o registo de funcionário encontrado pelo id.
            //Find(id) --> busca o registro pelo id
            var funcionario = await _context.TabelaFuncionario.FindAsync(id);
            if (funcionario == null) return NotFound();
            //remove() --> removo o registro do banco.
            _context.TabelaFuncionario.Remove(funcionario);
            //salva as alterações
            await _context.SaveChangesAsync();
            // Retorna para a Action: Index --> Mostra a lista atualizada de funcionários.
            return RedirectToAction("Index");
        }
    }

}



/*




vem por padrão ao criar o controller 

    [Route("[controller]")]
    public class FuncionarioController : Controller
    {
        private readonly ILogger<FuncionarioController> _logger;

        public FuncionarioController(ILogger<FuncionarioController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View("Error!");
        }
    }
    */
