namespace modularizacion
{
    using System;
    using System.Collections.Generic;

    namespace ProgramacionEstructurada25
    {
        internal class Program
        {
            static void Main(string[] args)
            {
                int canpersonas;
                string nombrepersona;
                int edadpersona;


                canpersonas = LeerEnteroValido(
                    "Ingrese la cantidad de personas a registrar: ",
                    1
                );

                if (canpersonas == 1)
                {
                    Console.Write("Ingresa el nombre de la persona: ");
                    nombrepersona = Console.ReadLine();

                    edadpersona = LeerEnteroValido(
                        "Ingresa la edad de la persona: ",
                        0
                    );

                    MostrarResultado(nombrepersona, edadpersona);
                }
                else
                {
                    List<string> nombres = new List<string>();
                    List<int> edades = new List<int>();

                    for (int i = 0; i < canpersonas; i++)
                    {
                        Console.Write($"Ingresa el nombre de la persona {i + 1}: ");
                        nombrepersona = Console.ReadLine();
                        nombres.Add(nombrepersona);

                        edadpersona = LeerEnteroValido(
                            "Ingresa la edad de la persona: ",
                            0
                        );
                        edades.Add(edadpersona);
                    }

                    MostrarListado(nombres, edades);
                }
            }

            // funcion leervalido
            static int LeerEnteroValido(string mensaje, int minimo)
            {
                int valor;
                while (true)
                {
                    Console.Write(mensaje);
                    if (int.TryParse(Console.ReadLine(), out valor) && valor >= minimo)
                        return valor;

                    Console.WriteLine("Valor inválido. Ingrese un número válido.");
                }
            }

            // funcion booleana
            static bool EsMayorDeEdad(int edad)
            {
                return edad >= 18;
            }

            // procedimiento de clasificacion por edad
            static void MostrarResultado(string nombre, int edad)
            {
                if (EsMayorDeEdad(edad))
                    Console.WriteLine($"{nombre} tiene {edad} años y es mayor de edad");
                else
                    Console.WriteLine($"{nombre} tiene {edad} años y es menor de edad");
            }

            //procedimiento de lista general
            static void MostrarListado(List<string> nombres, List<int> edades)
            {
                Console.WriteLine("--Lista general de personas--");
                for (int i = 0; i < nombres.Count; i++)
                {
                    Console.WriteLine($"- {nombres[i]} ({edades[i]} años)");
                }

                Console.WriteLine("--Mayores de edad--");
                for (int i = 0; i < nombres.Count; i++)
                {
                    if (EsMayorDeEdad(edades[i]))
                        Console.WriteLine($"- {nombres[i]} ({edades[i]} años)");
                }

                Console.WriteLine("--Menores de edad--");
                for (int i = 0; i < nombres.Count; i++)
                {
                    if (!EsMayorDeEdad(edades[i]))
                        Console.WriteLine($"- {nombres[i]} ({edades[i]} años)");
                }
            }
        }
    }
}