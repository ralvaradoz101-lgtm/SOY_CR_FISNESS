namespace SoyCrFisness.Web.Models
{
    public class Usuario : Persona
    {
        public string NombreUsuario { get; set; } = string.Empty;
        public double PesoKg { get; set; }
        public double AlturaMetros { get; set; }
        public string Meta { get; set; } = string.Empty;
        public int VisitasSemanales { get; set; }
        public bool Activo { get; set; } = true;

        public double CalcularImc()
        {
            if (AlturaMetros <= 0)
            {
                return 0;
            }

            double altura = AlturaMetros > 3 ? AlturaMetros / 100 : AlturaMetros;

            return Math.Round(PesoKg / (altura * altura), 2);
        }

        public override string ObtenerRol()
        {
            return "Usuario";
        }
    }
}
