using UnityEngine;

public class Generateur : MonoBehaviour
{
    public GameObject colis;          // prefab du colis
    public GameObject zone;           // prefab de la zone de livraison

    // Une couleur par zone
    public Color[] couleurs = { Color.red, Color.green, Color.yellow, Color.blue };
    public string[] nomsCouleurs = { "Rouge", "Vert", "Jaune", "Bleu" };

    // Les endroits de départ des zones (elles bougent ensuite)
    public Vector3[] placesZones = {
        new Vector3(-6f, 0.05f, 6f),
        new Vector3(6f, 0.05f, 6f),
        new Vector3(-6f, 0.05f, -1f),
        new Vector3(6f, 0.05f, -1f)
    };

    // Au début : toutes les zones en même temps, couleurs mélangées
    public void CreerZones()
    {
        for (int i = 0; i < placesZones.Length; i++)
        {
            int j = Random.Range(i, placesZones.Length);
            Vector3 temp = placesZones[i];
            placesZones[i] = placesZones[j];
            placesZones[j] = temp;
        }

        for (int i = 0; i < couleurs.Length; i++)
        {
            GameObject nouvelleZone = Instantiate(zone, placesZones[i], Quaternion.identity);
            nouvelleZone.GetComponent<Renderer>().material.color = couleurs[i];
            nouvelleZone.GetComponent<Couleur>().numero = i;
        }
    }

    // Crée un colis de la couleur demandée
    public void NouveauColis(int numero)
    {
        Vector3 position = new Vector3(Random.Range(-4f, 4f), 1f, Random.Range(-7f, -4f));

        GameObject nouveauColis = Instantiate(colis, position, Quaternion.identity);
        nouveauColis.GetComponent<Renderer>().material.color = couleurs[numero];
        nouveauColis.GetComponent<Couleur>().numero = numero;
    }
}
