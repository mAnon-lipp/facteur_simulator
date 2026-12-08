using UnityEngine;

// La zone glisse vers un point au hasard, puis en choisit un autre.
public class ZoneMobile : MonoBehaviour
{
    public float vitesse = 2f;
    public float demiTaille = 7f;

    Vector3 cible;

    void Start()
    {
        ChoisirCible();
    }

    void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, cible, vitesse * Time.deltaTime);

        if (Vector3.Distance(transform.position, cible) < 0.1f)
        {
            ChoisirCible();
        }
    }

    void ChoisirCible()
    {
        cible = new Vector3(
            Random.Range(-demiTaille, demiTaille),
            transform.position.y,
            Random.Range(-demiTaille, demiTaille)
        );
    }
}
