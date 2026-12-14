<div align="center">

# MediCommande

**Gestion des commandes de médicaments pour le laboratoire GSB**

Application de bureau Windows avec un espace **praticien** pour commander et un espace **responsable** pour traiter les commandes.

<br>

![C#](https://img.shields.io/badge/C%23-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![.NET Framework](https://img.shields.io/badge/.NET_Framework-4.7.2-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![WinForms](https://img.shields.io/badge/WinForms-0078D4?style=for-the-badge&logo=windows&logoColor=white)
![MySQL](https://img.shields.io/badge/MySQL-4479A1?style=for-the-badge&logo=mysql&logoColor=white)

![MySql.Data](https://img.shields.io/badge/MySql.Data-26.7.0-4479A1?style=flat-square)
![bcrypt](https://img.shields.io/badge/mots_de_passe-bcrypt-2E7D32?style=flat-square)
![SQL](https://img.shields.io/badge/requêtes-paramétrées-2E7D32?style=flat-square)
![BTS SIO](https://img.shields.io/badge/BTS_SIO-SLAM-0B6E79?style=flat-square)
![AP3-4](https://img.shields.io/badge/AP3--4-Mission_1-0B6E79?style=flat-square)

</div>

---

## Sommaire

- [Présentation](#présentation)
- [Fonctionnalités](#fonctionnalités)
- [Cycle de vie d'une commande](#cycle-de-vie-dune-commande)
- [Architecture](#architecture)
- [Sécurité](#sécurité)
- [Base de données](#base-de-données)
- [Installation](#installation)
- [Structure du projet](#structure-du-projet)
- [Auteur](#auteur)

---

## Présentation

Galaxy Swiss Bourdin (GSB) est le laboratoire pharmaceutique fictif qui sert de fil rouge en BTS SIO.
MediCommande répond à un besoin simple : permettre aux **praticiens** de commander des médicaments en ligne, et aux **responsables** de suivre et de traiter ces commandes, avec un stock toujours à jour.

> Projet réalisé pour la **Mission 1 de l'AP3-4** (Ateliers de professionnalisation), BTS SIO option SLAM, lycée Henri Wallon, Valenciennes.

<!-- À FAIRE : ajouter des captures dans docs/ puis décommenter
<p align="center">
  <img src="docs/connexion.png" width="32%">
  <img src="docs/praticien.png" width="32%">
  <img src="docs/responsable.png" width="32%">
</p>
-->

---

## Fonctionnalités

### Connexion
- Authentification par identifiant et mot de passe
- Redirection automatique vers l'espace **praticien** ou **responsable** selon le rôle
- Message clair si la base de données est injoignable

### Espace praticien
- Catalogue des médicaments avec **prix** et **stock disponible**
- **Panier** : ajout et retrait de produits, total calculé en euros
- **Réservation du stock** dès l'ajout au panier : un produit mis au panier ne peut pas être pris par un autre praticien
- Message d'alerte si le stock est insuffisant
- **Expiration du panier après 2 heures** : les produits non validés reviennent automatiquement en stock
- Validation du panier, qui envoie la commande au responsable

### Espace responsable
- Liste de toutes les commandes avec praticien, médicament, quantité, date et statut
- **Filtres** : toutes, en cours, terminées
- **Accepter** ou **refuser** une commande en cours
- Confirmation avant un refus, et **remise en stock** automatique des produits refusés
- Mise en couleur des commandes selon leur statut

---

## Cycle de vie d'une commande

```mermaid
stateDiagram-v2
    direction LR
    state "panier" as panier
    state "en cours" as en_cours
    state "validée" as validee
    state "refusée" as refusee

    [*] --> panier : ajout, stock réservé
    panier --> [*] : retrait ou 2 h écoulées, stock rendu
    panier --> en_cours : le praticien valide
    en_cours --> validee : le responsable accepte
    en_cours --> refusee : le responsable refuse, stock rendu
```

| Statut | Visible par | Effet sur le stock |
|---|---|---|
| `panier` | le praticien uniquement | stock réservé |
| `en cours` | praticien et responsable | stock réservé |
| `validée` | praticien et responsable | stock consommé |
| `refusée` | praticien et responsable | stock rendu |

---

## Architecture

L'application sépare clairement l'interface et l'accès aux données :

```mermaid
flowchart LR
    A[FormConnexion] --> D[(BaseDeDonnees)]
    B[FormPraticien] --> D
    C[FormResponsable] --> D
    D --> E[(MySQL<br>gsb_praticien)]
    D -. renvoie .-> M[Utilisateur<br>Medicament<br>Commande]
```

- **Les formulaires ne contiennent aucune requête SQL.** Ils manipulent uniquement des objets métier (`Utilisateur`, `Medicament`, `Commande`).
- **Toutes les requêtes sont centralisées** dans la classe `BaseDeDonnees`, ce qui rend le code simple à lire et à faire évoluer.

---

## Sécurité

| Risque | Protection mise en place |
|---|---|
| Injection SQL | Toutes les requêtes utilisent des **paramètres** (`@login`, `@id`…), jamais de concaténation de saisie utilisateur |
| Vol de mots de passe | Mots de passe stockés **hachés en bcrypt** et vérifiés côté C# avec BouncyCastle |
| Survente du stock | Réservation **atomique** : `UPDATE … WHERE stock >= @qte` échoue si le stock ne suffit pas |
| Double traitement | Une commande ne peut être acceptée ou refusée que si elle est encore `en cours` |

---

## Base de données

Base **`gsb_praticien`** sur MySQL, trois tables :

| Table | Colonnes principales |
|---|---|
| `utilisateur` | `id`, `login`, `mdp` (hash bcrypt), `role` |
| `medicament` | `id`, `designation`, `prix`, `stock` |
| `commande` | `id_commande`, `id_utilisateur`, `id_medicament`, `quantite`, `date_commande`, `statut` |

---

## Installation

### Prérequis

![Windows](https://img.shields.io/badge/Windows-0078D4?style=flat-square&logo=windows&logoColor=white)
![Visual Studio](https://img.shields.io/badge/Visual_Studio-5C2D91?style=flat-square&logo=visualstudio&logoColor=white)
![MySQL](https://img.shields.io/badge/MySQL_ou_WampServer-4479A1?style=flat-square&logo=mysql&logoColor=white)

- Visual Studio avec la charge de travail **Développement .NET Desktop** (.NET Framework 4.7.2)
- Un serveur **MySQL** (WampServer, XAMPP ou serveur de l'établissement)

### Étapes

1. **Cloner le dépôt**
   ```bash
   git clone https://github.com/l-lienard/MediCommande.git
   ```

2. **Préparer la base `gsb_praticien`**
   - importer d'abord les tables `utilisateur` et `medicament`
   - puis lancer `GsbVille/script_commande.sql` (dans phpMyAdmin, onglet SQL) pour créer la table `commande`

3. **Configurer la connexion** : copier `GsbVille/connexion.config.example` en `GsbVille/connexion.config`, puis renseigner vos accès
   ```xml
   <connectionStrings>
     <add name="gsb" connectionString="server=localhost;port=3306;database=gsb_praticien;uid=VOTRE_UTILISATEUR;pwd=VOTRE_MOT_DE_PASSE" />
   </connectionStrings>
   ```
   > `connexion.config` est ignoré par Git : les identifiants ne sont jamais publiés.

4. **Ouvrir `GsbVille.sln`** dans Visual Studio. Les paquets NuGet (`MySql.Data`) se restaurent automatiquement.

5. **Lancer** avec <kbd>F5</kbd>.

<!-- À FAIRE : comptes de test
### Comptes de test

| Rôle | Identifiant | Mot de passe |
|---|---|---|
| Praticien | `...` | `...` |
| Responsable | `...` | `...` |
-->

---

## Structure du projet

```
MediCommande/
├── GsbVille.sln
└── GsbVille/
    ├── Program.cs                  Point d'entrée
    ├── BaseDeDonnees.cs            Toutes les requêtes SQL
    ├── Utilisateur.cs              Modèle : utilisateur connecté
    ├── Medicament.cs               Modèle : médicament
    ├── Commande.cs                 Modèle : ligne de commande
    ├── FormConnexion.cs            Écran de connexion
    ├── FormPraticien.cs            Catalogue et panier
    ├── FormResponsable.cs          Traitement des commandes
    ├── script_commande.sql         Création de la table commande
    ├── App.config                  Configuration
    └── packages.config             Dépendances NuGet
```

---

## Compétences BTS SIO mobilisées

![Mode projet](https://img.shields.io/badge/Travailler_en_mode_projet-14181F?style=flat-square)
![Service](https://img.shields.io/badge/Mettre_à_disposition_un_service_informatique-14181F?style=flat-square)

---

## Auteur

<div align="center">

**Lorenzo Lienard** · BTS SIO option SLAM

[![GitHub](https://img.shields.io/badge/GitHub-l--lienard-181717?style=for-the-badge&logo=github&logoColor=white)](https://github.com/l-lienard)
[![LinkedIn](https://img.shields.io/badge/LinkedIn-Lorenzo_Lienard-0A66C2?style=for-the-badge&logo=linkedin&logoColor=white)](https://www.linkedin.com/in/lorenzo-lienard-208082404/)

</div>
