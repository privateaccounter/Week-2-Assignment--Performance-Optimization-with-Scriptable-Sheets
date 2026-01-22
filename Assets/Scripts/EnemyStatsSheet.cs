using UnityEngine;
using System.Collections.Generic;

#if UNITY_EDITOR
using UnityEditor;
#endif

[CreateAssetMenu(menuName = "Sheets/Enemy Stats Sheet")]
public class EnemyStatsSheet : ScriptableObject
{
    [System.Serializable]
    public class EnemyRow
    {
        public string id;
        public int health;
        public int damage;
        public float speed;
        public string description;
    }

    public List<EnemyRow> rows = new List<EnemyRow>();
    private Dictionary<string, EnemyRow> lookup;

    void OnEnable()
    {
        lookup = new Dictionary<string, EnemyRow>();

        foreach (var row in rows)
        {
            if (!lookup.ContainsKey(row.id))
            {
                lookup.Add(row.id, row);
            }
        }
    }

    public EnemyRow GetById(string id)
    {
        lookup.TryGetValue(id, out var result);
        return result;
    }

#if UNITY_EDITOR
    [ContextMenu("Generate 10,000 Enemies (Fast Model)")]
    private void Generate()
    {
        rows.Clear();

        for (int i = 0; i < 10000; i++)
        {
            rows.Add(new EnemyRow
            {
                id = "Enemy_" + i,
                health = Random.Range(50, 200),
                damage = Random.Range(5, 25),
                speed = Random.Range(0.5f, 3f),
                description = "Fast enemy " + i
            });
        }

        EditorUtility.SetDirty(this);
        AssetDatabase.SaveAssets();

        Debug.Log("Generated 10,000 enemies. (Fast Model)");
    }
#endif
}
