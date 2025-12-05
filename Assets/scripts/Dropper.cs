using UnityEngine;

public class Dropper : MonoBehaviour
{
    [SerializeField] float tempoParaCair = 2f;

    MeshRenderer minhaMeshRenderer;

    Rigidbody meuRigidbody;

    private void Start()
    {
        minhaMeshRenderer = GetComponent<MeshRenderer>();
        meuRigidbody = GetComponent<Rigidbody>();

        minhaMeshRenderer.enabled = false;
        meuRigidbody.useGravity = false;
    }

    void Update()
    {
        if (Time.time > tempoParaCair)
        {
            
            minhaMeshRenderer.enabled=true;
            meuRigidbody.useGravity=true;
        }
    }
}
