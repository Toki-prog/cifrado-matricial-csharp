using System;
using MathNet.Numerics.LinearAlgebra;

class Program
{
    static readonly Matrix<double> a = Matrix<double>.Build.DenseOfArray(new double[,]
    {
        { 1, -2, 2 },
        { -1, 1, 3 },
        { 1, -1, -4 }
    });

    static readonly Matrix<double> aInversa = a.Inverse();

    static bool ContieneCaracteresInvalidos(string mensaje)
    {
        foreach (char c in mensaje.ToUpper())
        {
            if (c != ' ' && !(c >= 'A' && c <= 'Z'))
                return true;
        }
        return false;
    }

    static string encriptar(string mensaje)
    {  
        List<double> valoresNumericos = new List<double>();

        foreach (char c in mensaje.ToUpper())
        {
            if (c == ' ')
            {
                valoresNumericos.Add(0);
            }
            else if (c >= 'A' && c <= 'Z')
            {
                valoresNumericos.Add(c - 'A' + 1);
            }
        }

        while (valoresNumericos.Count % 3 != 0)
        {
            valoresNumericos.Add(0);
        }

        List<double> criptogramaList = new List<double>();
        var vector = Vector<double>.Build;

        for (int i = 0; i < valoresNumericos.Count; i += 3)
        {
            var x = vector.Dense(new double[]
            {
                valoresNumericos[i],
                valoresNumericos[i + 1],
                valoresNumericos[i + 2]
            });

            var y = x * a;

            criptogramaList.AddRange(y.ToArray());
        }

        return string.Join(" ", criptogramaList);
    }

    static string desencriptar(string criptograma)
    {
        var partes = criptograma.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        List<double> numerosCriptograma = partes.Select(double.Parse).ToList();

        if (numerosCriptograma.Count % 3 != 0)
        {
            throw new Exception("El criptograma esta incompleto. La cantidad de numeros debe ser multiplo de 3.");
        }

        List<char> mensajeOriginal = new List<char>();
        var vector = Vector<double>.Build;

        for (int i = 0; i < numerosCriptograma.Count; i += 3)
        {
            var y = vector.Dense(new double[]
            {
                numerosCriptograma[i],
                numerosCriptograma[i + 1],
                numerosCriptograma[i + 2]
            });

            var x = y * aInversa;

            foreach (double valor in x)
            {
                int codigo = (int)Math.Round(valor);
                if (codigo == 0)
                {
                    mensajeOriginal.Add(' ');
                }
                else if (codigo >= 1 && codigo <= 26)
                {
                    mensajeOriginal.Add((char)(codigo - 1 + 'A'));
                }
            }
        }

        return new string(mensajeOriginal.ToArray());
    }

    static void OpcionEncriptar()
    {
        Console.Write("\nIngrese el mensaje a encriptar: ");
        string msj = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(msj))
        {
            Console.WriteLine("Error: El mensaje no puede estar vacio.");
            return;
        }

        if (ContieneCaracteresInvalidos(msj))
        {
            Console.WriteLine("Advertencia: El mensaje contiene caracteres que seran ignorados (solo se encriptan letras A-Z y espacios).");
        }

        string criptograma = encriptar(msj);
        Console.WriteLine($"Criptograma resultante: {criptograma}");
    }

    static void OpcionDesencriptar()
    {
        Console.Write("\nIngrese el criptograma (numeros separados por espacios): ");
        string criptograma = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(criptograma))
        {
            Console.WriteLine("Error: El criptograma no puede estar vacio.");
            return;
        }

        var partes = criptograma.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        foreach (string parte in partes)
        {
            if (!double.TryParse(parte, out _))
            {
                Console.WriteLine("Error: Asegurese de introducir una secuencia valida de numeros enteros.");
                return;
            }
        }

        try
        {
            string msj = desencriptar(criptograma);
            Console.WriteLine($"Mensaje original: {msj}");
        }
        catch
        {
            Console.WriteLine("Error: Asegurese de introducir una secuencia valida de numeros enteros.");
        }
    }

    static void OpcionEncriptarDesencriptar()
    {
        Console.Write("\nIngrese el mensaje original: ");
        string msj = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(msj))
        {
            Console.WriteLine("Error: El mensaje no puede estar vacio.");
            return;
        }

        if (ContieneCaracteresInvalidos(msj))
        {
            Console.WriteLine("Advertencia: El mensaje contiene caracteres que seran ignorados (solo se encriptan letras A-Z y espacios).");
        }

        string criptograma = encriptar(msj);
        Console.WriteLine($"Mensaje encriptado: {criptograma}");
        string msjDescifrado = desencriptar(criptograma);
        Console.WriteLine($"Mensaje desencriptado de nuevo: {msjDescifrado}");
    }

    static void Main()
    {
        bool salir = false;

        while (!salir)
        {
            Console.WriteLine("\n=== MENU DE ENCRIPTACION ===");
            Console.WriteLine("1. Encriptar un mensaje");
            Console.WriteLine("2. Desencriptar un mensaje");
            Console.WriteLine("3. Encriptar y desencriptar un mensaje");
            Console.WriteLine("4. Terminar o salir del proceso");
            Console.Write("Seleccione una opcion: ");

            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    OpcionEncriptar();
                    break;

                case "2":
                    OpcionDesencriptar();
                    break;

                case "3":
                    OpcionEncriptarDesencriptar();
                    break;

                case "4":
                    Console.WriteLine("Finalizando el programa. Cuidense");
                    salir = true;
                    break;

                default:
                    Console.WriteLine("Opcion no valida. Intente de nuevo.");
                    break;
            }
        }
    }
}
