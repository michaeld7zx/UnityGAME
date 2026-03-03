using UnityEngine;
using UnityEngine.UIElements;

public class seguir : MonoBehaviour
{
    public Transform player;
    public Vector3 distancia;
    void Update()
    {
        transform.position = player.position+distancia;
    }
}
