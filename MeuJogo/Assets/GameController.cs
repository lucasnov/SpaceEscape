using UnityEngine;

public static class GameController
{
    private static int health = 5;

    public static void Init()
    {
        health = 5;
    }

    public static bool gameOver()
    {
        return health <= 0;
    }

    public static void DecreaseHealth()
    {
        health--;
        Debug.Log("Health: " + health);
    }
}
