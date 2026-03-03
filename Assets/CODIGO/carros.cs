using UnityEngine;

public class carros : MonoBehaviour
{
    public Rigidbody carro;
    void Update()
    {
        carro.AddForce(0, 0, -4);
    }
}
