using UnityEngine;
using System.Diagnostics;

public class FastLookupTest : MonoBehaviour
{
    public EnemyStatsSheet sheet;

    void Start()
    {
        if (sheet == null)
        {
            UnityEngine.Debug.LogError("This should not appear I think but in the case it does dont crash");
            return;
        }

        Stopwatch sw = new Stopwatch();
        sw.Start();

        //the power of dictionary
        for (int i = 0; i < 1000; i++)
        {
            string target = "Enemy_" + Random.Range(0, 10000);
            var result = sheet.GetById(target);
        }

        sw.Stop();

        UnityEngine.Debug.Log("Fast lookup time: " + sw.ElapsedMilliseconds + " ms");
    }
}
