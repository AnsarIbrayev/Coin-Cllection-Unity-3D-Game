using UnityEngine;

public class CoinScript2 : MonoBehaviour
{
    public int penalty = 1;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<PlayerScript>().AddCoin(-penalty);
        }
    }
}