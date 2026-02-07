namespace Arreglos_Bidimensionales
{
    internal class Program
    {
        static void Main(string[] args)
        {
            PromedioEstudiantes();
            Console.WriteLine("--------------------------------------------------------------");
            AlmacenarYProcesarInfo();
        }


        public static void PromedioEstudiantes()
        {
            double[,] notas = {

                {85, 90, 78},{88, 76, 92}, {90, 85, 87}, {70, 80, 75}
            };

            int estudiantes = notas.GetLength(0);
            int asignaturas = notas.GetLength(1);

            //Promedio por estudiante
            Console.WriteLine("Promedio de cada estudiante");

            for (int i = 0; i < estudiantes; i++)
            {
                double suma = 0;

                for (int j = 0; j < asignaturas; j++)
                {
                    suma += notas[i, j];

                }
                Console.WriteLine($"Estudiante {i + 1}: {suma / asignaturas}");

            }

            //Promedio por asignatura
            Console.WriteLine("\nPromedio de cada asignatura");

            for (int j = 0; j < asignaturas; j++)
            {
                double suma = 0;

                for (int i = 0; i < estudiantes; i++)
                {
                    suma += notas[i, j];
                }
                Console.WriteLine($"Asignatura {j + 1}: {suma / estudiantes}");
            }
        }

        //Almacenar y procesar informacion
        public static void AlmacenarYProcesarInfo()
        {
            int filas, columnas;

            //Ingresar numero de filas
            Console.WriteLine("Ingrese el numero de filas");
            filas = int.Parse(Console.ReadLine());

            //Ingresar numero de columnas
            Console.WriteLine("Ingrese el numero de columnas");
            columnas = int.Parse(Console.ReadLine());

            int[,] matriz = new int[filas, columnas];

            //Ingresar los valores de la matriz
            Console.WriteLine("Ingrese los valores de la matriz");
            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    int valor;
                    Console.Write($"Valor en la posicion [{i},{j}]: ");

                    valor = int.Parse(Console.ReadLine());

                    matriz[i, j] = valor;
                }
            }

            //Mostrar matriz
            Console.WriteLine("\nMatriz ingresada:");
            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    Console.Write(matriz[i, j] + "\t");
                }
                Console.WriteLine();
            }

            //Valor maximo y minimo
            int max = matriz[0, 0];
            int min = matriz[0, 0];
            int maxFila = 0, maxCol = 0;
            int minFila = 0, minCol = 0;

            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    if (matriz[i, j] > max)
                    {
                        max = matriz[i, j];
                        maxFila = i;
                        maxCol = j;
                    }

                    if (matriz[i, j] < min)
                    {
                        min = matriz[i, j];
                        minFila = i;
                        minCol = j;
                    }
                }
            }

            Console.WriteLine($"\nValor maximo: {max} ubicado en la posicion [{maxFila},{maxCol}]");
            Console.WriteLine($"Valor minimo: {min} ubicado en la posicion [{minFila},{minCol}]");
            Console.ReadKey();
        }
    }
}

