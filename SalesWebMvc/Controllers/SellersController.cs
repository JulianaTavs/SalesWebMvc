using Microsoft.AspNetCore.Mvc;
using SalesWebMvc.Models;
using SalesWebMvc.Models.ViewModels;
using SalesWebMvc.Services;
using SalesWebMvc.Services.Exceptions;
using System.Diagnostics;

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
        public async Task<IActionResult> Index()
        {
            // Chama o serviço para obter a lista de todos os vendedores
            var list = await _sellerService.FindAllAsync();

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

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return RedirectToAction(nameof(Error), new { message = "Id not provided" });
            }

            var obj = await _sellerService.FindByIdAsync(id.Value);
            if (obj == null)
            {
                return RedirectToAction(nameof(Error), new { message = "Id not found" });
            }
            return View(obj);
        }

        // POST: /Sellers/Create (Receber a submissão do formulário e salvar)
        [HttpPost]
        [ValidateAntiForgeryToken] // Proteção CSRF obrigatória
        public async Task<IActionResult> Create(Seller seller)
        {
            if (!ModelState.IsValid)
            {
                var departments = await _departmentService.FindAllAsync();
                var viewModel = new SellerFormViewModel { Seller = seller, Departments = departments };
                return View(viewModel);
            }
            // O objeto 'seller' virá preenchido pelo ASP.NET Core, 
            // incluindo o 'DepartmentId' selecionado no dropdown da View.

            // 1. Inserir o novo vendedor usando o SellerService
            await _sellerService.InsertAsync(seller);

            // 2. Redireciona de volta para a action 'Index', 
            // exibindo a lista atualizada de vendedores.
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                // 1. Tenta remover o vendedor
                await _sellerService.RemoveAsync(id);
                // 2. Se for bem-sucedido, redireciona
                return RedirectToAction(nameof(Index));

            }
            catch (IntegrityException e)
            {
                // 3. Se ocorrer a exceção personalizada, redireciona para uma View de Erro
                //    (ou para uma página que mostre a mensagem 'Não é possível remover...')

                // **OPÇÃO A (Recomendada): Redirecionar para uma View de Erro customizada**
                TempData["ErrorMessage"] = e.Message; // Armazena a mensagem para ser exibida na próxima requisição
                return RedirectToAction(nameof(Error)); // Redireciona para um método Error no Controller

            }
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return RedirectToAction(nameof(Error), new { message = "Id not provided" });
            }

            var obj = await _sellerService.FindByIdAsync(id.Value);
            if (obj == null)
            { 
                return RedirectToAction(nameof(Error), new { message = "Id not found" });
            }
            return View(obj);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return RedirectToAction(nameof(Error), new { message = "Id not provided" });
            }
            var obj = await _sellerService.FindByIdAsync(id.Value);
            if (obj == null)
            {
                return RedirectToAction(nameof(Error), new { message = "Id not found" });
            }

            List<Department> departments = await _departmentService.FindAllAsync();
            SellerFormViewModel viewModel = new SellerFormViewModel { Seller = obj, Departments = departments };
            return View(viewModel);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Seller seller)
        {
            if (!ModelState.IsValid)
            {
                var departments =  await _departmentService.FindAllAsync();
                var viewModel = new SellerFormViewModel { Seller = seller, Departments = departments };
                return View(viewModel);
            }

            if (id != seller.Id)
            {
                return RedirectToAction(nameof(Error), new { message = "Id mismatch" });
            }
            try
            {
                //  Tenta atualizar o vendedor
                await _sellerService.UpdateAsync(seller);
                //  Se for bem-sucedido, redireciona
                return RedirectToAction(nameof(Index));

            }
            catch (NotFoundException e) // ⬅️ TRATANDO EXCEÇÃO 1: ID não encontrado
            {
                TempData["ErrorMessage"] = e.Message;
                return RedirectToAction(nameof(Error), new { message = e.Message });
            }
            catch (DbConcurrencyException e) // ⬅️ TRATANDO EXCEÇÃO 2: Concorrência
            {
                TempData["ErrorMessage"] = "Erro de Concorrência: Os dados foram alterados por outro usuário. Tente novamente.";
                return RedirectToAction(nameof(Error));
            }
        }

        public IActionResult Error(string message)
        {
            var viewModel = new ErrorViewModel
            {
                Message = message,
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            };
            return View(viewModel);
        }

    }
}
