using UnityEngine;

public class mover : MonoBehaviour
{

    [SerializeField] float moveSpeed = 10f;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PrintInstrucao();
    }

    // Update is called once per frame
    void Update()
    {
        MovimentoPlayer();   
    }

    void PrintInstrucao()
    {
        Debug.Log("Bem vindo ao jogo!");
        Debug.Log("Mova usando as setas ou o wasd");
        Debug.Log("Não esbarre nos objetos");
    }

    void MovimentoPlayer()
    {
        float xValor = Input.GetAxis("Horizontal") * (Time.deltaTime * moveSpeed);
        float yValor = 0f;
        float zValor = Input.GetAxis("Vertical") * (Time.deltaTime * moveSpeed);

        transform.Translate(xValor, yValor, zValor);
    }

}
