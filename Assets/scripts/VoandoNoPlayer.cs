using UnityEngine;

public class VoandoNoPlayer : MonoBehaviour
{
    [SerializeField] Transform player;
    Vector3 playerPosition;

    [SerializeField] float velocidadeProj = 1f;

    void Awake()
    {
        gameObject.SetActive(false);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        playerPosition = player.transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        MovimentacaoParaPlayer();
        DestruirAoEncontrar();

    }

    void MovimentacaoParaPlayer()
    {
        transform.position = Vector3.MoveTowards(transform.position, playerPosition, Time.deltaTime * velocidadeProj);
    }

    void DestruirAoEncontrar()
    {
        if (transform.position == playerPosition) 
        {
            Destroy(gameObject);
        }

    }
}
