using System;
using System.Windows.Forms;
using EstructurasDeDatosU2.Forms;

namespace EstructurasDeDatosU2
{
    class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            // Verificar si se pasó un argumento para modo consola
            if (args.Length > 0 && args[0].ToLower() == "console")
            {
                EjecutarModoConsola();
            }
            else
            {
                EjecutarModoGrafico();
            }
        }

        static void EjecutarModoConsola()
        {
            int opcion = 0;
            do
            {
                Console.Clear();
                Console.WriteLine("==== MENU PRINCIPAL (MODO CONSOLA) ====");
                Console.WriteLine("1. LISTAS");
                Console.WriteLine("2. PILAS");
                Console.WriteLine("3. COLAS");
                Console.WriteLine("4. SALIR");
                Console.Write("Seleccione una opción: ");

                if (int.TryParse(Console.ReadLine(), out opcion))
                {
                    switch (opcion)
                    {
                        case 1:
                            Menus.MenuListas.Mostrar();
                            break;
                        case 2:
                            Menus.MenuPilas.Mostrar();
                            break;
                        case 3:
                            Menus.MenuColas.Mostrar();
                            break;
                        case 4:
                            Console.WriteLine("Saliendo...");
                            break;
                        default:
                            Console.WriteLine("Opción inválida.");
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Ingrese un número válido.");
                }

                Console.WriteLine("\nPresione una tecla para continuar...");
                Console.ReadKey();
            } while (opcion != 4);
        }

        static void EjecutarModoGrafico()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Mostrar menú de selección de ejercicios
            FormMenuPrincipal menuPrincipal = new FormMenuPrincipal();
            Application.Run(menuPrincipal);
        }
    }
}
