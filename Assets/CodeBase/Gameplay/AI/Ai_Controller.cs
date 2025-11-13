using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Common;

namespace SpaceShooter
{
    [RequireComponent(typeof(SpaceShip))]
    public class Ai_Controller : MonoBehaviour
    {
        public enum AIBehaviour
        {
            Null,
            Patrol,
                 MoveToPlace
        }
        [SerializeField] private AIBehaviour m_AIBehavviour;

        [SerializeField] private AIPointPatrol m_PatrolPoint;
        [SerializeField] private float m_ProjectileVelocity;
        [Range(0.0f, 1.0f)]
        [SerializeField] private float m_NavigationLinear;

        [Range(0.0f, 1.0f)]
        [SerializeField] private float m_NavigationAngular;

        [SerializeField] private float m_RandomSelectMovePointTime;

        [SerializeField] private float m_ShootDelay;

        [SerializeField] private float m_EvadeRayLength;

        [SerializeField] private float m_FindNewTargetTime;

        [SerializeField] private Transform[] m_MoveToPlace;
        private int m_CurrentMoveTargetIndex;


        [SerializeField]private float evadeTime;
        [SerializeField] private AIPointPatrol[] points;
        [SerializeField] private bool isRandomMovement;

        private bool _isEvade;

        private int index;
        private Timer _evadeTimer;





        private SpaceShip m_SpaceShip;

        private Vector3 m_MovePosition;

        private Destructible m_SelectedTarget;


        private Timer m_RandomizeDerectionTimer;
        private Timer m_FireTimer;
        private Timer m_FindNewTargetTimer;

        private void Start()
        {
            m_SpaceShip = GetComponent<SpaceShip>();

            InitTimer();
            if (points.Length > 0 && isRandomMovement == false)
            {
                index = 0;
                m_PatrolPoint = points[index];
            }
        }
        private void Update()
        {
            UpdateTimers();

            UpdateAI();

        }

        private void UpdateAI()
        {
            if(m_AIBehavviour == AIBehaviour.Null)
            {
                //при бездействии
            }

            if (m_AIBehavviour == AIBehaviour.Patrol)
            {
                UpdateBehaviourPatrol();
            }
            if (m_AIBehavviour == AIBehaviour.MoveToPlace)
            {
                UpdateBehaviourMoveToPlace();
            }
        }

        private void UpdateBehaviourPatrol()
        {
            ActionFindNewMovePosition();
            ActionControlShip();
            ActionFindNewAttackTarget();
            ActionFire();
            ActionEvadeCollision();
        }
        private void UpdateBehaviourMoveToPlace()
        {
            ActionMoveToPlace();
            ActionControlShip();
            ActionFindNewAttackTarget();
            ActionFire();
            ActionEvadeCollision();
        }
        private void ActionFindNewMovePosition()
        {
            if(m_AIBehavviour == AIBehaviour.Patrol)
            {
                if(m_SelectedTarget != null)
                {
                    m_MovePosition = m_SelectedTarget.transform.position;
                }
                else
                {
                    if(m_PatrolPoint != null)
                    {
                        bool isInsidePatrolZone = (m_PatrolPoint.transform.position - transform.position).sqrMagnitude < m_PatrolPoint.Radius * m_PatrolPoint.Radius;

                        if(isInsidePatrolZone == true)
                        {
                            if (isRandomMovement == true)
                            {
                                if (m_RandomizeDerectionTimer.IsFinished == true)
                                {
                                    Vector2 newPoint = UnityEngine.Random.onUnitSphere * m_PatrolPoint.Radius + m_PatrolPoint.transform.position;

                                    m_MovePosition = newPoint;

                                    m_RandomizeDerectionTimer.Start(m_RandomSelectMovePointTime);
                                }
                            }
                            else
                            {
                                index++;
                                if (index >= points.Length)
                                {
                                    index = 0;
                                }
                                m_PatrolPoint = points[index];
                            }


                        }
                        else
                        {
                            m_MovePosition = m_PatrolPoint.transform.position;
                        }
                    }
                }


            }
        }
        Vector2 CalculateLeadTarget(Vector2 targetPosition, Vector2 targetVelocity, float bulletSpeed, Vector2 shooterPosition)
        {
            Vector2 relativePosition = targetPosition - shooterPosition;
            float distance = relativePosition.magnitude;
            float timeToIntercept = distance / bulletSpeed;

            Vector2 leadTarget = targetPosition + (targetVelocity * timeToIntercept);
            return leadTarget;
        }

