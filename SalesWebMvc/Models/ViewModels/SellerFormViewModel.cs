namespace SalesWebMvc.Models.ViewModels
{
    // Este ViewModel carrega os dados necessários para o formulário de Cadastro/Edição de Vendedor.
    public class SellerFormViewModel
    {
        // O Seller que será criado ou editado
        public Seller Seller { get; set; }

        // A lista de Departamentos para popular o dropdown no formulário
        public ICollection<Department> Departments { get; set; }
    }
}
