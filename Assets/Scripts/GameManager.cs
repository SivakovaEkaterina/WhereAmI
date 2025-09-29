using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameObject gameObjectFall;
    public GameObject gameObjectFall2;

    private void Start()
    {
        // Находим все объекты на сцене
        GameObject[] allObjects = FindObjectsOfType<GameObject>();

        // Фильтруем объекты по имени
        foreach (var obj in allObjects)
        {
            if (obj.name.Contains("Sphere"))
            {
                obj.SetActive(false);
            }
        }
        gameObjectFall.SetActive(false);
        gameObjectFall2.SetActive(false);
    }
}
