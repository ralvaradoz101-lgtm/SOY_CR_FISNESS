using SoyCrFisness.Controllers;
using SoyCrFisness.Controllers;
using SoyCrFisness.Models;
using System.Windows.Forms;

namespace SoyCrFisness.Views
{
    /// <summary>
    /// Formulario para registrar nuevos usuarios.
    /// </summary>
    public class RegistroUsuarioForm : Form
    {
        public RegistroUsuarioForm(AuthController authController)
        {
            Text = "SoyCrFisness - Registro";
            Width = 450;
            Height = 700;
            StartPosition = FormStartPosition.CenterScreen;

            // Nombre
            var lblNombre = new Label
            {
                Text = "Nombre:",
                Left = 30,
                Top = 20,
                Width = 150
            };

            var txtNombre = new TextBox
            {
                Left = 30,
                Top = 45,
                Width = 350
            };

            // Apellidos
            var lblApellidos = new Label
            {
                Text = "Apellidos:",
                Left = 30,
                Top = 85,
                Width = 150
            };

            var txtApellidos = new TextBox
            {
                Left = 30,
                Top = 110,
                Width = 350
            };

            // Correo electrónico
            var lblCorreo = new Label
            {
                Text = "Correo electrónico:",
                Left = 30,
                Top = 150,
                Width = 180
            };

            var txtCorreo = new TextBox
            {
                Left = 30,
                Top = 175,
                Width = 350
            };

            // Nombre de usuario
            var lblUsuario = new Label
            {
                Text = "Nombre de usuario:",
                Left = 30,
                Top = 215,
                Width = 180
            };

            var txtUsuario = new TextBox
            {
                Left = 30,
                Top = 240,
                Width = 350
            };

            // Edad
            var lblEdad = new Label
            {
                Text = "Edad:",
                Left = 30,
                Top = 280,
                Width = 150
            };

            var txtEdad = new TextBox
            {
                Left = 30,
                Top = 305,
                Width = 350
            };

            // Peso
            var lblPeso = new Label
            {
                Text = "Peso en kg:",
                Left = 30,
                Top = 345,
                Width = 150
            };

            var txtPeso = new TextBox
            {
                Left = 30,
                Top = 370,
                Width = 350
            };

            // Altura
            var lblAltura = new Label
            {
                Text = "Altura en metros:",
                Left = 30,
                Top = 410,
                Width = 180
            };

            var txtAltura = new TextBox
            {
                Left = 30,
                Top = 435,
                Width = 350
            };

            // Contraseña
            var lblPassword = new Label
            {
                Text = "Contraseña:",
                Left = 30,
                Top = 475,
                Width = 150
            };

            var txtPassword = new TextBox
            {
                Left = 30,
                Top = 500,
                Width = 350,
                UseSystemPasswordChar = true
            };

            // Confirmar contraseña
            var lblConfirmar = new Label
            {
                Text = "Confirmar contraseña:",
                Left = 30,
                Top = 540,
                Width = 180
            };

            var txtConfirmar = new TextBox
            {
                Left = 30,
                Top = 565,
                Width = 350,
                UseSystemPasswordChar = true
            };

            // Botón Registrar
            var btnRegistrar = new Button
            {
                Text = "Registrar usuario",
                Left = 30,
                Top = 610,
                Width = 350,
                Height = 35
            };

            // Agregar controles a la ventana
            Controls.AddRange(new Control[]
            {
                lblNombre, txtNombre,
                lblApellidos, txtApellidos,
                lblCorreo, txtCorreo,
                lblUsuario, txtUsuario,
                lblEdad, txtEdad,
                lblPeso, txtPeso,
                lblAltura, txtAltura,
                lblPassword, txtPassword,
                lblConfirmar, txtConfirmar,
                btnRegistrar
            });

            btnRegistrar.Click += (sender, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                    string.IsNullOrWhiteSpace(txtApellidos.Text) ||
                    string.IsNullOrWhiteSpace(txtCorreo.Text) ||
                    string.IsNullOrWhiteSpace(txtUsuario.Text) ||
                    string.IsNullOrWhiteSpace(txtPassword.Text))
                {
                    MessageBox.Show("Complete todos los campos.");
                    return;
                }

                if (txtPassword.Text != txtConfirmar.Text)
                {
                    MessageBox.Show("Las contraseñas no coinciden.");
                    return;
                }

                if (!int.TryParse(txtEdad.Text, out int edad) ||
                    !double.TryParse(txtPeso.Text, out double peso) ||
                    !double.TryParse(txtAltura.Text, out double altura) ||
                    edad <= 0 || peso <= 0 || altura <= 0)
                {
                    MessageBox.Show("Verifique edad, peso y altura.");
                    return;
                }

                var nuevo = new Usuario
                {
                    Nombre = txtNombre.Text.Trim() + " " + txtApellidos.Text.Trim(),
                    Correo = txtCorreo.Text.Trim(),
                    NombreUsuario = txtUsuario.Text.Trim(),
                    Edad = edad,
                    PesoKg = peso,
                    AlturaMetros = altura > 3 ? altura / 100 : altura,
                    Password = txtPassword.Text,
                    Meta = "Salud general",
                    VisitasSemanales = 1
                };

                if (authController.RegistrarUsuario(nuevo))
                {
                    MessageBox.Show("Usuario creado exitosamente.");
                    Close();
                }
                else
                {
                    MessageBox.Show("Ese nombre de usuario ya existe.");
                }
            };
        }
    }
}