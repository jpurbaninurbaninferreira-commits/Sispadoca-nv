using System.Data;
using Microsoft.Data.Sqlite;

namespace SisPadoca.Model
{
    // Cuida do banco de dados SQLite (um arquivo sispadoca.db ao lado do programa)
    public class Conexao
    {
        private static readonly string _connectionString =
            "Data Source=" + Path.Combine(AppContext.BaseDirectory, "sispadoca.db");

        // Na primeira vez cria a tabela de clientes
        static Conexao()
        {
            using var conn = new SqliteConnection(_connectionString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText =
                "CREATE TABLE IF NOT EXISTS clientes (" +
                " cpf TEXT PRIMARY KEY, nome TEXT NOT NULL, sexo TEXT, data_nasc TEXT," +
                " celular TEXT NOT NULL, email TEXT NOT NULL, cep TEXT NOT NULL," +
                " cidade TEXT, estado TEXT)";
            cmd.ExecuteNonQuery();
        }

        public SqliteConnection CriarConexao() => new SqliteConnection(_connectionString);

        // Testa se a conexão funciona
        public bool Testar(out string? erro)
        {
            try
            {
                using var conn = CriarConexao();
                conn.Open();
                erro = null;
                return true;
            }
            catch (SqliteException ex)
            {
                erro = ex.Message;
                return false;
            }
        }

        // SELECT -> DataTable
        public DataTable Consultar(string sql, params SqliteParameter[] parametros)
        {
            using var conn = CriarConexao();
            using var cmd = new SqliteCommand(sql, conn);
            cmd.Parameters.AddRange(parametros);
            conn.Open();
            var dt = new DataTable();
            dt.Load(cmd.ExecuteReader());
            return dt;
        }

        // INSERT / UPDATE / DELETE -> retorna linhas afetadas
        public int Executar(string sql, params SqliteParameter[] parametros)
        {
            using var conn = CriarConexao();
            using var cmd = new SqliteCommand(sql, conn);
            cmd.Parameters.AddRange(parametros);
            conn.Open();
            return cmd.ExecuteNonQuery();
        }
    }
}
