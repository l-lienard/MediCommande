-- Script à lancer une fois sur la base gsb_praticien (phpMyAdmin > SQL)
-- Il crée la table commande si elle n'existe pas encore.
-- On suppose que les tables utilisateur (id, login, mdp, role)
-- et medicament (id, designation, prix, stock) viennent de medicament.sql.

CREATE TABLE IF NOT EXISTS commande (
    id_commande    INT AUTO_INCREMENT PRIMARY KEY,
    id_utilisateur INT NOT NULL,
    id_medicament  INT NOT NULL,
    quantite       INT NOT NULL,
    date_commande  DATETIME NOT NULL,
    -- 'panier', 'en cours', 'validée' ou 'refusée'
    statut         VARCHAR(20) NOT NULL DEFAULT 'panier',
    FOREIGN KEY (id_utilisateur) REFERENCES utilisateur(id),
    FOREIGN KEY (id_medicament) REFERENCES medicament(id)
);

-- Si la table commande existait déjà avec un statut en ENUM,
-- cette ligne permet d'accepter le nouveau statut 'panier' :
ALTER TABLE commande MODIFY statut VARCHAR(20) NOT NULL DEFAULT 'panier';
