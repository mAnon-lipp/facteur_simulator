using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Joueur : MonoBehaviour
{
    Rigidbody corps;
    public float vitesse = 8f;
    public float forceSaut = 6f;
    public GestionPartie gestion;

    // Petit cube enfant du joueur, visible seulement quand il porte un colis
    public GameObject colisSurLeDos;
    bool porteColis = false;
    int couleurPortee = -1;

    void Start()
    {
        corps = GetComponent<Rigidbody>();
        if (colisSurLeDos != null)
        {
            colisSurLeDos.SetActive(false);
        }
    }

    void Update()
    {
        if (gestion != null && gestion.partieTerminee)
        {
            corps.linearVelocity = new Vector3(0f, corps.linearVelocity.y, 0f);
            return;
        }

        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 vitesseActuelle = corps.linearVelocity;
        vitesseActuelle.x = horizontal * vitesse;
        vitesseActuelle.z = vertical * vitesse;
        corps.linearVelocity = vitesseActuelle;

        Vector3 direction = new Vector3(horizontal, 0f, vertical);
        if (horizontal != 0f || vertical != 0f)
        {
            transform.rotation = Quaternion.LookRotation(direction);
        }

        // La capsule fait 2 de haut : le sol est à 1 sous son centre, 1.1 laisse une petite marge
        bool estAuSol = Physics.Raycast(transform.position, Vector3.down, 1.1f);

        if (Input.GetButtonDown("Jump") && estAuSol)
        {
            // On remet la vitesse verticale à 0 avant de sauter : le saut a toujours la même hauteur
            vitesseActuelle = corps.linearVelocity;
            vitesseActuelle.y = 0f;
            corps.linearVelocity = vitesseActuelle;
            corps.AddForce(Vector3.up * forceSaut, ForceMode.Impulse);
        }
    }

    void FixedUpdate()
    {
        // Gravité en plus quand il retombe : le saut est moins "flottant"
        if (corps.linearVelocity.y < 0f)
        {
            corps.AddForce(Vector3.down * 15f, ForceMode.Acceleration);
        }
    }

    void OnTriggerEnter(Collider autre)
    {
        if (gestion == null || gestion.partieTerminee)
        {
            return;
        }

        // Ramasser un colis (un seul à la fois)
        if (autre.CompareTag("Colis") && !porteColis)
        {
            porteColis = true;
            couleurPortee = autre.GetComponent<Couleur>().numero;
            if (colisSurLeDos != null)
            {
                colisSurLeDos.SetActive(true);
                // Le colis sur le dos prend la couleur du colis ramassé
                Color couleur = autre.GetComponent<Renderer>().material.color;
                colisSurLeDos.GetComponent<Renderer>().material.color = couleur;
            }
            Destroy(autre.gameObject);
        }

        // Livrer le colis dans la zone
        if (autre.CompareTag("Livraison") && porteColis)
        {
            int couleurZone = autre.GetComponent<Couleur>().numero;

            // Dans les deux cas, le colis quitte le dos du joueur
            porteColis = false;
            if (colisSurLeDos != null)
            {
                colisSurLeDos.SetActive(false);
            }

            if (couleurZone == couleurPortee)
            {
                // Bonne zone
                gestion.Livrer(couleurPortee);
            }
            else
            {
                // Mauvaise zone : BAM le colis disparaît et -1 vie
                gestion.MauvaiseZone();
            }
        }
    }
}
