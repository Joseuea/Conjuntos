using System;
using System.Collections.Generic;

namespace VacunacionCOVID
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. Total (500 ciudadanos)
            HashSet<string> ciudadanos = new HashSet<string>();
            for (int i = 1; i <= 500; i++)
            {
                ciudadanos.Add($"Ciudadano {i}");
            }

            // 2. Pfizer (75 ciudadanos)
            HashSet<string> pfizer = new HashSet<string>();
            for (int i = 1; i <= 75; i++)
            {
                pfizer.Add($"Ciudadano {i}");
            }

            // 3. AstraZeneca (75 ciudadanos)
            HashSet<string> astraZeneca = new HashSet<string>();
            for (int i = 51; i <= 125; i++)
            {
                astraZeneca.Add($"Ciudadano {i}");
            }

            // Unión 
            HashSet<string> union = new HashSet<string>(pfizer);
            union.UnionWith(astraZeneca);

            // No vacunados
            HashSet<string> noVacunados = new HashSet<string>(ciudadanos);
            noVacunados.ExceptWith(union);

            // Ambas dosis
            HashSet<string> ambasDosis = new HashSet<string>(pfizer);
            ambasDosis.IntersectWith(astraZeneca);

            // Solo Pfizer
            HashSet<string> soloPfizer = new HashSet<string>(pfizer);
            soloPfizer.ExceptWith(astraZeneca);

            // Solo AstraZeneca
            HashSet<string> soloAstraZeneca = new HashSet<string>(astraZeneca);
            soloAstraZeneca.ExceptWith(pfizer);

            Console.WriteLine("===== RESULTADOS =====");
            Console.WriteLine("No vacunados: " + noVacunados.Count);
            Console.WriteLine("Ambas dosis: " + ambasDosis.Count);
            Console.WriteLine("Solo Pfizer: " + soloPfizer.Count);
            Console.WriteLine("Solo AstraZeneca: " + soloAstraZeneca.Count);

            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}
