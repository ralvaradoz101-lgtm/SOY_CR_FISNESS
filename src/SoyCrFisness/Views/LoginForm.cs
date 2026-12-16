
using SoyCrFisness.Controllers;
using SoyCrFisness.Models;
using SoyCrFisness.Views;


namespace SoyCrFisness.Views
{
    /// <summary>
    /// Permite iniciar sesión y registrar usuarios del gimnasio.
    /// </summary>
    public class LoginForm : Form
    {
        private readonly AuthController _authController;
        private readonly GimnasioController _gimnasioController;

        private readonly ComboBox _cmbRol = new()
        {
            Left = 30,
            Top = 45,
            Width = 280,
            DropDownStyle = ComboBoxStyle.DropDownList
        };

        private readonly TextBox _txtIdentificador = new()
        {
            Left = 30,
            Top = 105,
            Width = 280,
            PlaceholderText = "Ej: aalvarado"
        };

        private readonly TextBox _txtPassword = new()
        {
            Left = 30,
            Top = 165,
            Width = 280,
            UseSystemPasswordChar = true
        };

        private readonly Button _btnIngresar = new()
        {
            Left = 30,
            Top = 210,
            Width = 280,
            Height = 35,
            Text = "Iniciar Sesión"
        };

        private readonly Button _btnRegistrar = new()
        {
            Left = 30,
            Top = 255,
            Width = 280,
            Height = 32,
            Text = "Registrar Nuevo Usuario"
        };

        /// <summary>
        /// Inicializa la ventana de inicio de sesión.
        /// </summary>
        public LoginForm(
            AuthController authController,
            GimnasioController gimnasioController)
        {
            _authController = authController;
            _gimnasioController = gimnasioController;

            ConfigurarVentana();
        }

        private void ConfigurarVentana()
        {
            Text = "SoyCrFisness - Acceso al Gimnasio";
            Width = 360;
            Height = 345;
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            var lblRol = new Label
            {
                Left = 30,
                Top = 22,
                Width = 280,
                Text = "Seleccione su Rol:"
            };

            _cmbRol.Items.AddRange("Usuario", "Entrenador", "Administrador");
            _cmbRol.SelectedIndex = 0;

            var lblId = new Label
            {
                Left = 30,
                Top = 82,
                Width = 280,
                Text = "Nombre de Usuario:"
            };

            var lblPassword = new Label
            {
                Left = 30,
                Top = 142,
                Width = 280,
                Text = "Contraseña:"
            };

            _btnIngresar.Click += AlHacerClicIngresar;
            _btnRegistrar.Click += AlHacerClicRegistrar;

            Controls.AddRange(
                lblRol, _cmbRol,
                lblId, _txtIdentificador,
                lblPassword, _txtPassword,
                _btnIngresar, _btnRegistrar);
        }

        private void AlHacerClicIngresar(object? sender, EventArgs e)
        {

            string entrada = _txtIdentificador.Text.Trim();
            string password = _txtPassword.Text;

            if (string.IsNullOrWhiteSpace(entrada) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show(
                    "Ingrese su identificador y contraseña.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }
            if (_cmbRol.SelectedItem?.ToString() == "Administrador")
            {
                if (_authController.IniciarSesionAdministrador(entrada, password))
                {
                    Hide();

                    using var panelAdmin = new AdministradorDashboardForm(_gimnasioController, _authController);
                    panelAdmin.ShowDialog();

                    Show();
                }
                else
                {
                    MessageBox.Show("Usuario o contraseña incorrectos.");
                }

                return;
            }
            if (_cmbRol.SelectedItem?.ToString() == "Usuario")
            {
                Usuario? usuario = _authController.IniciarSesionUsuario(
                    entrada, password);

                if (usuario == null)
                {
                    MessageBox.Show(
                        "Usuario o contraseña incorrectos.",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                Hide();

                using var panelUsuario = new UsuarioDashboardForm(
                    usuario, _gimnasioController);

                panelUsuario.ShowDialog();
                Show();
                return;
            }

            Entrenador? entrenador = _authController.IniciarSesionEntrenador(
                entrada, password);

            if (entrenador == null)
            {
                MessageBox.Show(
                    "Entrenador o contraseña incorrectos.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            Hide();

            using var panelEntrenador = new EntrenadorDashboardForm(
                entrenador, _authController, _gimnasioController);

            panelEntrenador.ShowDialog();
            Show();
        }

        private void AlHacerClicRegistrar(object? sender, EventArgs e)
        {
            using var registro = new RegistroUsuarioForm(_authController);
            registro.ShowDialog();
        }

    }
}
