using System;  
using System.Collections.Generic;  
using System.Linq;  
  
namespace CampanaVacunacion  
{  
    class Ciudadano  
    {  
        public string Nombre { get; set; }  
        public bool Vacunado { get; set; }  
        public string Vacuna { get; set; } // "Pfizer", "AstraZeneca", o null si no vacunado  
        public int DosisRecibidas { get; set; }  
  
        public Ciudadano(string nombre)  
        {  
            Nombre = nombre;  
            Vacunado = false;  
            Vacuna = null;  
            DosisRecibidas = 0;  
        }  
  
        public override string ToString()  
        {  
            return $"{Nombre} - Vacunado: {Vacunado}, Vacuna: {Vacuna}, Dosis: {DosisRecibidas}";  
        }  
    }  
  
    class Program  
    {  
        static void Main(string[] args)  
        {  
            // 1. Crear un conjunto ficticio de 500 ciudadanos.  
            List<Ciudadano> ciudadanos = GenerarCiudadanos(500);  
  
            // 2. Crear un conjunto ficticio de 75 ciudadanos vacunados con Pfizer.  
            List<Ciudadano> vacunadosPfizer = GenerarVacunados(75, "Pfizer");  
  
            // 3. Crear un conjunto ficticio de 75 ciudadanos vacunados con AstraZeneca.  
            List<Ciudadano> vacunadosAstraZeneca = GenerarVacunados(75, "AstraZeneca");  
  
            // Integrar los vacunados en la lista principal de ciudadanos  
            IntegrarVacunados(ciudadanos, vacunadosPfizer);  
            IntegrarVacunados(ciudadanos, vacunadosAstraZeneca);  
  
  
            //Simulamos que algunos vacunados recibieron la segunda dosis (aleatoriamente)  
            SimularSegundaDosis(ciudadanos, 100); // Aproximadamente 100 ciudadanos reciben la segunda dosis  
  
            // Aplicar operaciones de teoría de conjuntos para obtener los listados solicitados.  
  
            // Ciudadanos que no se han vacunado.  
            var noVacunados = ciudadanos.Where(c => !c.Vacunado).ToList();  
  
            // Ciudadanos que han recibido ambas dosis.  
            var vacunadosCompletos = ciudadanos.Where(c => c.DosisRecibidas == 2).ToList();  
  
            // Ciudadanos que solo han recibido la vacuna de Pfizer.  
            var soloPfizer = ciudadanos.Where(c => c.Vacunado && c.Vacuna == "Pfizer").ToList();  
  
            // Ciudadanos que solo han recibido la vacuna de AstraZeneca.  
            var soloAstraZeneca = ciudadanos.Where(c => c.Vacunado && c.Vacuna == "AstraZeneca").ToList();  
  
            // Imprimir los resultados  
            Console.WriteLine("Ciudadanos No Vacunados:");  
            foreach (var ciudadano in noVacunados.Take(10)) // Mostrar solo los primeros 10 para no saturar la consola  
            {  
                Console.WriteLine(ciudadano);  
            }  
            Console.WriteLine($"Total: {noVacunados.Count}");  
            Console.WriteLine("\n---------------------\n");  
  
  
            Console.WriteLine("Ciudadanos Vacunados con ambas dosis:");  
            foreach (var ciudadano in vacunadosCompletos.Take(10))  
            {  
                Console.WriteLine(ciudadano);  
            }  
            Console.WriteLine($"Total: {vacunadosCompletos.Count}");  
            Console.WriteLine("\n---------------------\n");  
  
  
            Console.WriteLine("Ciudadanos vacunados solo con Pfizer:");  
            foreach (var ciudadano in soloPfizer.Take(10))  
            {  
                Console.WriteLine(ciudadano);  
            }  
             Console.WriteLine($"Total: {soloPfizer.Count}");  
             Console.WriteLine("\n---------------------\n");  
  
  
            Console.WriteLine("Ciudadanos vacunados solo con AstraZeneca:");  
            foreach (var ciudadano in soloAstraZeneca.Take(10))  
            {  
                Console.WriteLine(ciudadano);  
            }  
            Console.WriteLine($"Total: {soloAstraZeneca.Count}");  
  
  
            Console.ReadKey();  
        }  
  
        static List<Ciudadano> GenerarCiudadanos(int cantidad)  
        {  
            List<Ciudadano> ciudadanos = new List<Ciudadano>();  
            for (int i = 1; i <= cantidad; i++)  
            {  
                ciudadanos.Add(new Ciudadano($"Ciudadano {i}"));  
            }  
            return ciudadanos;  
        }  
  
        static List<Ciudadano> GenerarVacunados(int cantidad, string vacuna)  
        {  
            List<Ciudadano> vacunados = new List<Ciudadano>();  
            for (int i = 1; i <= cantidad; i++)  
            {  
                Ciudadano ciudadano = new Ciudadano($"Vacunado {vacuna} {i}");  
                ciudadano.Vacunado = true;  
                ciudadano.Vacuna = vacuna;  
                ciudadano.DosisRecibidas = 1; // Inicialmente, solo una dosis  
                vacunados.Add(ciudadano);  
            }  
            return vacunados;  
        }  
  
        static void IntegrarVacunados(List<Ciudadano> ciudadanos, List<Ciudadano> vacunados)  
        {  
            Random random = new Random();  
            foreach (var vacunado in vacunados)  
            {  
                //Seleccionar un ciudadano aleatorio de la lista principal y asignarle los datos del vacunado  
                int index = random.Next(ciudadanos.Count);  
                ciudadanos[index].Vacunado = true;  
                ciudadanos[index].Vacuna = vacunado.Vacuna;  
                ciudadanos[index].DosisRecibidas = 1;  
            }  
        }  
  
        static void SimularSegundaDosis(List<Ciudadano> ciudadanos, int cantidad)  
        {  
            Random random = new Random();  
            var vacunadosPrimeraDosis = ciudadanos.Where(c => c.Vacunado && c.DosisRecibidas == 1).ToList();  
  
            //Asegurarse de no intentar dar más segundas dosis de las que existen  
            int numDosis = Math.Min(cantidad, vacunadosPrimeraDosis.Count);  
  
            for (int i = 0; i < numDosis; i++)  
            {  
                int index = random.Next(vacunadosPrimeraDosis.Count);  
                vacunadosPrimeraDosis[index].DosisRecibidas = 2;  
                //Eliminar el ciudadano que ya recibió la segunda dosis para no duplicarlo.  
                vacunadosPrimeraDosis.RemoveAt(index);  
            }  
        }  
    }  
}  