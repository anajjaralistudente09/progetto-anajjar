using System;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public class PantryForm : Form
    {
        private TextBox txtPantry;
        private Button btnOk;
        private Button btnCancel;

        public string PantryText { get; private set; } = string.Empty;

        public PantryForm(string initial)
        {
            this.Text = "Gestisci Dispensa";
            this.ClientSize = new System.Drawing.Size(400, 220);

            txtPantry = new TextBox { Multiline = true, Location = new System.Drawing.Point(12, 12), Size = new System.Drawing.Size(376, 150), Text = initial };
            btnOk = new Button { Text = "OK", Location = new System.Drawing.Point(232, 170), Size = new System.Drawing.Size(75, 30), DialogResult = DialogResult.OK };
            btnCancel = new Button { Text = "Annulla", Location = new System.Drawing.Point(313, 170), Size = new System.Drawing.Size(75, 30), DialogResult = DialogResult.Cancel };

            btnOk.Click += BtnOk_Click;
            btnCancel.Click += (s, e) => this.Close();

            this.Controls.Add(txtPantry);
            this.Controls.Add(btnOk);
            this.Controls.Add(btnCancel);
        }

        private void BtnOk_Click(object? sender, EventArgs e)
        {
            PantryText = txtPantry.Text;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
