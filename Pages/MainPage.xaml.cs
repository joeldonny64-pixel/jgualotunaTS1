using System.Text.RegularExpressions;

namespace jgualotunaTS1.Pages;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void OnGuardarClicked(object sender, EventArgs e)
    {
        // Validación de campos
        if (string.IsNullOrWhiteSpace(entryIdentificacion.Text) ||
            string.IsNullOrWhiteSpace(entryNombre.Text) ||
            string.IsNullOrWhiteSpace(entryApellido.Text) ||
            string.IsNullOrWhiteSpace(entryCorreo.Text) ||
            string.IsNullOrWhiteSpace(entryConfirmarCorreo.Text))
        {
            await DisplayAlert("Error", "Por favor, completa todos los campos.", "OK");
            return;
        }

        // Solo números en identificación
        if (!Regex.IsMatch(entryIdentificacion.Text, @"^\d+$"))
        {
            await DisplayAlert("Error", "La identificación debe contener solo números.", "OK");
            return;
        }

        // Solo letras en nombre y apellido
        if (!Regex.IsMatch(entryNombre.Text, @"^[a-zA-Z\s]+$") ||
            !Regex.IsMatch(entryApellido.Text, @"^[a-zA-Z\s]+$"))
        {
            await DisplayAlert("Error", "Nombre y Apellido deben contener solo letras.", "OK");
            return;
        }

        // Verificar que los correos coincidan
        if (entryCorreo.Text != entryConfirmarCorreo.Text)
        {
            await DisplayAlert("Error", "Los correos no coinciden.", "OK");
            return;
        }

        // Guardar los datos en un archivo .txt
        string contenido = $"Identificación: {entryIdentificacion.Text}\n" +
                           $"Nombre: {entryNombre.Text}\n" +
                           $"Apellido: {entryApellido.Text}\n" +
                           $"Correo: {entryCorreo.Text}";

        string rutaArchivo = Path.Combine(FileSystem.Current.AppDataDirectory, "registro.txt");
        File.WriteAllText(rutaArchivo, contenido);

        await DisplayAlert("Éxito", $"Datos guardados en:\n{rutaArchivo}", "OK");
    }
}
