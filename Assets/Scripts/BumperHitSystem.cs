using JetBrains.Annotations;
using System;
using UnityEngine;

public class BumperHitSystem : MonoBehaviour
{
    [SerializeField] private int scorevalue = 100;
    public static event Action<string, int> OnBumperHit;
    private void OnCollisionEnter2D(Collision2D collision)
    {
        


        if(collision.gameObject.CompareTag("Ball"))
        {
            OnBumperHit?.Invoke(gameObject.tag, scorevalue);
        }
    }
}
