using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace WinFormsApp1
{
    public class RecipeManager
    {
        private List<string> _recipes;

        public RecipeManager()
        {
            _recipes = new List<string>
            {
                "Torta Al Cioccolato e Panna. Ingredienti: cioccolato, zucchero, uova, farina, lievito, panna. Preparazione: sciogliere il cioccolato, unire gli ingredienti, cuocere.",
                "Tiramisù. Ingredienti: zucchero, uova, biscotti, mascarpone, caffè. Preparazione: unire le uova con lo zucchero, aggiungere il mascarpone, inzuppare i biscotti nel caffè e comporre.",
                "Bavarese alle Fragole. Ingredienti: fragole, zucchero, panna, gelatina, latte. Preparazione: frullare le fragole, montare la panna, unire con gelatina.",
                "Crostata di Marmellata. Ingredienti: farina, zucchero, burro, uova, marmellata. Preparazione: preparare la pasta frolla, stendere, farcire e cuocere.",
                "Profiteroles. Ingredienti: farina, acqua, burro, uova, crema, cioccolato. Preparazione: preparare la pasta choux, farcire con crema e glassare.",
                "Cheesecake. Ingredienti: formaggio cremoso, zucchero, biscotti, burro, panna. Preparazione: preparare la base di biscotti, unire il formaggio, raffreddare.",
                "Pan di Spagna. Ingredienti: uova, zucchero, farina, lievito. Preparazione: montare le uova con lo zucchero, incorporare la farina.",
                "Millefoglie. Ingredienti: pasta sfoglia, crema, zucchero. Preparazione: cuocere la sfoglia, assemblare con crema.",
                "Cannoli Siciliani. Ingredienti: ricotta, zucchero, cannoli, cioccolato. Preparazione: preparare la crema di ricotta e riempire i cannoli.",
                "Semifreddo al Limone. Ingredienti: limone, zucchero, panna, uova. Preparazione: preparare la crema al limone e congelare.",
            };
        }

        public IEnumerable<string> GetRecipeNames()
        {
            foreach (var r in _recipes)
            {
                var name = r.Split(new[] { '.' }, 2)[0].Trim();
                yield return name;
            }
        }

        public string GetRecipeByName(string name)
        {
            return _recipes.FirstOrDefault(r => r.StartsWith(name + ".", StringComparison.OrdinalIgnoreCase)) ?? string.Empty;
        }

        public List<string> ParseIngredients(string recipe)
        {
            var result = new List<string>();
            if (string.IsNullOrWhiteSpace(recipe))
                return result;

            var parts = recipe.Split(new[] { "Ingredienti:", "Preparazione:" }, StringSplitOptions.None);
            if (parts.Length < 2)
                return result;

            var ingPart = parts[1];
            var prepIndex = ingPart.IndexOf("Preparazione:", StringComparison.OrdinalIgnoreCase);
            if (prepIndex >= 0)
                ingPart = ingPart.Substring(0, prepIndex);

            ingPart = ingPart.Trim().TrimEnd('.', ':');

            var items = ingPart.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var it in items)
            {
                var s = it.Trim().ToLower();
                if (!string.IsNullOrEmpty(s))
                    result.Add(s);
            }

            return result;
        }

        public List<string> BuildShoppingList(List<string> ingredients, List<string> pantry)
        {
            var shopping = new List<string>();
            var pantrySet = new HashSet<string>(pantry.Select(p => p.Trim().ToLower()));
            foreach (var ing in ingredients)
            {
                if (!pantrySet.Contains(ing.ToLower()))
                    shopping.Add(ing);
            }
            return shopping;
        }

        public void ExportToHtml(string name, string recipe, List<string> ingredients, List<string> pantry, List<string> shopping, string path)
        {
            var pantrySet = new HashSet<string>(pantry.Select(p => p.Trim().ToLower()));
            var timestamp = DateTime.Now.ToString("g");

            using (var sw = new StreamWriter(path))
            {
                sw.WriteLine("<!DOCTYPE html>");
                sw.WriteLine("<html lang=\"it\"><head><meta charset=\"utf-8\"><meta name=\"viewport\" content=\"width=device-width,initial-scale=1\">\n<style>");
                sw.WriteLine("body{font-family:Segoe UI, Tahoma, Arial; margin:20px; background:#f7f7f9; color:#222}");
                sw.WriteLine(".card{background:#fff;border-radius:8px;box-shadow:0 2px 6px rgba(0,0,0,.08);padding:18px;max-width:900px;margin:auto}");
                sw.WriteLine("h1{margin-top:0;color:#333}");
                sw.WriteLine("header .meta{color:#666;font-size:0.9rem}");
                sw.WriteLine("section{margin-top:16px}");
                sw.WriteLine("ul{padding-left:1.2rem}");
                sw.WriteLine("li.present{color:green}");
                sw.WriteLine("li.missing{color:#b22222;font-weight:600}");
                sw.WriteLine(".cols{display:flex;gap:20px;flex-wrap:wrap}");
                sw.WriteLine(".col{flex:1;min-width:200px}");
                sw.WriteLine(".badge{display:inline-block;background:#e9ecef;color:#333;padding:3px 8px;border-radius:999px;font-size:.8rem;margin-right:6px}");
                sw.WriteLine("</style>");
                sw.WriteLine("<title>" + System.Net.WebUtility.HtmlEncode(name) + " - Pasticceria</title></head>");
                sw.WriteLine("<body>");
                sw.WriteLine("<div class=\"card\">");
                sw.WriteLine("<header>");
                sw.WriteLine("<h1>" + System.Net.WebUtility.HtmlEncode(name) + "</h1>");
                sw.WriteLine("<div class=\"meta\"><span class=\"badge\">Generato: " + System.Net.WebUtility.HtmlEncode(timestamp) + "</span></div>");
                sw.WriteLine("</header>");

                sw.WriteLine("<section>");
                sw.WriteLine("<h2>Ricetta</h2>");
                sw.WriteLine("<p>" + System.Net.WebUtility.HtmlEncode(recipe) + "</p>");
                sw.WriteLine("</section>");

                sw.WriteLine("<section class=\"cols\">");
                sw.WriteLine("<div class=\"col\">");
                sw.WriteLine("<h3>Ingredienti</h3>");
                sw.WriteLine("<ul>");
                foreach (var ing in ingredients)
                {
                    var safe = System.Net.WebUtility.HtmlEncode(ing);
                    var cls = pantrySet.Contains(ing.ToLower()) ? "present" : "missing";
                    var note = pantrySet.Contains(ing.ToLower()) ? " (presente)" : "";
                    sw.WriteLine($"<li class=\"{cls}\">{safe}{System.Net.WebUtility.HtmlEncode(note)}</li>");
                }
                sw.WriteLine("</ul>");
                sw.WriteLine("</div>");

                sw.WriteLine("<div class=\"col\">");
                sw.WriteLine("<h3>Dispensa</h3>");
                sw.WriteLine("<ul>");
                if (pantry.Count == 0)
                    sw.WriteLine("<li><em>(vuota)</em></li>");
                else
                {
                    foreach (var p in pantry)
                        sw.WriteLine("<li>" + System.Net.WebUtility.HtmlEncode(p) + "</li>");
                }
                sw.WriteLine("</ul>");
                sw.WriteLine("</div>");
                sw.WriteLine("</section>");

                sw.WriteLine("<section>");
                sw.WriteLine("<h3>Lista della spesa</h3>");
                if (shopping.Count == 0)
                {
                    sw.WriteLine("<p><strong>Tutto presente in dispensa.</strong></p>");
                }
                else
                {
                    sw.WriteLine("<ul>");
                    foreach (var s in shopping)
                        sw.WriteLine("<li class=\"missing\">" + System.Net.WebUtility.HtmlEncode(s) + "</li>");
                    sw.WriteLine("</ul>");
                }
                sw.WriteLine("</section>");

                sw.WriteLine("</div>");
                sw.WriteLine("</body></html>");
            }
        }
    }
}
