namespace tela2.Models
{
    public class Usuario
    {
        public string Id { get; set; }
        public string NomeCompleto { get; set; }
        public string Email { get; set; }
        public string Cargo { get; set; }
        public DateTime DataCadastro { get; set; }

        public Usuario()
        {
            Id = Guid.NewGuid().ToString();
            DataCadastro = DateTime.Now;
        }

        // Para exibição em listas
        public string ResumoInfo => $"{NomeCompleto} - {Cargo}";
    }
}
