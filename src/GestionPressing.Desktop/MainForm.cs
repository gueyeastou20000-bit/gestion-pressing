using System.Drawing;
using System.Windows.Forms;
using GestionPressing.Core.Entities;

namespace GestionPressing.Desktop;

public class MainForm : Form
{
    private readonly AppUser currentUser;

    public MainForm(AppUser user)
    {
        currentUser = user;

        Text = "GestionPressing - Espace professionnel";
        StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(1100, 700);
        MinimumSize = new Size(900, 600);

        var title = new Label
        {
            Text = "GESTION PRESSING",
            Font = new Font("Segoe UI", 22, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(30, 20)
        };

        var subtitle = new Label
        {
            Text = $"Entreprise : {user.Company?.Name}    |    Utilisateur : {user.UserName}    |    Rôle : {DisplayRole(user.Role)}",
            Font = new Font("Segoe UI", 10),
            AutoSize = true,
            Location = new Point(35, 70)
        };

        var menu = new FlowLayoutPanel
        {
            Location = new Point(30, 120),
            Size = new Size(1000, 430),
            AutoScroll = true,
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom |
                     AnchorStyles.Left | AnchorStyles.Right
        };

        string[] modules =
        {
            "Entreprises",
            "Utilisateurs",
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
            bool allowed = CanAccess(user.Role, module);

            var button = new Button
            {
                Text = allowed ? module : module + " (accès refusé)",
                Size = new Size(220, 90),
                Margin = new Padding(10),
                Font = new Font("Segoe UI", 10),
                Enabled = allowed
            };

            button.Click += (_, _) => OpenModule(module);

            menu.Controls.Add(button);
        }

        var logout = new Button
        {
            Text = "Se déconnecter",
            Size = new Size(180, 42),
            Location = new Point(30, 580),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Left,
            Font = new Font("Segoe UI", 10, FontStyle.Bold)
        };

        logout.Click += (_, _) =>
        {
            if (MessageBox.Show(
                "Voulez-vous vraiment vous déconnecter ?",
                "Déconnexion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Close();
            }
        };

        Controls.Add(title);
        Controls.Add(subtitle);
        Controls.Add(menu);
        Controls.Add(logout);
    }

    private static string DisplayRole(string role)
    {
        return role switch
        {
            "Administrator" => "Administrateur",
            "Manager" => "Responsable",
            "Employee" => "Employé",
            _ => role
        };
    }

    private static bool CanAccess(string role, string module)
    {
        if (role == "Administrator")
            return true;

        if (role == "Manager")
        {
            return module is
                "Clients" or
                "Produits et stock" or
                "Ventes" or
                "Finances" or
                "Pressing" or
                "Boutique" or
                "Rapports";
        }

        if (role == "Employee")
        {
            return module is
                "Clients" or
                "Produits et stock" or
                "Pressing" or
                "Boutique";
        }

        return false;
    }

    private void OpenModule(string module)
    {
        if (!CanAccess(currentUser.Role, module))
        {
            MessageBox.Show(
                "Tu n'as pas l'autorisation d'accéder à ce module.",
                "Accès refusé",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        if (module == "Entreprises")
        {
            using var form = new CompanyManagementForm();
            form.ShowDialog(this);
            return;
        }

        if (module == "Utilisateurs")
        {
            using var form = new UserManagementForm(currentUser);
            form.ShowDialog(this);
            return;
        }

        MessageBox.Show(
            $"Le module {module} sera développé et intégré dans une prochaine étape.",
            "GestionPressing",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }
}
