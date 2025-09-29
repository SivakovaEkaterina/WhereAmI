using System.Collections.Generic;
using UnityEngine;

// Перечисление для типов линий
public enum LineType
{
    RedCorridor,    // Красная линия - коридор
    GreenAuditoriumCorridor, // Зеленая линия - коридор-аудитория
    YellowAuditorium, //Жёдтая линия - аудитория
    BlueStairs      // Синяя линия - лестница
}

// Класс для настроек линии
[System.Serializable]
public class LineSettings
{
    public Color startColor;
    public Color endColor;
    public float startWidth;
    public float endWidth;
    public Material material; // Опционально: материал линии
}

// Статический класс с шаблонами линий
public static class LineTemplate
{
    // Статический словарь с настройками для каждого типа линии
    private static Dictionary<LineType, LineSettings> _templates = new Dictionary<LineType, LineSettings>()
    {
        {
            LineType.RedCorridor, new LineSettings
            {
                startColor = Color.red,
                endColor = Color.red,
                startWidth = 0.5f,
                endWidth = 0.5f,
                material = null // Можно задать материал
            }
        },
        {
            LineType.GreenAuditoriumCorridor, new LineSettings
            {
                startColor = Color.red,
                endColor = Color.green,
                startWidth = 0.5f,
                endWidth = 0.5f,
                material = null
            }
        },
        {
            LineType.BlueStairs, new LineSettings
            {
                startColor = Color.blue,
                endColor = Color.blue,
                startWidth = 0.5f,
                endWidth = 0.5f,
                material = null
            }
        },
        {
            LineType.YellowAuditorium, new LineSettings
            {
                startColor = Color.green,
                endColor = Color.yellow,
                startWidth = 0.5f,
                endWidth = 0.5f,
                material = null
            }
        }
    };

    // Метод для получения настроек линии по её типу
    public static LineSettings GetSettings(LineType lineType)
    {
        if (_templates.TryGetValue(lineType, out LineSettings settings))
        {
            return settings;
        }
        else
        {
            Debug.LogError($"Settings for line type {lineType} not found!");
            return new LineSettings(); // Возвращаем настройки по умолчанию
        }
    }
}