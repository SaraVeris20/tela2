using System.Collections.ObjectModel;
using System.Text.Json;
using tela2.Models;

namespace tela2.Services
{
    public class UsuarioService
    {
        private const string USUARIOS_KEY = "usuarios_list";
        private static UsuarioService? _instance;
        private ObservableCollection<Usuario> _usuarios;

        public static UsuarioService Instance
        {
            get
            {
                _instance ??= new UsuarioService();
                return _instance;
            }
        }

        private UsuarioService()
        {
            _usuarios = new ObservableCollection<Usuario>();
            CarregarUsuarios();
        }

        public ObservableCollection<Usuario> ObterTodos()
        {
            return _usuarios;
        }

        public async Task<bool> AdicionarUsuario(Usuario usuario)
        {
            try
            {
                _usuarios.Add(usuario);
                await SalvarUsuarios();
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erro ao adicionar usuário: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> AtualizarUsuario(Usuario usuario)
        {
            try
            {
                var usuarioExistente = _usuarios.FirstOrDefault(u => u.Id == usuario.Id);
                if (usuarioExistente != null)
                {
                    usuarioExistente.NomeCompleto = usuario.NomeCompleto;
                    usuarioExistente.Email = usuario.Email;
                    usuarioExistente.Cargo = usuario.Cargo;
                    await SalvarUsuarios();
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erro ao atualizar usuário: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> RemoverUsuario(string id)
        {
            try
            {
                var usuario = _usuarios.FirstOrDefault(u => u.Id == id);
                if (usuario != null)
                {
                    _usuarios.Remove(usuario);
                    await SalvarUsuarios();
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erro ao remover usuário: {ex.Message}");
                return false;
            }
        }

        public Usuario? ObterPorId(string id)
        {
            return _usuarios.FirstOrDefault(u => u.Id == id);
        }

        public List<Usuario> BuscarPorNome(string nome)
        {
            if (string.IsNullOrWhiteSpace(nome))
                return _usuarios.ToList();

            return _usuarios
                .Where(u => u.NomeCompleto.Contains(nome, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        private async Task SalvarUsuarios()
        {
            try
            {
                var json = JsonSerializer.Serialize(_usuarios.ToList());
                await SecureStorage.SetAsync(USUARIOS_KEY, json);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erro ao salvar usuários: {ex.Message}");
            }
        }

        private void CarregarUsuarios()
        {
            try
            {
                var json = SecureStorage.GetAsync(USUARIOS_KEY).Result;
                if (!string.IsNullOrEmpty(json))
                {
                    var usuarios = JsonSerializer.Deserialize<List<Usuario>>(json);
                    if (usuarios != null)
                    {
                        _usuarios.Clear();
                        foreach (var usuario in usuarios)
                        {
                            _usuarios.Add(usuario);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erro ao carregar usuários: {ex.Message}");
            }
        }

        public async Task LimparTodos()
        {
            _usuarios.Clear();
            await SalvarUsuarios();
        }
    }
}