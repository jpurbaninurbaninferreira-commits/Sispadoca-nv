using System.Data;
using Microsoft.Data.Sqlite;

namespace SisPadoca.Model
{
    // DAO = só conversa com o banco (Model do MVC)
    public class ClienteDAO
    {
        private readonly Conexao _db = new Conexao();

        private static SqliteParameter[] Parametros(Cliente c) => new[]
        {
            new SqliteParameter("@cpf", c.CPF),
            new SqliteParameter("@nome", c.Nome),
            new SqliteParameter("@sexo", c.Sexo),
            new SqliteParameter("@data_nasc", c.Data_Nasc.ToString("yyyy-MM-dd")),
            new SqliteParameter("@celular", c.Celular),
            new SqliteParameter("@email", c.Email),
            new SqliteParameter("@cep", c.Cep),
            new SqliteParameter("@cidade", c.Cidade),
            new SqliteParameter("@estado", c.Estado)
        };

        public int Inserir(Cliente c)
        {
            return _db.Executar(
                "INSERT INTO clientes (cpf, nome, sexo, data_nasc, celular, email, cep, cidade, estado)" +
                " VALUES (@cpf, @nome, @sexo, @data_nasc, @celular, @email, @cep, @cidade, @estado)",
                Parametros(c));
        }

        public int Atualizar(Cliente c)
        {
            return _db.Executar(
                "UPDATE clientes SET nome=@nome, sexo=@sexo, data_nasc=@data_nasc, celular=@celular," +
                " email=@email, cep=@cep, cidade=@cidade, estado=@estado WHERE cpf=@cpf",
                Parametros(c));
        }

        public int Excluir(string cpf)
        {
            return _db.Executar("DELETE FROM clientes WHERE cpf=@cpf",
                new SqliteParameter("@cpf", cpf));
        }

        public DataTable ListarTodos()
        {
            return _db.Consultar("SELECT * FROM clientes ORDER BY nome");
        }

        public DataTable AniversariantesDeHoje()
        {
            return _db.Consultar("SELECT nome FROM clientes WHERE " +
                "strftime('%m-%d', data_nasc) = strftime('%m-%d', 'now', 'localtime')");
        }

        public DataTable BuscarPorNome(string nome)
        {
            return _db.Consultar("SELECT * FROM clientes WHERE nome LIKE @nome ORDER BY nome",
                new SqliteParameter("@nome", "%" + nome + "%"));
        }
    }
}
