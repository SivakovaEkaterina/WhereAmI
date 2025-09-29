using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

[CustomPropertyDrawer(typeof(ConnectedMarker))]
public class ConnectedMarkerEditor : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        // Отображаем стандартный заголовок
        EditorGUI.BeginProperty(position, label, property);

        // Получаем свойства
        SerializedProperty startMarker = property.FindPropertyRelative("startMarker");
        SerializedProperty endMarker = property.FindPropertyRelative("endMarker");
        SerializedProperty distance = property.FindPropertyRelative("distance");
        SerializedProperty travelTime = property.FindPropertyRelative("travelTime");
        SerializedProperty lineType = property.FindPropertyRelative("lineType");

        // Отступ для вложенных свойств
        position = EditorGUI.PrefixLabel(position, GUIUtility.GetControlID(FocusType.Passive), label);
        int indent = EditorGUI.indentLevel;
        EditorGUI.indentLevel = 0;

        // Поля для редактирования
        Rect startMarkerRect = new Rect(position.x, position.y, position.width, 16);
        Rect endMarkerRect = new Rect(position.x, position.y + 20, position.width, 16);
        Rect distanceRect = new Rect(position.x, position.y + 40, position.width, 16);
        Rect travelTimeRect = new Rect(position.x, position.y + 60, position.width, 16);
        Rect lineTypeRect = new Rect(position.x, position.y + 80, position.width, 16);

        EditorGUI.PropertyField(startMarkerRect, startMarker);
        EditorGUI.PropertyField(endMarkerRect, endMarker);
        EditorGUI.PropertyField(distanceRect, distance);
        EditorGUI.PropertyField(travelTimeRect, travelTime);
        EditorGUI.PropertyField(lineTypeRect, lineType);

        // Восстанавливаем отступ
        EditorGUI.indentLevel = indent;

        EditorGUI.EndProperty();
    }

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        // Высота для всех полей
        return 100; // 5 строк по 20 пикселей
    }
}