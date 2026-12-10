using SoyCrFisness.Controllers;

namespace SoyCrFisness.Views
{
    /// <summary>
    /// Muestra las opciones del administrador.
    /// </summary>
    public class AdministradorDashboardForm : Form
    {
        public AdministradorDashboardForm(GimnasioController gimnasioController)
        {
            Text = "SoyCrFisness - Administrador";
            Width = 600;
            Height = 430;
            StartPosition = FormStartPosition.CenterScreen;

            var lblTitulo = new Label
            {
                Left = 20,
                Top = 20,
                Width = 400,
                Text = "Panel de Administración"
            };

            var lstUsuarios = new ListBox
            {
                Left = 20,
                Top = 60,
                Width = 540,
                Height = 250
            };

            foreach (var usuario in gimnasioController.ObtenerUsuarios())
            {
                string estado = usuario.Activo ? "ACTIVO" : "INACTIVO";

                lstUsuarios.Items.Add(
                    $"{usuario.Id} - {usuario.Nombre} [{estado}]");
            }


            Controls.Add(lblTitulo);
            Controls.Add(lstUsuarios);

            var btnActivar = new Button
            {
                Left = 20,
                Top = 320,
                Width = 120,
                Text = "Activar"
            };

            var btnDesactivar = new Button
            {
                Left = 150,
                Top = 320,
                Width = 120,
                Text = "Desactivar"
            };

            Controls.Add(btnActivar);
            Controls.Add(btnDesactivar);
            btnDesactivar.Click += (sender, e) =>
            {
                if (lstUsuarios.SelectedItem == null)
                {
                    MessageBox.Show("Seleccione un usuario.");
                    return;
                }

                string id = lstUsuarios.SelectedItem.ToString()!.Split(" - ")[0];

                var usuario = gimnasioController.ObtenerUsuarios()
                    .Find(u => u.Id == id);

                if (usuario != null && usuario.Activo)
                {
                    gimnasioController.CambiarEstadoUsuario(id);
                    MessageBox.Show("Usuario desactivado.");
                    lstUsuarios.Items.Clear();

                    foreach (var u in gimnasioController.ObtenerUsuarios())
                    {
                        string estado = u.Activo ? "ACTIVO" : "INACTIVO";
                        lstUsuarios.Items.Add($"{u.Id} - {u.Nombre} [{estado}]");
                    }
                }
                else
                {
                    MessageBox.Show("El usuario ya está inactivo.");
                }
            };


            btnActivar.Click += (sender, e) =>
            {
                if (lstUsuarios.SelectedItem == null)
                {
                    MessageBox.Show("Seleccione un usuario.");
                    return;
                }

                string id = lstUsuarios.SelectedItem.ToString()!.Split(" - ")[0];

                var usuario = gimnasioController.ObtenerUsuarios()
                    .Find(u => u.Id == id);

                if (usuario != null && !usuario.Activo)
                {
                    gimnasioController.CambiarEstadoUsuario(id);
                    MessageBox.Show("Usuario activado.");
                    lstUsuarios.Items.Clear();

                    foreach (var u in gimnasioController.ObtenerUsuarios())
                    {
                        string estado = u.Activo ? "ACTIVO" : "INACTIVO";
                        lstUsuarios.Items.Add($"{u.Id} - {u.Nombre} [{estado}]");
                    }
                }
                else
                {
                    MessageBox.Show("El usuario ya está activo.");
                }
            };


        }
    }
}