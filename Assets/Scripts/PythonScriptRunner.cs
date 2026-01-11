using UnityEngine;
using System.Diagnostics;
using System.IO;
using Debug = UnityEngine.Debug;

public class PythonScriptRunner : MonoBehaviour
{
    public string pythonScriptName;
    private void RunAuthScript()
    {
        Debug.Log("Нажимаю кнопку авторизации...");

        string pythonExe = "python";
        string script = pythonScriptName;

        if (!File.Exists(script))
        {
            Debug.LogError($"Скрипт {script} не найден!");
            return;
        }

        // Просто запускаем
        Process.Start(pythonExe, $"\"{Path.GetFullPath(script)}\"");

        Debug.Log("✅ Скрипт запущен в отдельном окне");
    }

    [ContextMenu("Запустить авторизуцию")]
    public void StartRunAuthScript()
    {
        RunAuthScript();
    }
}