using Microsoft.AspNetCore.Mvc;
using SalesWebMvc.Models;
using SalesWebMvc.Models.ViewModels;
using SalesWebMvc.Services;

namespace SalesWebMvc.Controllers
{
    // O Controller é a ponte entre a requisição HTTP (URL) e a lógica de negócio (Services).

    public class SellersController : Controller
    {
        private readonly SellerService _sellerService; // O sistema DI vai preencher este campo
        private readonly DepartmentService _departmentService; // Novo Serviço injetado

        // Construtor: Injeção de dependência. O ASP.NET Core agora fornecerá 
        // instâncias de SellerService e DepartmentService.
        public SellersController(SellerService sellerService, DepartmentService departmentService)
        {
            _sellerService = sellerService;
            _departmentService = departmentService; // Armazena a instância do novo serviço
        }

        // Agora você pode usar _sellerService em qualquer método de ação!
        // Action para exibir a lista de vendedores (rota padrão: /Sellers)
        public IActionResult Index()
        {
            // Chama o serviço para obter a lista de todos os vendedores
            var list = _sellerService.FindAll();

            // Retorna a View 'Index', passando a lista de vendedores como modelo
            return View(list);
        }

        // GET: /Sellers/Create (Exibir o formulário de cadastro)
        // Essa action é assíncrona porque a busca no banco de dados (FindAllAsync) é assíncrona.
        public async Task<IActionResult> Create()
        {
            // 1. Buscar todos os departamentos de forma assíncrona
            var departments = await _departmentService.FindAllAsync();

            // 2. Criar um ViewModel que contém a lista de departamentos
            var viewModel = new SellerFormViewModel { Departments = departments };

            // 3. Retornar a View 'Create', passando o ViewModel.
            // A View usará esse ViewModel para montar o dropdown de seleção de departamento.
            return View(viewModel);
        }

        public IActionResult Delete(int? id)
        {
            if (id == null)
            {
                return View("Error");
            }

            var obj = _sellerService.FindById(id.Value);
            if (obj == null)
            { return View("Error"); }
            return View(obj);
        }

        // POST: /Sellers/Create (Receber a submissão do formulário e salvar)
        [HttpPost]
        [ValidateAntiForgeryToken] // Proteção CSRF obrigatória
        public IActionResult Create(Seller seller)
        {
            // O objeto 'seller' virá preenchido pelo ASP.NET Core, 
            // incluindo o 'DepartmentId' selecionado no dropdown da View.

            // 1. Inserir o novo vendedor usando o SellerService
            _sellerService.Insert(seller);

            // 2. Redireciona de volta para a action 'Index', 
            // exibindo a lista atualizada de vendedores.
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            _sellerService.Remove(id);
            return RedirectToAction(nameof(Index));

        }

        public IActionResult Details(int? id)
        {
            if (id == null)
            {
                return View("Error");
            }

            var obj = _sellerService.FindById(id.Value);
            if (obj == null)
            { return View("Error"); }
            return View(obj);
        }

    }
}
