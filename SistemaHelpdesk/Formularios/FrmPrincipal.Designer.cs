namespace SistemaHelpdesk.Formularios
{
    partial class FrmPrincipal
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            btnTestarLigacao = new Button();
            SuspendLayout();
            btnTestarLigacao.Location = new Point(300, 190);
            btnTestarLigacao.Name = "btnTestarLigacao";
            btnTestarLigacao.Size = new Size(200, 35);
            btnTestarLigacao.TabIndex = 0;
            btnTestarLigacao.Text = "Testar ligação";
            btnTestarLigacao.UseVisualStyleBackColor = true;
            btnTestarLigacao.Click += btnTestarLigacao_Click;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnTestarLigacao);
            Name = "FrmPrincipal";
            Text = "Helpdesk da Escola Secundária Boa Nova";
            ResumeLayout(false);
        }

        private Button btnTestarLigacao;
    }
}
