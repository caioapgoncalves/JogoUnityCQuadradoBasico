using UnityEngine;

public class Rodando : MonoBehaviour
{
    [SerializeField] float xAngulo = 0f;
    [SerializeField] float yAngulo = 1f;
    [SerializeField] float zAngulo = 0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(xAngulo, yAngulo, zAngulo);
    }
}
