using SistemaHelpdesk.Dados;

namespace SistemaHelpdesk.Formularios
{
    public partial class FrmPrincipal : Form
    {
        public FrmPrincipal()
        {
            InitializeComponent();
        }

        private void btnTestarLigacao_Click(object? sender, EventArgs e)
        {
            try
            {
                using var conexao = ConexaoBD.Abrir();
                MessageBox.Show(
                    "Ligado à base de dados!",
                    "Ligação MySQL",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Não foi possível ligar à base de dados.{Environment.NewLine}{Environment.NewLine}{ex.Message}",
                    "Erro de ligação",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
