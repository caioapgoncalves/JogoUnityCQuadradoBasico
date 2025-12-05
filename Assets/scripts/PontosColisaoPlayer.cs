using UnityEngine;

public class PontosColisaoPlayer : MonoBehaviour
{
    int batidas = 0;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag != "Hit")
        {
            batidas++;
            Debug.Log("Voce bateu em alguma coisa essa quantidade: " + batidas);
        }

        
    }

}
