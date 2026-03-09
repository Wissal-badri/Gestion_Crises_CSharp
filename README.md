# 🚨 Gestion de Projet en Mode Crise — C# .NET

> **Atelier Global 3.2** | ESTEM SDDI4 | Pr. MBIDA MOHAMED

---

## 📋 Description

Ce projet implémente un **système de gestion de tâches avec dépendances complexes** en C#.  
Il simule la gestion d'un projet d'entreprise en mode crise, où chaque tâche ne peut être accomplie que si toutes ses dépendances sont terminées.

---

## 🎯 Objectif

Maîtriser les concepts fondamentaux du C# :
- 📦 **Dictionnaires** — stockage des dépendances entre tâches
- 📋 **Listes** — suivi des tâches accomplies et de l'ordre d'exécution
- 🔁 **Récursivité** — vérification récursive des dépendances
- ⚙️ **Conditions** — logique de validation et de réessai

---

## 🏗️ Architecture du Projet

```
Gestion de projet en Mode Crise/
│
├── Gestion de projet en Mode Crise/
│   ├── Program.cs                  ← Code principal
│   └── Gestion de projet en Mode Crise.csproj
│
└── README.md
```

---

## ⚙️ Fonctionnement

### Dépendances des tâches

| Tâche | Dépend de | Statut possible |
|-------|-----------|-----------------|
| 1     | Tâche 2   | Bloquée si 2 non terminée |
| 2     | Tâches 3 et 4 | Bloquée si 3 ou 4 non terminée |
| 3     | *(aucune)* | S'exécute librement ✅ |
| 4     | Tâche 5   | Bloquée si 5 non terminée |
| 5     | *(aucune)* | S'exécute librement ✅ |

### Règles métier
- Une tâche **ne peut s'exécuter** que si toutes ses dépendances sont accomplies
- Les dépendances sont vérifiées **récursivement**
- Si une tâche est bloquée, elle entre dans un système de **réessai (max 3 fois)**
- Après 3 réessais, la tâche est **abandonnée**

---

## 💡 Composants Clés

### `VerifierDependances(int taskId)` — Récursive
```csharp
// Vérifie si toutes les dépendances d'une tâche sont satisfaites
// Retourne true si la tâche peut s'exécuter, false sinon
static bool VerifierDependances(int taskId)
```

### `GestionRetry(int taskId)`
```csharp
// Gère les tentatives de réessai (max 3 fois)
// Au-delà de 3 tentatives, la tâche est abandonnée
static void GestionRetry(int taskId)
```

---

## 📊 Exemple de Sortie

```
=== Démarrage de la Gestion de Projet en Mode Crise ===

--- Tentative d'exécution de la Tâche 1 ---
Vérification des dépendances de la tâche 1...
Tâche 1 bloquée par 2 ✗
Réessai #1 pour la tâche 1

--- Tentative d'exécution de la Tâche 2 ---
Vérification des dépendances de la tâche 2...
Tâche 2 bloquée par 3 ✗
Réessai #1 pour la tâche 2

--- Tentative d'exécution de la Tâche 3 ---
Tâche 3 : Aucune dépendance ✓
✅ Tâche 3 terminée avec succès !

--- Tentative d'exécution de la Tâche 4 ---
Vérification des dépendances de la tâche 4...
Tâche 4 bloquée par 5 ✗
Réessai #1 pour la tâche 4

--- Tentative d'exécution de la Tâche 5 ---
Tâche 5 : Aucune dépendance ✓
✅ Tâche 5 terminée avec succès !

=== Rapport Final ===
Ordre d'exécution : 3 → 5
```

---

## 🚀 Lancer le Projet

### Prérequis
- [.NET 8 SDK](https://dotnet.microsoft.com/download)

### Commandes

```bash
# Cloner le dépôt
git clone https://github.com/Wissal-badri/Gestion_Crises_CSharp.git

# Naviguer dans le dossier
cd "Gestion_Crises_CSharp/Gestion de projet en Mode Crise"

# Exécuter le projet
dotnet run
```

---

## 🛠️ Technologies

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)

---

## 📚 Concepts Utilisés

| Concept | Utilisation dans le projet |
|---------|---------------------------|
| `Dictionary<K,V>` | Stocker les dépendances de chaque tâche |
| `List<T>` | Suivre les tâches accomplies et l'ordre d'exécution |
| Récursivité | Vérifier les dépendances en chaîne |
| Conditions `if/else` | Décider si une tâche peut s'exécuter |
| Boucle `foreach` | Parcourir les dépendances |
| `string.Join()` | Afficher l'ordre d'exécution formaté |

---

## 👩‍💻 Auteur

**Wissal Badri** — ESTEM SDDI4  
Atelier réalisé dans le cadre du cours **C# .NET** | 2025-2026

---

*Encadré par : Pr. MBIDA MOHAMED*
