using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class CameraPointsDataSaver : EditorWindow
{
    private CameraPointData _points;
    private List<Transform> _transforms = new List<Transform>();
    private Rect _dropArea;
    private Vector2 _scrollPosition;

    [MenuItem("Tools/Camera Points Data Saver")]
    public static void ShowWindow()
    {
        GetWindow<CameraPointsDataSaver>("Camera Points Data Saver");
    }

    private void OnGUI()
    {
        EditorGUILayout.Space(5);
        _scrollPosition = EditorGUILayout.BeginScrollView(_scrollPosition);
        EditorGUILayout.BeginVertical(EditorStyles.helpBox);
        EditorGUILayout.LabelField("Points", EditorStyles.boldLabel);

        CreateDropArea();
        DrawTransformsList();
        EditorGUILayout.Space(10);

        EditorGUILayout.EndVertical();

        GUILayout.FlexibleSpace();
        EditorGUILayout.EndScrollView();
        EditorGUILayout.Space(30);

        EditorGUILayout.LabelField("Data List", EditorStyles.boldLabel);
        _points = (CameraPointData)EditorGUILayout.ObjectField("Points Data SO", _points, typeof(CameraPointData),
            true);

        EditorGUILayout.Space(30);
        EditorGUILayout.BeginHorizontal();
        GUILayout.FlexibleSpace();

        if (GUILayout.Button("Add Points", GUILayout.Width(120), GUILayout.Height(30)))
        {
            AddPointsToList();
        }

        EditorGUILayout.Space(20);

        if (GUILayout.Button("Clear Points In Data", GUILayout.Width(120), GUILayout.Height(30)))
        {
            ClearPoints();
        }
        
        EditorGUILayout.Space(20);

        if (GUILayout.Button("Clear Points List", GUILayout.Width(120), GUILayout.Height(30)))
        {
            ClearTransformsList();
        }

        GUILayout.FlexibleSpace();
        EditorGUILayout.EndHorizontal();
        EditorGUILayout.Space(20);
    }

    private void CreateDropArea()
    {
        GUILayout.BeginHorizontal();
        GUILayout.FlexibleSpace();
        _dropArea = GUILayoutUtility.GetRect(30, 20, GUILayout.ExpandWidth(true));
        GUIStyle style = new GUIStyle(GUI.skin.box);
        GUI.Label(_dropArea, "0", EditorStyles.boldLabel);
        GUI.Box(_dropArea, "", style);
        GUILayout.EndHorizontal();

        EditorGUILayout.Space(10);

        HandleDragAndDrop();
    }

    private void AddPointsToList()
    {
        if (_points.points == null)
            _points.points = new List<CameraPoint>();

        foreach (Transform point in _transforms)
        {
            _points.points.Add(new CameraPoint());
            _points.points[_points.points.Count - 1].initialPosition = point.localPosition;
            _points.points[_points.points.Count - 1].initialRotation = point.localEulerAngles;
        }
    }

    private void HandleDragAndDrop()
    {
        Event evt = Event.current;

        if (!_dropArea.Contains(evt.mousePosition))
            return;

        DragAndDrop.visualMode = DragAndDropVisualMode.Copy;

        switch (evt.type)
        {
            case EventType.DragUpdated:
                break;
            case EventType.DragPerform:
                DragAndDrop.AcceptDrag();

                foreach (Object dragged_object in DragAndDrop.objectReferences)
                {
                    if (dragged_object is GameObject gameObject)
                    {
                        _transforms.Add(gameObject.transform);
                    }
                }

                evt.Use();

                break;
        }
    }

    private void DrawTransformsList()
    {
        if (_transforms.Count == 0)
            return;

        for (int i = 0; i < _transforms.Count; i++)
        {
            GUILayout.BeginVertical();
            EditorGUILayout.ObjectField(_transforms[i], typeof(Transform), false);
            GUILayout.Space(10);
            GUILayout.EndVertical();
        }
    }

    private void ClearTransformsList()
    {
        _transforms.Clear();
    }

    private void ClearPoints()
    {
        _points.points.Clear();
    }
}