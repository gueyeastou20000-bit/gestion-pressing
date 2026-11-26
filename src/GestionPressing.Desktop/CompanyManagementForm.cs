using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using GestionPressing.Core.Entities;

namespace GestionPressing.Desktop;

public class CompanyManagementForm : Form
{
    private readonly BindingList<Company> companies =
        new(CompanyStore.Load());

    public CompanyManagementForm()
    {
        Text = "Gestion des entreprises";
        Size = new Size(900, 600);
        StartPosition = FormStartPosition.CenterParent;

        var title = new Label
        {
            Text = "GESTION DES ENTREPRISES",
            Font = new Font("Segoe UI", 20, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(25, 20)
        };

        var addButton = new Button
        {
            Text = "Ajouter une entreprise",
            Location = new Point(25, 80),
            Size = new Size(200, 40)
        };

        var grid = new DataGridView
        {
            Location = new Point(25, 140),
            Size = new Size(820, 380),
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom |
                     AnchorStyles.Left | AnchorStyles.Right,
            DataSource = companies,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        };

        addButton.Click += AddCompany;

        Controls.Add(title);
        Controls.Add(addButton);
        Controls.Add(grid);
    }

    private void AddCompany(object? sender, EventArgs e)
    {
        using var dialog = new Form
        {
            Text = "Ajouter une entreprise",
            Size = new Size(430, 330),
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog
        };

        var name = new TextBox { Location = new Point(25, 45), Width = 350 };
        var code = new TextBox { Location = new Point(25, 115), Width = 350 };

        var type = new ComboBox
        {
            Location = new Point(25, 185),
            Width = 350,
            DropDownStyle = ComboBoxStyle.DropDownList
        };

        type.Items.AddRange(new object[]
        {
            "Pressing", "Boutique", "Restaurant",
            "Salon de coiffure", "Autre"
        });
        type.SelectedIndex = 0;

        dialog.Controls.AddRange(new Control[]
        {
            new Label { Text = "Nom de l'entreprise", Location = new Point(25, 20), AutoSize = true },
            name,
            new Label { Text = "Code", Location = new Point(25, 90), AutoSize = true },
            code,
            new Label { Text = "Type d'activité", Location = new Point(25, 160), AutoSize = true },
            type
        });

        var save = new Button
        {
            Text = "Enregistrer",
            Location = new Point(25, 230),
            Size = new Size(150, 35),
            DialogResult = DialogResult.OK
        };

        dialog.Controls.Add(save);
        dialog.AcceptButton = save;

        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        string companyName = name.Text.Trim();
        string companyCode = code.Text.Trim().ToUpperInvariant();

        if (string.IsNullOrWhiteSpace(companyName) ||
            string.IsNullOrWhiteSpace(companyCode))
        {
            MessageBox.Show("Le nom et le code sont obligatoires.");
            return;
        }

        if (companies.Any(c => c.CompanyCode == companyCode))
        {
            MessageBox.Show("Ce code existe déjà.");
            return;
        }

        companies.Add(new Company
        {
            Id = companies.Count == 0 ? 1 : companies.Max(c => c.Id) + 1,
            Name = companyName,
            CompanyCode = companyCode,
            BusinessType = type.SelectedItem?.ToString() ?? "Autre",
            IsActive = true
        });

        CompanyStore.Save(companies);
    }
}
