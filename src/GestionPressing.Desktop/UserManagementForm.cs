using System.Drawing;
using System.Windows.Forms;
using GestionPressing.Core.Entities;

namespace GestionPressing.Desktop;

public class UserManagementForm : Form
{
    private readonly AppUser currentUser;
    private readonly DataGridView grid = new();

    public UserManagementForm(AppUser user)
    {
        currentUser = user;

        Text = "Gestion des utilisateurs";
        Size = new Size(850, 550);
        StartPosition = FormStartPosition.CenterParent;
        MinimumSize = new Size(700, 450);

        var title = new Label
        {
            Text = "UTILISATEURS DE L'ENTREPRISE",
            Font = new Font("Segoe UI", 16, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(20, 15)
        };

        var addButton = new Button
        {
            Text = "Créer un utilisateur",
            Location = new Point(20, 65),
            Size = new Size(170, 38)
        };

        var roleButton = new Button
        {
            Text = "Modifier le rôle",
            Location = new Point(200, 65),
            Size = new Size(150, 38)
        };

        var activeButton = new Button
        {
            Text = "Activer / désactiver",
            Location = new Point(360, 65),
            Size = new Size(175, 38)
        };

        var refreshButton = new Button
        {
            Text = "Actualiser",
            Location = new Point(545, 65),
            Size = new Size(110, 38)
        };

        grid.Location = new Point(20, 120);
        grid.Size = new Size(790, 350);
        grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom |
                      AnchorStyles.Left | AnchorStyles.Right;
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.MultiSelect = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.AutoGenerateColumns = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = "UserName",
            HeaderText = "Nom d'utilisateur"
        });

        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = "Role",
            HeaderText = "Rôle"
        });

        grid.Columns.Add(new DataGridViewCheckBoxColumn
        {
            DataPropertyName = "IsActive",
            HeaderText = "Actif"
        });

        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = "CreatedAt",
            HeaderText = "Date de création",
            DefaultCellStyle = { Format = "dd/MM/yyyy" }
        });

        addButton.Click += (_, _) => AddUser();
        roleButton.Click += (_, _) => ChangeRole();
        activeButton.Click += (_, _) => ToggleActive();
        refreshButton.Click += (_, _) => RefreshUsers();

        Controls.AddRange(new Control[]
        {
            title, addButton, roleButton,
            activeButton, refreshButton, grid
        });

        RefreshUsers();
    }

    private AppUser? SelectedUser()
    {
        return grid.CurrentRow?.DataBoundItem as AppUser;
    }

    private void RefreshUsers()
    {
        grid.DataSource = null;
        grid.DataSource = UserStore.GetByCompany(currentUser.CompanyId)
            .OrderBy(u => u.UserName)
            .ToList();
    }

    private void AddUser()
    {
        using var dialog = new Form
        {
            Text = "Créer un utilisateur",
            Size = new Size(430, 390),
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false
        };

        var username = new TextBox
        {
            Location = new Point(25, 55),
            Width = 350
        };

        var password = new TextBox
        {
            Location = new Point(25, 120),
            Width = 350,
            UseSystemPasswordChar = true
        };

        var role = new ComboBox
        {
            Location = new Point(25, 185),
            Width = 350,
            DropDownStyle = ComboBoxStyle.DropDownList
        };

        role.Items.AddRange(new object[]
        {
            "Employee", "Manager", "Administrator"
        });
        role.SelectedIndex = 0;

        var save = new Button
        {
            Text = "Créer le compte",
            Location = new Point(25, 250),
            Size = new Size(350, 40),
            DialogResult = DialogResult.OK
        };

        dialog.Controls.AddRange(new Control[]
        {
            new Label { Text = "Nom d'utilisateur", Location = new Point(25, 30), AutoSize = true },
            username,
            new Label { Text = "Mot de passe (8 caractères minimum)", Location = new Point(25, 95), AutoSize = true },
            password,
            new Label { Text = "Rôle", Location = new Point(25, 160), AutoSize = true },
            role,
            save
        });

        dialog.AcceptButton = save;

        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        if (UserStore.CreateUser(
            currentUser.CompanyId,
            username.Text,
            password.Text,
            role.SelectedItem?.ToString() ?? "Employee",
            out string error))
        {
            MessageBox.Show("Utilisateur créé avec succès.");
            RefreshUsers();
        }
        else
        {
            MessageBox.Show(error, "Création impossible");
        }
    }

    private void ChangeRole()
    {
        var selected = SelectedUser();

        if (selected == null)
        {
            MessageBox.Show("Sélectionne un utilisateur.");
            return;
        }

        if (selected.Id == currentUser.Id)
        {
            MessageBox.Show("Tu ne peux pas modifier ton propre rôle ici.");
            return;
        }

        using var dialog = new Form
        {
            Text = "Modifier le rôle",
            Size = new Size(350, 190),
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false
        };

        var role = new ComboBox
        {
            Location = new Point(25, 30),
            Width = 270,
            DropDownStyle = ComboBoxStyle.DropDownList
        };

        role.Items.AddRange(new object[]
        {
            "Administrator", "Manager", "Employee"
        });
        role.SelectedItem = selected.Role;

        var save = new Button
        {
            Text = "Enregistrer",
            Location = new Point(25, 80),
            Size = new Size(270, 35),
            DialogResult = DialogResult.OK
        };

        dialog.Controls.Add(role);
        dialog.Controls.Add(save);
        dialog.AcceptButton = save;

        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        if (UserStore.UpdateRole(
            currentUser.CompanyId,
            selected.Id,
            role.SelectedItem?.ToString() ?? "Employee",
            out string error))
        {
            MessageBox.Show("Rôle modifié.");
            RefreshUsers();
        }
        else
        {
            MessageBox.Show(error, "Modification impossible");
        }
    }

    private void ToggleActive()
    {
        var selected = SelectedUser();

        if (selected == null)
        {
            MessageBox.Show("Sélectionne un utilisateur.");
            return;
        }

        if (selected.Id == currentUser.Id)
        {
            MessageBox.Show("Tu ne peux pas désactiver ton propre compte.");
            return;
        }

        bool newState = !selected.IsActive;
        string action = newState ? "activer" : "désactiver";

        if (MessageBox.Show(
            $"Veux-tu vraiment {action} le compte {selected.UserName} ?",
            "Confirmation",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        if (UserStore.SetActive(
            currentUser.CompanyId,
            selected.Id,
            newState,
            out string error))
        {
            MessageBox.Show("Statut du compte mis à jour.");
            RefreshUsers();
        }
        else
        {
            MessageBox.Show(error, "Opération impossible");
        }
    }
}
