namespace registropemex
{
    public partial class UserControl1 : UserControl
    {
        public UserControl1()
        {
            InitializeComponent();
        }

        private void btnRegistro_Click(object sender, EventArgs e)
        {
            {
                validar(txtNombre, "Ingresa tu nombre");
                validar(txtApel, "Ingresa tu apellido");
                validar(txtTele, "Ingresa tu telefono");
                validar(txtCorreo, "Ingresa tu correo");
                validar(txtFolio, "Ingresa tu folio");

            }
        }

        private void validar(TextBox dato, string mensaje)
        {
            string nombre = dato.Text.Trim();

            if (nombre.Length > 0)
                epError.SetError(dato, "");
            else
                epError.SetError(dato, mensaje);

        }
    }

}
