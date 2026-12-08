using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GestionPartie : MonoBehaviour
{
    public int vies = 3;
    public float tempsRestant = 120f;
    public bool partieTerminee;

    // Nombre de colis par couleur : entre min et max (tiré au hasard à chaque partie)
    public int minParCouleur = 1;
    public int maxParCouleur = 4;

    public Generateur generateur;

    public Text texteVies;
    public Text texteTemps;
    public Text texteListe;
    public Text texteFin;

    int[] aLivrer;   // combien de colis de chaque couleur il faut livrer
    int[] livres;    // combien on en a déjà livré
    int derniereCouleur = -1;  // pour éviter deux fois la même couleur d'affilée

    void Start()
    {
        if (texteFin != null)
        {
            texteFin.text = "";
        }

        // La commande change à chaque partie
        int nombreCouleurs = generateur.couleurs.Length;
        aLivrer = new int[nombreCouleurs];
        livres = new int[nombreCouleurs];
        for (int i = 0; i < nombreCouleurs; i++)
        {
            aLivrer[i] = Random.Range(minParCouleur, maxParCouleur + 1);
        }

        generateur.CreerZones();
        NouveauColis();
        Afficher();
    }

    void Update()
    {
        if (partieTerminee)
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
            return;
        }

        tempsRestant = tempsRestant - Time.deltaTime;
        if (tempsRestant <= 0f)
        {
            tempsRestant = 0f;
            Terminer("Temps écoulé ! Perdu !\nAppuie sur R pour rejouer");
        }
        Afficher();
    }

    // Crée un colis d'une couleur qui reste à livrer
    void NouveauColis()
    {
        // On compte les couleurs encore à livrer, sauf la dernière utilisée
        bool eviterDerniere = true;
        int restantes = CompterCouleurs(eviterDerniere);

        // S'il ne reste que la dernière couleur, on a bien le droit de la reprendre
        if (restantes == 0)
        {
            eviterDerniere = false;
            restantes = CompterCouleurs(eviterDerniere);
        }

        // On en choisit une au hasard parmi elles
        int choix = Random.Range(0, restantes);
        for (int i = 0; i < aLivrer.Length; i++)
        {
            if (CouleurPossible(i, eviterDerniere))
            {
                if (choix == 0)
                {
                    derniereCouleur = i;
                    generateur.NouveauColis(i);
                    return;
                }
                choix = choix - 1;
            }
        }
    }

    int CompterCouleurs(bool eviterDerniere)
    {
        int nombre = 0;
        for (int i = 0; i < aLivrer.Length; i++)
        {
            if (CouleurPossible(i, eviterDerniere))
            {
                nombre = nombre + 1;
            }
        }
        return nombre;
    }

    bool CouleurPossible(int i, bool eviterDerniere)
    {
        if (livres[i] >= aLivrer[i])
        {
            return false;
        }
        if (eviterDerniere && i == derniereCouleur)
        {
            return false;
        }
        return true;
    }

    // Bonne zone
    public void Livrer(int numero)
    {
        if (partieTerminee)
        {
            return;
        }
        livres[numero] = livres[numero] + 1;
        Afficher();

        if (CommandeFinie())
        {
            Terminer("Gagné !\nAppuie sur R pour rejouer");
            return;
        }
        NouveauColis();
    }

    // Mauvaise zone : le colis est perdu et -1 vie
    public void MauvaiseZone()
    {
        if (partieTerminee)
        {
            return;
        }
        vies = vies - 1;
        Afficher();
        if (vies <= 0)
        {
            Terminer("Perdu !\nAppuie sur R pour rejouer");
            return;
        }
        NouveauColis();
    }

    bool CommandeFinie()
    {
        for (int i = 0; i < aLivrer.Length; i++)
        {
            if (livres[i] < aLivrer[i])
            {
                return false;
            }
        }
        return true;
    }

    void Terminer(string message)
    {
        partieTerminee = true;
        if (texteFin != null)
        {
            texteFin.text = message;
        }
    }

    void Afficher()
    {
        if (texteVies != null)
        {
            texteVies.text = "Vies : " + vies;
        }
        if (texteTemps != null)
        {
            texteTemps.text = "Temps : " + Mathf.CeilToInt(tempsRestant);
        }
        if (texteListe != null)
        {
            // Une ligne par couleur, par exemple "Rouge : 1 / 3"
            string liste = "Commande :";
            for (int i = 0; i < aLivrer.Length; i++)
            {
                liste = liste + "\n" + generateur.nomsCouleurs[i] + " : " + livres[i] + " / " + aLivrer[i];
                if (livres[i] >= aLivrer[i])
                {
                    liste = liste + "  OK";
                }
            }
            texteListe.text = liste;
        }
    }
}
