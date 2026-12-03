using System.Data;
using SisPadoca.Controller;
using SisPadoca.Model;

namespace SisPadoca.View
{
    public partial class RltClientes : Form
    {
        private readonly ClienteController _controller = new ClienteController();
        private readonly bool _selecionar;

        // Cliente escolhido com duplo clique (usado pela tela de cadastro)
        public DataRow? Selecionado { get; private set; }

        public RltClientes() : this(false) { }

        public RltClientes(bool selecionar)
        {
            InitializeComponent();
            _selecionar = selecionar;
            dgvClientes.ReadOnly = true;
            dgvClientes.AllowUserToAddRows = false;
            dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvClientes.CellDoubleClick += DgvClientes_CellDoubleClick;
            BtnBuscar.Click += (s, e) => CarregarGrid();
            TxbBusca.TextChanged += (s, e) => CarregarGrid(); // busca enquanto digita
        }

        private void RltClientes_Load(object sender, EventArgs e)
        {
            if (!new Conexao().Testar(out string? erro))
                MessageBox.Show("Falha na conexão:\n" + erro, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            CarregarGrid();
        }

        private void CarregarGrid()
        {
            DataTable dt = string.IsNullOrWhiteSpace(TxbBusca.Text)
                ? _controller.Listar()
                : _controller.Buscar(TxbBusca.Text.Trim());
            dgvClientes.DataSource = dt;
            Text = $"Relatório de Clientes - {dt.Rows.Count} cliente(s)"
                 + (_selecionar ? "  |  duplo clique para editar/excluir" : "");
        }

        private void DgvClientes_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (!_selecionar || e.RowIndex < 0) return;
            Selecionado = ((DataRowView)dgvClientes.Rows[e.RowIndex].DataBoundItem).Row;
            DialogResult = DialogResult.OK;
        }

        private void BtnFechar_Click(object sender, EventArgs e) => Close();
    }
}
