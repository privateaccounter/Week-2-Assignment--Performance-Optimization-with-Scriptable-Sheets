using UnityEngine;
using System.Collections.Generic;

#if UNITY_EDITOR
using UnityEditor;
#endif

[CreateAssetMenu(menuName = "Test/Slow Enemy Database")]
public class SlowEnemyDatabase : ScriptableObject
{
    [System.Serializable]
    public class EnemyData
    {
        public string id;
        public int health;
        public int damage;
        public float speed;
        public string description;
    }

    public List<EnemyData> enemies = new List<EnemyData>();

#if UNITY_EDITOR
    [ContextMenu("Generate 10,000 Enemies (Slow Model)")]
    private void Generate()
    {
        enemies.Clear();

        for (int i = 0; i < 10000; i++)
        {
            enemies.Add(new EnemyData
            {
                id = "Enemy_" + i,
                health = Random.Range(50, 200),
                damage = Random.Range(5, 20),
                speed = Random.Range(1f, 3f),
                description = "Slow enemy " + i
            });
        }

        EditorUtility.SetDirty(this);
        AssetDatabase.SaveAssets();

        Debug.Log("Generated 10,000 enemies. (Slow Model)");
    }
#endif
}
