using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UserMarkerData : MonoBehaviour
{
    public static List<ConnectedMarker> userMarkers = new List<ConnectedMarker>();

    // Метод для обновления списка пользователя
    public static void UpdateMarkers(List<ConnectedMarker> adminMarkers)
    {
        userMarkers.Clear();
        userMarkers.AddRange(adminMarkers);
    }
}
