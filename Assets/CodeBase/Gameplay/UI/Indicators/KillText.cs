using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceShooter
{
    public class KillText : MonoBehaviour
    {
        [SerializeField] private Text m_Text;

        private int lastNumKill;

        private void Update()
        {
            int numKills = Player.Instance.NumKills;

            if (lastNumKill != numKills)
            {
                m_Text.text = "Kills : " + numKills.ToString();
                lastNumKill = numKills;
            }
        }
    }
}

