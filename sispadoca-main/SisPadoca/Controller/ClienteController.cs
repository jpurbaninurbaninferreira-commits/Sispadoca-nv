using System.Data;
using Microsoft.Data.Sqlite;
using SisPadoca.Model;

namespace SisPadoca.Controller
{
    // Controller: valida os dados da tela e chama o DAO
    public class ClienteController
    {
        private readonly ClienteDAO _dao = new ClienteDAO();

        // Retorna null se está tudo certo, ou a mensagem de erro
        private static string? Validar(Cliente c)
        {
            if (c.CPF.Length != 11) return "Informe um CPF válido (11 dígitos).";
            if (string.IsNullOrWhiteSpace(c.Nome)) return "Informe o nome do cliente!";
            if (c.Cep.Length != 8) return "Informe o CEP do cliente (8 dígitos)!";
            if (c.Celular.Length < 10) return "Informe o celular do cliente!";
            if (!c.Email.Contains('@')) return "Informe um e-mail válido!";
            if (c.Data_Nasc > DateTime.Today) return "A data de nascimento não pode ser no futuro!";
            return null;
        }

        public string? Salvar(Cliente c)
        {
            string? erro = Validar(c);
            if (erro != null) return erro;
            try
            {
                _dao.Inserir(c);
                return null;
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19) // CPF repetido
            {
                return "Já existe um cliente com este CPF.";
            }
            catch (Exception ex)
            {
                return "Erro ao salvar: " + ex.Message;
            }
        }

        public string? Editar(Cliente c)
        {
            string? erro = Validar(c);
            if (erro != null) return erro;
            try
            {
                return _dao.Atualizar(c) == 0 ? "Cliente não encontrado." : null;
            }
            catch (Exception ex)
            {
                return "Erro ao atualizar: " + ex.Message;
            }
        }

        public string? Excluir(string cpf)
        {
            try
            {
                return _dao.Excluir(cpf) == 0 ? "Cliente não encontrado." : null;
            }
            catch (Exception ex)
            {
                return "Erro ao excluir: " + ex.Message;
            }
        }

        public DataTable Listar() => _dao.ListarTodos();

        public DataTable Buscar(string nome) => _dao.BuscarPorNome(nome);

        // Nomes dos clientes que fazem aniversário hoje
        public List<string> AniversariantesDeHoje() =>
            _dao.AniversariantesDeHoje().AsEnumerable().Select(r => r["nome"].ToString()!).ToList();
    }
}
