
namespace MauiAppUTN2026003
{
    public partial class MainPage : ContentPage
    {
        private Mascotas mascotas;

        public MainPage()
        {
            InitializeComponent();
            mascotas = new Mascotas();
        }

        private void cmdCrear_Clicked(object sender, EventArgs e)
        {
            var nuevaMascota = mascotas.Create(
                int.Parse( txtId.Text ), 
                txtNombre.Text, 
                txtRaza.Text, 
                int.Parse( txtEdad.Text )
            );
            
            DisplayAlertAsync("Mascota creada", $"Se ha creado la mascota {nuevaMascota.Nombre} con ID {nuevaMascota.Id}", "OK");
        }

        private void cmdLerr_Clicked(object sender, EventArgs e)
        {
            var mascota = mascotas.ReadById(int.Parse(txtId.Text));
            if (mascota != null)
            {
                txtNombre.Text = mascota.Nombre;
                txtRaza.Text = mascota.Raza;
                txtEdad.Text = mascota.Edad.ToString();
            }
            else
            {
                DisplayAlertAsync("Mascota no encontrada", $"No se encontró una mascota con ID {txtId.Text}", "OK");
            }
        }

        private void cmdActualizar_Clicked(object sender, EventArgs e)
        {
            try
            {
                mascotas.Update(
                    int.Parse(txtId.Text),
                    txtNombre.Text,
                    txtRaza.Text,
                    int.Parse(txtEdad.Text)
                );

                DisplayAlertAsync("Mascota actualizada", $"Se ha actualizado la mascota con ID {txtId.Text}", "OK");
            }
            catch (Exception ex)
            {
                DisplayAlertAsync("Error al actualizar", ex.Message, "OK");
            }
        }

        private void cmdBorrar_Clicked(object sender, EventArgs e)
        {
            try
            {
                mascotas.Delete(int.Parse(txtId.Text));
                txtId.Text = "";
                txtEdad.Text = "";
                txtRaza.Text = "";
                txtNombre.Text = "";

                DisplayAlertAsync("Mascota eliminada", $"Se ha eliminado la mascota con ID {txtId.Text}", "OK");
            }
            catch (Exception ex)
            {
                DisplayAlertAsync("Error al eliminar", ex.Message, "OK");
            }
        }
    }
}
