
using UDG.POE;

/**
 * Actividad 4
 * Desarrolle un programa que solicite al usuario: Nombre(s), Apellido Paterno, Apellido Materno, Año de Nacimiento y Número de Expediente (6 dígitos).
 * Implemente métodos específicos para realizar las siguientes transformaciones:
 * Correo: Se formará con la primera letra del nombre, el apellido paterno completo y la primera letra del apellido materno, seguido del dominio @institucion.edu.mx (todo en minúsculas y sin acentos).
 * Clave: Se formará con las últimas dos cifras del año de nacimiento, las primeras tres letras del apellido paterno (la primera en mayúscula) y los últimos tres dígitos del expediente, terminando con un carácter especial "#"
 */
string nombre = "";
string apellido1 = "";
string apellido2 = "";
string epediente = "";
string    anio = "";

int opcion = 0;

do
{
    Utils.menu();
    opcion = Utils.ParseInt("Seleccione una opción: ");
    switch (opcion)
    {
        case 1:
            nombre = Utils.ParseString("Ingrese su nombre(s): ");
            apellido1 = Utils.ParseString("Ingrese su apellido paterno: ");
            apellido2 = Utils.ParseString("Ingrese su apellido materno: ");
            anio = Utils.ParseString("Ingrese su año de nacimiento: ");
            epediente = Utils.ParseString("Ingrese su número de expediente (6 dígitos): ");

            string correo = $"{nombre[0]}{apellido1}{apellido2[0]}@institucion.edu.mx".ToLower();
            string clave = $"{anio.Substring(anio.Length - 2)}{char.ToUpper(apellido1[0])}{apellido1.Substring(1, Math.Min(2, apellido1.Length - 1))}{epediente.Substring(epediente.Length - 3)}#";

            Console.WriteLine($"\n\nCorreo: {correo}");
            Console.WriteLine($"\nClave: {clave}");
            break;
        case 0:
            Console.WriteLine("Saliendo del programa...");
            break;
        default:
            Console.WriteLine("Opción no válida. Por favor, intente de nuevo.");
            break;
    }
    Console.WriteLine("\n\n");
} while (opcion != 0);
