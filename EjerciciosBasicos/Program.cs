
string contrasenaCorrecta = "password123";
string contrasenaUsuario;

do
{
    // Solicita la contraseña al usuario.
    Console.Write("Por favor, ingrese la contraseña: ");
    contrasenaUsuario = Console.ReadLine();

    // Comprueba si la contraseña ingresada es incorrecta y muestra un mensaje.
    if (contrasenaUsuario != contrasenaCorrecta)
    {
        Console.WriteLine("Contraseña incorrecta. Inténtelo de nuevo.");
    }

} while (contrasenaUsuario != contrasenaCorrecta);

Console.WriteLine("¡Contraseña correcta! Acceso concedido.");