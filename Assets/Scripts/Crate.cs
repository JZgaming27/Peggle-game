using System.Threading;
using UnityEngine;

public class Crate : MonoBehaviour
{
    public int aantalhits = 3;
    public int puntenwaard = 10;
    
    void Start()
    {
        
    }

    void Update()
    {
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ball"))
        {
            aantalhits--;
            if (aantalhits == 0)
            {
                ScoreManager.Instance.AddScore(puntenwaard);
            }
        }
       
    }

    
    
}
