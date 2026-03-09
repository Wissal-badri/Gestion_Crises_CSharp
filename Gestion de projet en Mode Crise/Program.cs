//implementation d'un espace de travail pour la gestion de projet en mode crise, avec un système de dépendances entre les tâches et une gestion des réessais pour les tâches bloquées. Le programme simule l'exécution de plusieurs tâches, vérifie leurs dépendances, et affiche un rapport final de l'ordre d'exécution des tâches réussies.
using System;
using System.Collections.Generic;
// Déclaration du namespace pour organiser le projet
namespace GestionCrisesMode
{
    // Classe principale du programme
    class Program
    {
        static Dictionary<int, List<int>> dependencies = new Dictionary<int, List<int>>()
        {
            { 1, new List<int> { 2 } },           // Tâche 1 dépend de la tâche 2
            { 2, new List<int> { 3, 4 } },       // Tâche 2 dépend des tâches 3 et 4
            { 3, new List<int>() },             // Tâche 3 : aucune dépendance (peut s'exécuter librement)
            { 4, new List<int> { 5 } },        // Tâche 4 dépend de la tâche 5
            { 5, new List<int>() }            // Tâche 5 : aucune dépendance (peut s'exécuter librement)
        };
        // Liste des tâches déjà accomplies
        static List<int> completed = new List<int>();
        // Dictionnaire pour compter les tentatives de réessai par tâche
        static Dictionary<int, int> retries = new Dictionary<int, int>();

        // MÉTHODE 1 : VerifierDependances (Récursive)
        static bool VerifierDependances(int taskId)
        {
            // CAS DE BASE : si la tâche n'a aucune dépendance, elle peut s'exécuter
            if (dependencies[taskId].Count == 0)
            {
                Console.WriteLine($"Tâche {taskId} : Aucune dépendance ✓");
                return true;
            }
            Console.WriteLine($"Vérification des dépendances de la tâche {taskId}...");
            // APPEL RÉCURSIF : on vérifie chaque dépendance une par une
            foreach (var dep in dependencies[taskId])
            {
                // Si la dépendance n'est pas dans la liste des tâches accomplies
                // OU si ses propres dépendances ne sont pas vérifiées → BLOQUÉE
                if (!completed.Contains(dep) || !VerifierDependances(dep))
                {
                    Console.WriteLine($"Tâche {taskId} bloquée par {dep} ✗");
                    return false; // La tâche ne peut pas s'exécuter
                }
            }
            // Toutes les dépendances sont satisfaites
            return true;
        }
        // MÉTHODE 2 : GestionRetry
        static void GestionRetry(int taskId)
        {
            // Si la tâche n'a pas encore de compteur de réessai, on l'initialise à 0
            if (!retries.ContainsKey(taskId))
                retries[taskId] = 0;

            // Si la tâche n'a pas encore atteint 3 réessais → on réessaie
            if (retries[taskId] < 3)
            {
                retries[taskId]++;  // On incrémente le compteur
                Console.WriteLine($"Réessai #{retries[taskId]} pour la tâche {taskId}");
            }
            else
            {
                // Limite de 3 réessais atteinte → on abandonne la tâche
                Console.WriteLine($"Tâche {taskId} abandonnée après 3 réessais ❌");
            }
        }
        // MÉTHODE PRINCIPALE : Main
        static void Main()
        {
            Console.WriteLine("=== Démarrage de la Gestion de Projet en Mode Crise ===\n");
            // Liste pour mémoriser l'ordre d'exécution des tâches réussies
            List<int> order = new List<int>();
            // On simule l'exécution des tâches de 1 à 5
            for (int taskId = 1; taskId <= 5; taskId++)
            {
                Console.WriteLine($"--- Tentative d'exécution de la Tâche {taskId} ---");
                // On vérifie si toutes les dépendances de cette tâche sont accomplies
                if (VerifierDependances(taskId))
                {
                    //  Toutes les dépendances sont OK → on marque la tâche comme terminée
                    completed.Add(taskId);   // Ajout à la liste des tâches accomplies
                    order.Add(taskId);       // Ajout à l'ordre d'exécution
                    Console.WriteLine($"✅ Tâche {taskId} terminée avec succès !\n");
                }
                else
                {
                    //  Des dépendances manquent → on tente un réessai
                    GestionRetry(taskId);
                    Console.WriteLine();
                }
            }
            // AFFICHAGE DU RAPPORT FINAL
            Console.WriteLine("=== Rapport Final ===");

            if (order.Count > 0)
                // Affiche les tâches réussies séparées par " → "
                Console.WriteLine("Ordre d'exécution : " + string.Join(" → ", order));
            else
                Console.WriteLine("Aucune tâche n'a pu être exécutée.");

            Console.WriteLine("\nAppuyez sur une touche pour fermer...");
            Console.ReadKey();
        }
    }
}
