using System.Drawing;
using System.Windows.Forms;
using GestionPressing.Core.Entities;

namespace GestionPressing.Desktop;

public class LoginForm : Form
{
    private readonly ComboBox companyBox = new();
    private readonly TextBox usernameBox = new();
    private readonly TextBox passwordBox = new();

    public AppUser? AuthenticatedUser { get; private set; }

    public LoginForm()
    {
        Text = "Connexion - GestionPressing";
        Size = new Size(520, 500);
        MinimumSize = new Size(520, 500);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        var title = new Label
        {
            Text = "GESTION PRESSING",
            Font = new Font("Segoe UI", 21, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(85, 25)
        };

        var subtitle = new Label
        {
            Text = "Connectez-vous à votre espace professionnel",
            AutoSize = true,
            Location = new Point(65, 70)
        };

        var companyLabel = new Label
        {
            Text = "Entreprise",
            Location = new Point(55, 115),
            AutoSize = true
        };

        companyBox.Location = new Point(55, 140);
        companyBox.Width = 390;
        companyBox.DropDownStyle = ComboBoxStyle.DropDownList;

        var usernameLabel = new Label
        {
            Text = "Nom d'utilisateur",
            Location = new Point(55, 190),
            AutoSize = true
        };

        usernameBox.Location = new Point(55, 215);
        usernameBox.Width = 390;

        var passwordLabel = new Label
        {
            Text = "Mot de passe",
            Location = new Point(55, 260),
            AutoSize = true
        };

        passwordBox.Location = new Point(55, 285);
        passwordBox.Width = 390;
        passwordBox.UseSystemPasswordChar = true;

        var loginButton = new Button
        {
            Text = "Se connecter",
            Location = new Point(55, 335),
            Size = new Size(185, 42)
        };

        var adminButton = new Button
        {
            Text = "Créer le premier administrateur",
            Location = new Point(250, 335),
            Size = new Size(195, 42)
        };

        var companyButton = new Button
        {
            Text = "Gérer les entreprises",
            Location = new Point(145, 395),
            Size = new Size(210, 35)
        };

        loginButton.Click += Login;
        adminButton.Click += CreateFirstAdmin;

        companyButton.Click += (_, _) =>
        {
            using var form = new CompanyManagementForm();
            form.ShowDialog(this);
            RefreshCompanies();
        };

        Controls.AddRange(new Control[]
        {
            title, subtitle,
            companyLabel, companyBox,
            usernameLabel, usernameBox,
            passwordLabel, passwordBox,
            loginButton, adminButton, companyButton
        });

        AcceptButton = loginButton;
        RefreshCompanies();
    }

    private void RefreshCompanies()
    {
        companyBox.DataSource = null;
        companyBox.DataSource = CompanyStore.Load();
        companyBox.DisplayMember = "Name";
        companyBox.ValueMember = "Id";
    }

    private void CreateFirstAdmin(object? sender, EventArgs e)
    {
        if (companyBox.SelectedItem is not Company company)
        {
            MessageBox.Show("Créez ou sélectionnez d'abord une entreprise.");
            return;
        }

        if (UserStore.GetByCompany(company.Id).Count > 0)
        {
            MessageBox.Show(
                "Un compte existe déjà pour cette entreprise.",
                "Création impossible");
            return;
        }

        using var dialog = new Form
        {
            Text = "Créer le premier administrateur",
            Size = new Size(430, 330),
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false
        };

        var user = new TextBox
        {
            Location = new Point(25, 55),
            Width = 350
        };

        var pass = new TextBox
        {
            Location = new Point(25, 125),
            Width = 350,
            UseSystemPasswordChar = true
        };

        var confirm = new TextBox
        {
            Location = new Point(25, 195),
            Width = 350,
            UseSystemPasswordChar = true
        };

        dialog.Controls.AddRange(new Control[]
        {
            new Label { Text = "Nom d'utilisateur", Location = new Point(25, 30), AutoSize = true },
            user,
            new Label { Text = "Mot de passe (8 caractères minimum)", Location = new Point(25, 100), AutoSize = true },
            pass,
            new Label { Text = "Confirmer le mot de passe", Location = new Point(25, 170), AutoSize = true },
            confirm
        });

        var save = new Button
        {
            Text = "Créer le compte",
            Location = new Point(25, 235),
            Size = new Size(350, 35),
            DialogResult = DialogResult.OK
        };

        dialog.Controls.Add(save);
        dialog.AcceptButton = save;

        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        if (pass.Text != confirm.Text)
        {
            MessageBox.Show("Les mots de passe ne correspondent pas.");
            return;
        }

        if (UserStore.CreateUser(
            company.Id, user.Text, pass.Text, "Administrator", out string error))
        {
            MessageBox.Show(
                "Administrateur créé avec succès. Vous pouvez maintenant vous connecter.",
                "Succès");
        }
        else
        {
            MessageBox.Show(error, "Erreur");
        }
    }

    private void Login(object? sender, EventArgs e)
    {
        if (companyBox.SelectedItem is not Company company)
        {
            MessageBox.Show("Sélectionnez une entreprise.");
            return;
        }

        var user = UserStore.Authenticate(
            company.Id,
            usernameBox.Text,
            passwordBox.Text);

        if (user == null)
        {
            MessageBox.Show(
                "Identifiants incorrects ou compte désactivé.",
                "Connexion refusée",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        user.Company = company;
        AuthenticatedUser = user;
        DialogResult = DialogResult.OK;
        Close();
    }
}
