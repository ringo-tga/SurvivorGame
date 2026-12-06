using UnityEngine;

public class DebugStats : MonoBehaviour
{
    private int enemyCount;
    private float timer;
    private float fps;

    void Update()
    {
        fps = 1f / Time.unscaledDeltaTime;

        timer += Time.unscaledDeltaTime;
        if (timer >= 0.5f)
        {
            timer = 0f;
            enemyCount = GameObject.FindGameObjectsWithTag("Enemy").Length;
        }
    }

    void OnGUI()
    {
        GUI.Label(new Rect(10, 10, 400, 30),
            "Enemies: " + enemyCount + "   FPS: " + fps.ToString("F0"));
    }
}