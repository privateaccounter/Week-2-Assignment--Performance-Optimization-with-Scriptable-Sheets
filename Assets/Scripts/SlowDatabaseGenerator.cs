#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;

public class SlowDatabaseGenerator : MonoBehaviour
{
#if UNITY_EDITOR
    [ContextMenu("Generate 10000 Enemies. Crash your crappy HP laptop.")]
    void Generate()
    {
        var db = AssetDatabase.LoadAssetAtPath<SlowEnemyDatabase>("Assets/SlowEnemyDatabase.asset");

        db.enemies.Clear();

        for (int i = 0; i < 10000; i++)
        {
            db.enemies.Add(new SlowEnemyDatabase.EnemyData
            {
                id = "Enemy_" + i,
                health = Random.Range(50, 200),
                damage = Random.Range(5, 20),
                speed = Random.Range(1f, 3f),
                description = "Fake enemy " + i
            });
        }

        EditorUtility.SetDirty(db);
        AssetDatabase.SaveAssets();
        Debug.Log("Generated 10k enemies.");
    }
#endif
}
