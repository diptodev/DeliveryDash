using UnityEngine;

public class Delivery : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
   
    bool hasPackage;
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Package") && !hasPackage)
        {
            Debug.Log("Package picked up");
            hasPackage=true;
            GetComponent<ParticleSystem>().Play();
            Destroy(collision.gameObject,0.5f);
        }
        if (collision.CompareTag("Customer") && hasPackage)
        {
            Debug.Log("Packaged hasbeen deliverd to customer");
            hasPackage=false;
            GetComponent<ParticleSystem>().Stop();
            Destroy(collision.gameObject,0.2f);
        }
    }
  
}
