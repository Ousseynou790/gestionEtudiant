using System;
using System.Collections.Generic;
using System.Linq;

namespace UsageCollections
{
    class Program
    {
        static void Main(string[] args)
        {
            SortedList<int, Etudiant> etudiants = new SortedList<int, Etudiant>();

            int nombreEtudiants = 0;
            Console.Write("Combien d'étudiants voulez-vous saisir ? ");
            while (!int.TryParse(Console.ReadLine(), out nombreEtudiants) || nombreEtudiants < 0)
            {
                Console.Write("Veuillez entrer un entier positif (0 pour annuler) : ");
            }

            // Saisie des données des étudiants
            LireEtudiants(etudiants, nombreEtudiants);

            if (etudiants.Count == 0)
            {
                Console.WriteLine("Aucun étudiant saisi.");
                return;
            }

            // Obtenir le nombre de lignes par page
            int lignesParPage = ObtenirLignesParPage();

            // Affichage avec pagination
            AfficherAvecPagination(etudiants, lignesParPage);
        }

        static void LireEtudiants(SortedList<int, Etudiant> etudiants, int nombre)
        {
            Console.WriteLine("\n=== SAISIE DES ÉTUDIANTS ===\n");
            int compteur = 0;
            while (compteur < nombre)
            {
                Console.Write($"Numéro de l'étudiant #{compteur + 1}: ");
                if (!int.TryParse(Console.ReadLine()?.Trim(), out int no))
                {
                    Console.WriteLine("Numéro invalide, réessayez (doit être un entier).");
                    continue;
                }

                if (etudiants.ContainsKey(no))
                {
                    Console.WriteLine("Ce numéro existe déjà! Veuillez saisir un numéro unique.");
                    continue;
                }

                Console.Write("Nom: ");
                string nom = Console.ReadLine()?.Trim() ?? "";

                Console.Write("Prénom: ");
                string prenom = Console.ReadLine()?.Trim() ?? "";

                Console.Write("Note Contrôle Continu (0-20): ");
                if (!double.TryParse(Console.ReadLine(), out double noteCC) || noteCC < 0 || noteCC > 20)
                {
                    Console.WriteLine("Note invalide, recommencez la saisie de cet étudiant.");
                    continue;
                }

                Console.Write("Note Devoir (0-20): ");
                if (!double.TryParse(Console.ReadLine(), out double noteDevoir) || noteDevoir < 0 || noteDevoir > 20)
                {
                    Console.WriteLine("Note invalide, recommencez la saisie de cet étudiant.");
                    continue;
                }

                etudiants.Add(no, new Etudiant
                {
                    No = no,
                    Nom = nom,
                    PréNom = prenom,
                    NoteCC = noteCC,
                    NoteDevoir = noteDevoir
                });

                Console.WriteLine("Étudiant ajouté!\n");
                compteur++;
            }
        }

        static int ObtenirLignesParPage()
        {
            Console.WriteLine("\n=== CONFIGURATION DE LA PAGINATION ===");
            Console.WriteLine("Nombre de lignes par page (5-15, défaut: 5)");

            while (true)
            {
                Console.Write("Votre choix: ");
                if (int.TryParse(Console.ReadLine(), out int lignes) && lignes >= 5 && lignes <= 15)
                {
                    return lignes;
                }
                Console.WriteLine("Veuillez entrer un nombre entre 5 et 15.");
            }
        }

        static void AfficherAvecPagination(SortedList<int, Etudiant> etudiants, int lignesParPage)
        {
            double moyenneClasse = etudiants.Values.Average(e => CalculerMoyenne(e));
            int totalPages = (int)Math.Ceiling((double)etudiants.Count / lignesParPage);
            int currentPage = 1;

            while (true)
            {
                Console.Clear();
                AfficherPage(etudiants, currentPage, lignesParPage, moyenneClasse, totalPages);

                Console.WriteLine("\n--- NAVIGATION ---");
                Console.WriteLine($"Page {currentPage}/{totalPages}");
                Console.Write("(P) Précédente | (S) Suivante | (Q) Quitter: ");

                string choix = Console.ReadLine()?.ToUpper() ?? "";

                if (choix == "Q") break;
                if (choix == "P" && currentPage > 1) currentPage--;
                if (choix == "S" && currentPage < totalPages) currentPage++;
            }
        }

        static void AfficherPage(SortedList<int, Etudiant> etudiants, int pageNum, int lignesParPage, double moyenneClasse, int totalPages)
        {
            int debut = (pageNum - 1) * lignesParPage;
            var page = etudiants.Values.Skip(debut).Take(lignesParPage);

            Console.WriteLine("=== LISTE DES ÉTUDIANTS ===\n");
            Console.WriteLine("{0,-6} {1,-15} {2,-15} {3,-10} {4,-10} {5,-10}", "No", "Nom", "Prénom", "CC", "Devoir", "Moyenne");
            Console.WriteLine(new string('-', 70));

            foreach (var etudiant in page)
            {
                double moyenne = CalculerMoyenne(etudiant);
                Console.WriteLine("{0,-6} {1,-15} {2,-15} {3,-10:F2} {4,-10:F2} {5,-10:F2}",
                    etudiant.No, etudiant.Nom, etudiant.PréNom, etudiant.NoteCC, etudiant.NoteDevoir, moyenne);
            }

            Console.WriteLine(new string('-', 70));
            Console.WriteLine($"Moyenne de la classe: {moyenneClasse:F2}");
        }

        // Calcule la moyenne d'un étudiant (CC = 33%, Devoir = 67%)
        static double CalculerMoyenne(Etudiant etudiant)
        {
            return (etudiant.NoteCC * 0.33) + (etudiant.NoteDevoir * 0.67);
        }
    }
}
