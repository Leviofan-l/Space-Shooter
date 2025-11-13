using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Common;

namespace SpaceShooter
{
    public class CollisionDamageApplicatior : MonoBehaviour
    {
        public static string IgnorTag = "WorldBoundary";

        [SerializeField] private float m_VelocityDamageModfier;
        [SerializeField] private float m_DamageConstant;
        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.transform.tag == IgnorTag) return;

            var destructible = transform.root.GetComponent<Destructible>();

            if(destructible != null)
            {
                destructible.AppliDamage((int)m_DamageConstant +
                                         (int)(m_VelocityDamageModfier * collision.relativeVelocity.magnitude));
            }

    
        }
    }
}

