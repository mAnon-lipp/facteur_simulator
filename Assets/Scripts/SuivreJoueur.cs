using UnityEngine;

public class SuivreJoueur : MonoBehaviour
{
    public Transform cible;
    public Vector3 decalage = new Vector3 (0f, 10f, -8f);
    public float douceur = 0.5f;

    void LateUpdate()
    {
        if (cible == null)
        {
            return;
        }
        
        Vector3 voulu = cible.TransformPoint(decalage);
        transform.position = Vector3.Lerp(
            transform.position,
            voulu,
            douceur * Time.deltaTime
        );
        transform.LookAt(cible);
    }
}
