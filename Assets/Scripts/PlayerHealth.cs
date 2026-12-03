using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int HP = 3;

    public void DecreaseHP()
    {
        HP--;
        if (HP <= 0)
        {
            GameManager.Instance.EndGame(false);
        }
    }
}