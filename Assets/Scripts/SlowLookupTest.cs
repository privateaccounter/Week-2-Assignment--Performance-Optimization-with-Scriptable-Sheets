using UnityEngine;
using System.Diagnostics;

public class SlowLookupTest : MonoBehaviour
{
    public SlowEnemyDatabase slowDB;

    void Start()
    {
        Stopwatch sw = new Stopwatch();
        sw.Start();

        //Peform my lookups! Please work bad so that I can figure out how to fix you
        for (int i = 0; i < 1000; i++)
        {
            string target = "Enemy_" + Random.Range(0, 10000);
            var result = slowDB.enemies.Find(e => e.id == target);
        }

        sw.Stop();
        UnityEngine.Debug.Log("Slow lookup time: " + sw.ElapsedMilliseconds + "ms");
    }
}
