# CodeGuard AI - Auditeur Automatisé de Code & Sécurité (.NET & Gemini)

Une application d'analyse statique et de revue de code développée avec **.NET / Blazor Auto** et l'API **Google Gemini**. L'outil permet d'importer des fichiers C# par glisser-déposer afin de détecter automatiquement les failles de sécurité (OWASP), les goulots d'étranglement de performance et les violations des bonnes pratiques Clean Code.

![alt text](image.png)

---

## Aperçu des fonctionnalités

* **Importation intuitive (Drag & Drop) :** Zone de dépôt native combinée à `InputFile` permettant d'importer des fichiers `.cs`, `.razor` ou `.txt` avec validation stricte de la taille (max 512 Ko) et lecture asynchrone par flux (`StreamReader`).
* **Analyse structurée par IA (JSON Schema) :** Utilisation du mode *Structured Outputs* de Gemini (`gemini-3.5-flash-lite`) pour garantir une réponse JSON strictement conforme à un schéma prédéfini, directement désérialisable en objets C# fortement typés.
* **Scoring déterministe côté serveur :** Calcul d'un score de qualité sur 100 piloté par une logique métier C# selon la sévérité des anomalies relevées (*Critique*, *Majeure*, *Mineure*).
* **Rapport interactif et refactoring :** Filtrage dynamique des anomalies par niveau de sévérité, affichage des corrections ligne par ligne, et génération d'une version complète et sécurisée du code source.

---

## Architecture Technique

Ce projet s'appuie sur une architecture découplée en trois couches tirant parti du mode de rendu hybride **Blazor Web App (`InteractiveAuto`)** :

1. **`BL_CodeGuardAI.Server` (ASP.NET Core) :**
   * Expose une API REST sécurisée via des contrôleurs MVC (`AuditController`).
   * Implémente `ServerAuditService` pour orchestrer les requêtes vers l'API Google AI Studio avec `responseSchema` et appliquer les règles métier de calcul de score.
   * Protège la clé API côté serveur via la configuration ASP.NET Core (`appsettings.Development.json`).
2. **`BL_CodeGuardAI.Client` (Blazor WebAssembly) :**
   * Gère l'interface utilisateur réactive (Bootstrap 5), le filtrage en mémoire des résultats et la lecture sécurisée des fichiers côté navigateur.
3. **`BL_CodeGuardAI.Shared` :**
   * Centralise les modèles de données (`AuditRequest`, `AuditReport`, `CodeIssue`) et le contrat d'interface `IAuditService`.
   * Assure l'injection de dépendances polymorphe entre le rendu serveur initial et l'exécution WebAssembly côté client.

---

## Stack Technique

* **Framework :** .NET / Blazor Web App (`InteractiveAuto`)
* **Intelligence Artificielle :** API REST Google Gemini (`gemini-3.5-flash-lite`) avec *Structured Outputs* (`responseMimeType: "application/json"`)
* **Sérialisation & Réseau :** `System.Text.Json`, `IHttpClientFactory`, ASP.NET Core Web API Controllers
* **Frontend :** Bootstrap 5, Blazor `InputFile` Stream API

---

## Installation et Configuration Locale

### Prérequis
* [.NET SDK](https://microsoft.com) (version 8.0 ou supérieure)
* Une clé API gratuite générée depuis [Google AI Studio](https://google.com)

### Étapes de lancement
1. **Cloner le dépôt :**
   ```bash
   git clone https://github.com
   cd BL_CodeGuardAI
   ```

2. **Configurer la clé API Gemini :**
   Dans le projet serveur (`BL_CodeGuardAI.Server`), ajoutez votre clé dans le fichier `appsettings.Development.json` (exclu du contrôle de source Git) :
   ```json
   {
     "Gemini": {
       "ApiKey": "VOTRE_CLE_API_GEMINI"
     }
   }
   ```

3. **Démarrer l'application :**
   ```bash
   dotnet run --project BL_CodeGuardAI.Server
   ```
   Ouvrez votre navigateur à l'adresse locale affichée dans la console et naviguez vers `/code-auditor`.

---

## Pistes d'évolution
* Intégration directe avec l'API GitHub pour auditer une Pull Request ou un fichier brut via son URL.
* Ajout d'un comparateur visuel côte à côte (*Diff Viewer*) entre le code original et le code refactorisé.
* Exportation du rapport d'audit complet au format PDF ou Markdown pour archivage CI/CD.
