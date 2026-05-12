namespace WinFormsApp1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        // UI controls
        private System.Windows.Forms.ListBox lstRecipes;
        private System.Windows.Forms.Label lblMenu;
        private System.Windows.Forms.ListBox lstPantry;
        private System.Windows.Forms.TextBox txtPantryInput;
        private System.Windows.Forms.Button btnAddPantry;
        private System.Windows.Forms.Button btnRemovePantry;
        private System.Windows.Forms.Label lblPantry;
        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.TextBox txtRecipe;
        private System.Windows.Forms.TextBox txtShoppingList;
        private System.Windows.Forms.Label lblShopping;
        private System.Windows.Forms.Button btnExportHtml;

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Text = "Pasticceria - Ciccio e Renata";

            // Controls
            this.lstRecipes = new System.Windows.Forms.ListBox();
            this.lblMenu = new System.Windows.Forms.Label();
            this.lstPantry = new System.Windows.Forms.ListBox();
            this.txtPantryInput = new System.Windows.Forms.TextBox();
            this.btnAddPantry = new System.Windows.Forms.Button();
            this.btnRemovePantry = new System.Windows.Forms.Button();
            this.lblPantry = new System.Windows.Forms.Label();
            this.btnGenerate = new System.Windows.Forms.Button();
            this.txtRecipe = new System.Windows.Forms.TextBox();
            this.txtShoppingList = new System.Windows.Forms.TextBox();
            this.lblShopping = new System.Windows.Forms.Label();
            this.btnExportHtml = new System.Windows.Forms.Button();

            // lstRecipes
            this.lstRecipes.Location = new System.Drawing.Point(12, 32);
            this.lstRecipes.Size = new System.Drawing.Size(260, 380);

            // lblMenu
            this.lblMenu.Location = new System.Drawing.Point(12, 9);
            this.lblMenu.Size = new System.Drawing.Size(200, 20);
            this.lblMenu.Text = "Menù - Scegli un dolce:";

            // lstPantry
            this.lstPantry.Location = new System.Drawing.Point(290, 32);
            this.lstPantry.Size = new System.Drawing.Size(180, 150);

            // txtPantryInput
            this.txtPantryInput.Location = new System.Drawing.Point(480, 32);
            this.txtPantryInput.Size = new System.Drawing.Size(120, 23);
            this.txtPantryInput.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtPantryInput_KeyDown);

            // btnAddPantry
            this.btnAddPantry.Location = new System.Drawing.Point(480, 60);
            this.btnAddPantry.Size = new System.Drawing.Size(120, 23);
            this.btnAddPantry.Text = "Aggiungi";
            this.btnAddPantry.Click += new System.EventHandler(this.btnAddPantry_Click);

            // btnRemovePantry
            this.btnRemovePantry.Location = new System.Drawing.Point(480, 90);
            this.btnRemovePantry.Size = new System.Drawing.Size(120, 23);
            this.btnRemovePantry.Text = "Rimuovi selezionato";
            this.btnRemovePantry.Click += new System.EventHandler(this.btnRemovePantry_Click);

            // lblPantry
            this.lblPantry.Location = new System.Drawing.Point(290, 9);
            this.lblPantry.Size = new System.Drawing.Size(200, 20);
            this.lblPantry.Text = "Dispensa (gestibile):";

            // txtRecipe
            this.txtRecipe.Location = new System.Drawing.Point(610, 32);
            this.txtRecipe.Size = new System.Drawing.Size(180, 150);
            this.txtRecipe.Multiline = true;
            this.txtRecipe.ReadOnly = true;
            this.txtRecipe.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;

            // btnGenerate
            this.btnGenerate.Location = new System.Drawing.Point(290, 200);
            this.btnGenerate.Size = new System.Drawing.Size(120, 30);
            this.btnGenerate.Text = "Genera lista";
            this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);

            // btnExportHtml
            this.btnExportHtml.Location = new System.Drawing.Point(410, 200);
            this.btnExportHtml.Size = new System.Drawing.Size(120, 30);
            this.btnExportHtml.Text = "Esporta HTML";
            this.btnExportHtml.Click += new System.EventHandler(this.btnExportHtml_Click);

            // lblShopping
            this.lblShopping.Location = new System.Drawing.Point(290, 240);
            this.lblShopping.Size = new System.Drawing.Size(200, 20);
            this.lblShopping.Text = "Lista della spesa:";

            // txtShoppingList
            this.txtShoppingList.Location = new System.Drawing.Point(290, 263);
            this.txtShoppingList.Size = new System.Drawing.Size(260, 149);
            this.txtShoppingList.Multiline = true;
            this.txtShoppingList.ReadOnly = true;
            this.txtShoppingList.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;

            // Form
            this.Controls.Add(this.lstRecipes);
            this.Controls.Add(this.lblMenu);
            this.Controls.Add(this.lblPantry);
            this.Controls.Add(this.lstPantry);
            this.Controls.Add(this.txtPantryInput);
            this.Controls.Add(this.btnAddPantry);
            this.Controls.Add(this.btnRemovePantry);
            this.Controls.Add(this.btnGenerate);
            this.Controls.Add(this.btnExportHtml);
            this.Controls.Add(this.txtRecipe);
            this.Controls.Add(this.lblShopping);
            this.Controls.Add(this.txtShoppingList);
            this.Load += new System.EventHandler(this.Form1_Load);
        }

        #endregion
    }
}
