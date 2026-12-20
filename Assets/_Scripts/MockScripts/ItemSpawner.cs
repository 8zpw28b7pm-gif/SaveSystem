using UnityEngine;

namespace RF.MockScripts
{
    public class ItemSpawner : MonoBehaviour
    {
        [SerializeField] private GameObject[] items;
        [SerializeField] private int amountToSpawn = 5;
        [SerializeField] private float radius;


        private void Start()
        {
            for (int i = 0; i < amountToSpawn; i++)
            {
                int index = Random.Range(0, items.Length);
                GameObject spawnedItem = Instantiate(items[index]);
                Vector3 spawnPos = Random.insideUnitSphere * radius;
                spawnPos.y = 0;
                spawnedItem.transform.position = spawnPos;
            }
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(transform.position, radius);
        }
    }
}
