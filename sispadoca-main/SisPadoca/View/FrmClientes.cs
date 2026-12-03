using SisPadoca.Controller;
using SisPadoca.Model;
using System.Data;
using System.Text.Json;

namespace SisPadoca.View
{
    public partial class FrmClientes : Form
    {
        private readonly ClienteController _controller = new ClienteController();
        private static readonly HttpClient _http = new HttpClient();
        private static readonly JsonSerializerOptions _json =
            new() { PropertyNameCaseInsensitive = true };

        // Se a internet cair, usa esta lista de UFs
        private static readonly string[] _ufs = { "AC","AL","AM","AP","BA","CE","DF","ES","GO",
            "MA","MG","MS","MT","PA","PB","PE","PI","PR","RJ","RN","RO","RR","RS","SC","SE","SP","TO" };

        public FrmClientes()
        {
            InitializeComponent();
            CmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            CmbEstado.SelectedIndexChanged += CmbEstado_SelectedIndexChanged;
            // Pega só os números dos campos com máscara
            MtbCPF.TextMaskFormat = MaskFormat.ExcludePromptAndLiterals;
            MtbCEP.TextMaskFormat = MaskFormat.ExcludePromptAndLiterals;
            MtbCelular.TextMaskFormat = MaskFormat.ExcludePromptAndLiterals;
        }

        private async void FrmClientes_LoadAsync(object sender, EventArgs e)
        {
            if (!new Conexao().Testar(out string? erro))
                MessageBox.Show("Falha na conexão:\n" + erro, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);

            ModoNovo();
            await CarregarEstadosAsync();
        }

        private async Task CarregarEstadosAsync()
        {
            try
            {
                var json = await _http.GetStringAsync(
                    "https://servicodados.ibge.gov.br/api/v1/localidades/estados?orderBy=nome");
                var estados = JsonSerializer.Deserialize<List<Estado>>(json, _json)!;
                CmbEstado.DataSource = estados.Select(x => x.Sigla).OrderBy(x => x).ToList();
            }
            catch
            {
                CmbEstado.DataSource = _ufs.ToList(); // sem internet
            }
            CmbEstado.SelectedIndex = -1;
        }

        private async void CmbEstado_SelectedIndexChanged(object? sender, EventArgs e)
        {
            await CarregarCidadesAsync();
        }

        private async Task CarregarCidadesAsync()
        {
            if (CmbEstado.SelectedItem is not string uf) return;
            try
            {
                var json = await _http.GetStringAsync(
                    $"https://servicodados.ibge.gov.br/api/v1/localidades/estados/{uf}/municipios?orderBy=nome");
                var cidades = JsonSerializer.Deserialize<List<Municipio>>(json, _json)!;
                CmbCidades.DataSource = cidades.Select(x => x.Nome).ToList();
                CmbCidades.SelectedIndex = -1;
            }
            catch
            {
                CmbCidades.DataSource = null; // sem internet: digita a cidade
            }
        }

        // Monta o objeto Cliente com o que está na tela
        private Cliente LerTela() => new Cliente
        {
            CPF = MtbCPF.Text.Trim(),
            Nome = TxbNome.Text.Trim(),
            Sexo = CmbSexo.Text.Trim(),
            Data_Nasc = DtpDataNasc.Value.Date,
            Celular = MtbCelular.Text.Trim(),
            Email = TxbEmail.Text.Trim(),
            Cep = MtbCEP.Text.Trim(),
            Cidade = CmbCidades.Text.Trim(),
            Estado = CmbEstado.Text.Trim()
        };

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            string? erro = _controller.Salvar(LerTela());
            if (Avisou(erro)) return;
            MessageBox.Show("Cliente cadastrado com sucesso!", "Confirmação");
            ModoNovo();
        }

        private void BtnEditar_Click(object sender, EventArgs e)
        {
            string? erro = _controller.Editar(LerTela());
            if (Avisou(erro)) return;
            MessageBox.Show("Cliente alterado com sucesso!", "Confirmação");
            ModoNovo();
        }

        private void BtnExcluir_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show($"Excluir o cliente {TxbNome.Text}?", "Confirmação",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            string? erro = _controller.Excluir(MtbCPF.Text);
            if (Avisou(erro)) return;
            MessageBox.Show("Cliente excluído!", "Confirmação");
            ModoNovo();
        }

        private void BtnNovo_Click(object sender, EventArgs e) => ModoNovo();

        // Abre a lista; com duplo clique num cliente ele volta para cá
        private async void BtnListar_Click(object sender, EventArgs e)
        {
            using var lista = new RltClientes(selecionar: true);
            if (lista.ShowDialog() != DialogResult.OK || lista.Selecionado == null) return;

            DataRow r = lista.Selecionado;
            MtbCPF.Text = r["cpf"].ToString();
            TxbNome.Text = r["nome"].ToString();
            CmbSexo.Text = r["sexo"].ToString();
            if (DateTime.TryParse(r["data_nasc"].ToString(), out var nasc)) DtpDataNasc.Value = nasc;
            MtbCelular.Text = r["celular"].ToString();
            TxbEmail.Text = r["email"].ToString();
            MtbCEP.Text = r["cep"].ToString();
            CmbEstado.SelectedItem = r["estado"].ToString();
            await CarregarCidadesAsync();
            CmbCidades.Text = r["cidade"].ToString();

            // Modo edição: o CPF é a chave, não pode mudar
            MtbCPF.Enabled = false;
            BtnSalvar.Enabled = false;
            BtnEditar.Enabled = true;
            BtnExcluir.Enabled = true;
        }

        private void BtnFechar_Click(object sender, EventArgs e) => Close();

        private void btnBuscar_Click(object sender, EventArgs e) { }

        private static bool Avisou(string? erro)
        {
            if (erro == null) return false;
            MessageBox.Show(erro, "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return true;
        }

        // Limpa a tela e deixa pronta para um cliente novo
        private void ModoNovo()
        {
            LimparCampos(this);
            MtbCPF.Enabled = true;
            BtnSalvar.Enabled = true;
            BtnEditar.Enabled = false;
            BtnExcluir.Enabled = false;
            MtbCPF.Focus();
        }

        private void LimparCampos(Control container)
        {
            foreach (Control c in container.Controls)
            {
                switch (c)
                {
                    case TextBox txt: txt.Clear(); break;
                    case MaskedTextBox msk: msk.Clear(); break;
                    case ComboBox cmb when cmb != CmbEstado: cmb.SelectedIndex = -1; cmb.Text = ""; break;
                    case ComboBox cmb: cmb.SelectedIndex = -1; break;
                    case DateTimePicker dtp: dtp.Value = DateTime.Today; break;
                }
                if (c.HasChildren) LimparCampos(c);
            }
        }
    }
}