        private Vector3 MakeLead(Vector3 targetPosition, Vector3 targetVelocity, float FireSpeed)
        {


            Vector3 midllePosition = targetPosition - transform.position;
            float distance = midllePosition.magnitude;
            float timeToTarget = distance / FireSpeed;

            Vector3 futurePosition = targetPosition + targetVelocity * timeToTarget;
            return futurePosition;

        }
        private void ActionMoveToPlace()
        {
            if (m_AIBehavviour == AIBehaviour.MoveToPlace)
            {
                if (m_SelectedTarget != null)
                {
                    m_MovePosition = m_SelectedTarget.transform.position;
                }
                else
                {
                    if (m_PatrolPoint != null)
                    {
                        bool isInsidePatrolZone = (m_PatrolPoint.transform.position - transform.position).sqrMagnitude < m_PatrolPoint.Radius * m_PatrolPoint.Radius;

                        if (isInsidePatrolZone == true)
                        {
                            float dist = Vector3.Distance(transform.position, m_MoveToPlace[m_CurrentMoveTargetIndex].position);

                            if (dist < m_MoveToPlace.Length)
                            {
                                m_CurrentMoveTargetIndex = (m_CurrentMoveTargetIndex + 1) % m_MoveToPlace.Length;
                            }

                            m_MovePosition = m_MoveToPlace[m_CurrentMoveTargetIndex].position;
                        }
                    }
                }
            }
        }
        private void ActionEvadeCollision()
        {
            if(Physics2D.Raycast(transform.position, transform.up, m_EvadeRayLength) == true)
            {
                m_MovePosition = transform.position + transform.right * 100.0f;
            }
        }
        private void ActionControlShip()
        {
            m_SpaceShip.ThrustControl = m_NavigationLinear;

            m_SpaceShip.TorqueControl = ComputeAliginTorqueNormalized(m_MovePosition, m_SpaceShip.transform) * m_NavigationAngular;

        }
        private const float MAX_ANGLE = 45.0f;
        private static float ComputeAliginTorqueNormalized(Vector3 targetPosition, Transform ship)
        {
            Vector2 localTargetPosition = ship.InverseTransformPoint(targetPosition);

            float angle = Vector3.SignedAngle(localTargetPosition, Vector3.up, Vector3.forward);

            angle = Mathf.Clamp(angle, -MAX_ANGLE, MAX_ANGLE) / MAX_ANGLE;

            return -angle;
        }
     
        private void ActionFindNewAttackTarget()
        {
           
             if (m_FindNewTargetTimer.IsFinished == true)
             {
                m_SelectedTarget = FindNearestDestructableTarget();

                m_FindNewTargetTimer.Start(m_ShootDelay);
             }
            
        }
        private void ActionFire()
        {
            if(m_SelectedTarget != null)
            {
                if(m_FireTimer.IsFinished == true)
                {
                    m_SpaceShip.Fire(TurretMode.Primary);

                    m_FireTimer.Start(m_ShootDelay);
                }
            }
        }

        private Destructible FindNearestDestructableTarget()
        {
            float maxDist = float.MaxValue;

            Destructible protentialTarget = null;

            foreach(var v in Destructible.AllDestructibles)
            {
                if (v.GetComponent<SpaceShip>() == m_SpaceShip) continue;

                if (v.TeamId == Destructible.TeamIdNeutral) continue;

                if (v.TeamId == m_SpaceShip.TeamId) continue;
                float dist = Vector2.Distance(m_SpaceShip.transform.position, v.transform.position);

                if(dist < maxDist)
                {
                    maxDist = dist;
                    protentialTarget = v;
                }
            }
            return protentialTarget;
        }


        #region Timers

        private void InitTimer()
        {
            m_RandomizeDerectionTimer = new Timer(m_RandomSelectMovePointTime);
            m_FireTimer = new Timer(m_ShootDelay);
            m_FindNewTargetTimer = new Timer(m_FindNewTargetTime);
        }
        private void UpdateTimers()
        {
            m_RandomizeDerectionTimer.RemoveTime(Time.deltaTime);
            m_FireTimer.RemoveTime(Time.deltaTime);
            m_FindNewTargetTimer.RemoveTime(Time.deltaTime);
        }

        public void SetPatrolBehaviour(AIPointPatrol point)
        {
            m_AIBehavviour = AIBehaviour.Patrol;
            m_PatrolPoint = point;
        }


        #endregion
    }
}

