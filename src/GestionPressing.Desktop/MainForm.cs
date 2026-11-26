using System.Drawing;
using System.Windows.Forms;

namespace GestionPressing.Desktop;

public class MainForm : Form
{
    public MainForm()
    {
        Text = "GestionPressing - Gestion d'entreprise";
        StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(1100, 700);
        MinimumSize = new Size(900, 600);

        var title = new Label
        {
            Text = "GESTION PRESSING",
            Font = new Font("Segoe UI", 22, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(30, 25)
        };

        var subtitle = new Label
        {
            Text = "Plateforme de gestion multi-entreprises",
            Font = new Font("Segoe UI", 11),
            AutoSize = true,
            Location = new Point(35, 75)
        };

        var menu = new FlowLayoutPanel
        {
            Location = new Point(30, 130),
            Size = new Size(1000, 450),
            AutoScroll = true
        };

        string[] modules =
        {
            "Entreprises",
            "Clients",
            "Produits et stock",
            "Ventes",
            "Finances",
            "Pressing",
            "Boutique",
            "Rapports"
        };

        foreach (string module in modules)
        {
            var button = new Button
            {
                Text = module,
                Size = new Size(220, 90),
                Margin = new Padding(10),
                Font = new Font("Segoe UI", 12)
            };

            button.Click += (_, _) =>
            {
                MessageBox.Show(
                    $"Le module {module} sera développé prochainement.",
                    "GestionPressing",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            };

            menu.Controls.Add(button);
        }

        Controls.Add(title);
        Controls.Add(subtitle);
        Controls.Add(menu);
    }
}
