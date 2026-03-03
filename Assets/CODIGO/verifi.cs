using UnityEngine;

public class verifi : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnCollisionEnter(Collision quem)
    {
       
        if (quem.collider.tag == "obst") {
                    transform.localScale += new Vector3(0.1f,0.1f,0.1f);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
