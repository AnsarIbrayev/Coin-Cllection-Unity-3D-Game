using UnityEngine;

public class CoinScript1 : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        // Проверяем, что в монетку врезался объект с тегом Player
        if (other.CompareTag("Player"))
        {
            // Ищем скрипт игрока, чтобы добавить очки
            PlayerScript player = other.GetComponent<PlayerScript>();
            
            if (player != null)
            {
                player.AddCoin(1); // Добавляем 1
                Destroy(gameObject); // Удаляем монетку
            }
        }
    }
}