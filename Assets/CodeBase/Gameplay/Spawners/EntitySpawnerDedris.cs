using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Common;

namespace SpaceShooter
{
    public class EntitySpawnerDedris : MonoBehaviour
    {
        [SerializeField] private Destructible[] m_DebrisPrefabs;

        [SerializeField] private CircleArea m_Area;

        [SerializeField] private int m_NumDebris;

        [SerializeField] private float m_RandomSpeed;
        private GameObject Debris;
        [SerializeField]private int m_SpawnDebrisFragmentAmount;
        private void Start()
        {
            for(int i =0; i < m_NumDebris; i++)
            {
                SpawnDebris();
            }
        }

        private void SpawnDebris()
        {
            int index = Random.Range(0, m_DebrisPrefabs.Length);

            GameObject debris = Instantiate(m_DebrisPrefabs[index].gameObject);

            debris.transform.position = m_Area.GetRandomInsideZono();
            debris.GetComponent<Destructible>().EventOnDeath.AddListener(OnDebrisDead);

            Rigidbody2D rb = debris.GetComponent<Rigidbody2D>();

            if(rb != null && m_RandomSpeed > 0)
            {
                rb.velocity = (Vector2)UnityEngine.Random.insideUnitSphere * m_RandomSpeed;
            }

        }
        private void SpawnDebrisFragment(Vector3 pos)
        {
            int index = Random.Range(0, m_DebrisPrefabs.Length);

            GameObject DebrisFragment = Instantiate(m_DebrisPrefabs[index].gameObject);
            DebrisFragment.transform.position = pos;
            DebrisFragment.transform.localScale = new Vector3(0.50f, 0.50f, 0.50f);

            Rigidbody2D rigidbody = DebrisFragment.GetComponent<Rigidbody2D>();

            if (rigidbody != null && m_RandomSpeed > 0)
            {
                rigidbody.velocity = (Vector2)Random.insideUnitSphere * m_RandomSpeed;
            }
        }
        private void OnDebrisDead(Vector3 pos)
        {
            for (int i = 0; i < m_SpawnDebrisFragmentAmount; i++)
            {
                SpawnDebrisFragment(pos);
            }
            SpawnDebris();
        }
    }
}

