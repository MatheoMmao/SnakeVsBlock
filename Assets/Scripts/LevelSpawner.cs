using System;
using UnityEngine;

public class LevelSpawner : MonoBehaviour
{
    [Serializable]
    public class SpawnPattern
    {
        public GameObject prefab;
        public float size;
    }

    [SerializeField]
    Transform playerTransform;

    float LastBlockHeight = 7f;

    [SerializeField]
    float distanceToPlace = 50f;

    int maxLife = 2;

    [SerializeField]
    SpawnPattern[] pattern;

    public Color lowColor;
    public Color highColor;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SpawnBlocks();
    }

    private void SpawnBlocks()
    {
        while (LastBlockHeight - playerTransform.position.y < 50f)
        {
            int random = UnityEngine.Random.Range(0, pattern.Length);

            GameObject go = Instantiate(pattern[random].prefab, Vector3.zero + Vector3.up * LastBlockHeight, Quaternion.identity);

            foreach (var item in go.GetComponentsInChildren<Entity>())
            {
                item.life = UnityEngine.Random.Range(1, maxLife);

                item.GetComponentInChildren<MeshRenderer>().material.color = Color.Lerp(lowColor, highColor, (float)item.life/maxLife);
            }

            foreach (var item in go.GetComponentsInChildren<ExtraLife>())
            {
                item.extraLife = UnityEngine.Random.Range(1, maxLife);
            }

            LastBlockHeight += pattern[random].size;
            maxLife += (int)pattern[random].size;
        }
    }

    // Update is called once per frame
    void Update()
    {
        SpawnBlocks();
    }
}
