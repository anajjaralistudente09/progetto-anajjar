using System;
using System.Linq;
using System.Windows.Forms;
using System.Collections.Generic;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        private RecipeManager _manager;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnAddPantry_Click(object sender, EventArgs e)
        {
            var text = txtPantryInput.Text.Trim();
            if (string.IsNullOrWhiteSpace(text))
                return;

            // normalize lower-case
            var item = text.ToLower();
            if (!lstPantry.Items.Contains(item))
            {
                lstPantry.Items.Add(item);
            }
            txtPantryInput.Clear();
            txtPantryInput.Focus();
        }

        private void btnRemovePantry_Click(object sender, EventArgs e)
        {
            var idx = lstPantry.SelectedIndex;
            if (idx >= 0)
            {
                lstPantry.Items.RemoveAt(idx);
            }
        }

        // Optional: allow Enter to add pantry item
        private void txtPantryInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnAddPantry_Click(sender, EventArgs.Empty);
            }
        }

        private void lstPantry_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                btnRemovePantry_Click(sender, EventArgs.Empty);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            _manager = new RecipeManager();
            lstRecipes.Items.Clear();
            foreach (var name in _manager.GetRecipeNames())
                lstRecipes.Items.Add(name);

            // Default pantry items in editable list
            lstPantry.Items.Clear();
            var defaults = new[] { "uova", "cioccolato", "mascarpone", "farina", "lievito" };
            lstPantry.Items.AddRange(defaults);
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            if (lstRecipes.SelectedItem == null)
            {
                MessageBox.Show("Seleziona un dolce dal menù.", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var name = lstRecipes.SelectedItem.ToString();
            var recipe = _manager.GetRecipeByName(name);
            var ingredients = _manager.ParseIngredients(recipe);

            var pantry = lstPantry.Items
                .Cast<object>()
                .Select(o => o.ToString().Trim().ToLower())
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .ToList();

            var shopping = _manager.BuildShoppingList(ingredients, pantry);

            txtRecipe.Text = recipe;

            txtShoppingList.Text = string.Join(Environment.NewLine, shopping);

            if (shopping.Count == 0)
                txtShoppingList.Text = "(Nessun ingrediente mancante)";
        }

        private void btnExportHtml_Click(object sender, EventArgs e)
        {
            if (lstRecipes.SelectedItem == null)
            {
                MessageBox.Show("Seleziona un dolce dal menù.", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "HTML Files|*.html|All Files|*.*";
                sfd.FileName = lstRecipes.SelectedItem.ToString() + ".html";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    var name = lstRecipes.SelectedItem.ToString();
                    var recipe = _manager.GetRecipeByName(name);
                    var ingredients = _manager.ParseIngredients(recipe);
                    var pantry = lstPantry.Items
                        .Cast<object>()
                        .Select(o => o.ToString().Trim().ToLower())
                        .Where(s => !string.IsNullOrWhiteSpace(s))
                        .ToList();
                    var shopping = _manager.BuildShoppingList(ingredients, pantry);
                    try
                    {
                        _manager.ExportToHtml(name, recipe, ingredients, pantry, shopping, sfd.FileName);
                        MessageBox.Show("File HTML salvato: " + sfd.FileName, "Esportazione completata", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Errore durante il salvataggio: " + ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}
