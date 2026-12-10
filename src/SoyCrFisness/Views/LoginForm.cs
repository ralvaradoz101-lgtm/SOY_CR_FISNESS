
using SoyCrFisness.Controllers;
using SoyCrFisness.Models;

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
            PlaceholderText = "Ej: lda_m01, USR-01 o ENT-01"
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
                Text = "Usuario, ID o Correo:"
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

                    using var panelAdmin = new AdministradorDashboardForm(_gimnasioController);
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
            string nombre = Microsoft.VisualBasic.Interaction.InputBox(
                "Nombre completo del nuevo socio:",
                "Registro SoyCrFisness");

            if (string.IsNullOrWhiteSpace(nombre))
            {
                return;
            }

            string user = Microsoft.VisualBasic.Interaction.InputBox(
                "Nombre de usuario (ej: lda_nuevo):",
                "Registro SoyCrFisness");

            string pesoTexto = Microsoft.VisualBasic.Interaction.InputBox(
                "Peso en kg (ej: 70):",
                "Registro SoyCrFisness");

            string alturaTexto = Microsoft.VisualBasic.Interaction.InputBox(
                "Altura en metros (ej: 1.75):",
                "Registro SoyCrFisness");

            string password = Microsoft.VisualBasic.Interaction.InputBox(
                "Contraseña del nuevo usuario:",
                "Registro SoyCrFisness");

            if (!double.TryParse(pesoTexto, out double peso) ||
                !double.TryParse(alturaTexto, out double altura) ||
                string.IsNullOrWhiteSpace(user) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show(
                    "Datos inválidos. Verifique usuario, peso, altura y contraseña.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            var nuevo = new Usuario
            {
                Nombre = nombre.Trim(),
                NombreUsuario = user.Trim(),
                Correo = $"{user.Trim()}@soycrfit.cr",
                Edad = 25,
                PesoKg = peso,
                AlturaMetros = altura,
                Meta = "Salud general",
                VisitasSemanales = 1,
                Password = password
            };

            bool creado = _authController.RegistrarUsuario(nuevo);

            if (!creado)
            {
                MessageBox.Show(
                    "Ese nombre de usuario ya existe.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show(
                $"Usuario registrado con ID {nuevo.Id}. Ya puede iniciar sesión.",
                "Registro Exitoso",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}
