using System.Collections;
using UnityEngine;
using UnityEngine.AI;

namespace AdvancedRogueLikeandPuzzleSystem
{
    public class SoldierController : MonoBehaviour
    {
        public string Name;
        public bool isEnemy = false;
        public float speed = 0;
        public int health = 100;
        public int damagePower = 5;
        public float attackPeriod = 1.5f;
        private float lastAttackTime = 0;
        private float lastCheckPeriod = 0.5f;
        private float lastCheck = 0;
        private float lastCheckForRealize = 0;
        public NavMeshAgent agent;
        public Animator anim;
        private int TotalHeath = 100;
        public Transform target;
        public Status status;
        public AudioClip[] Audio_Attacks;
        public AudioClip[] Audio_Realize;
        public AudioClip[] Audio_Die;
        public AudioSource AudioSource;
        public float Range = 1000;
        public float playerDetectionRange = 4;
        public bool isPatroller = false;
        public Transform[] Patrolling_Points;
        public GainScript gain;
        float dyingYpos = 0;

        private float LastGetHittoAttackPeriod = 0.5f;

        private void OnEnable()
        {
            TotalHeath = health;
            attackPeriod = Random.Range(attackPeriod - 0.25f, attackPeriod + 0.25f);
            lastCheckPeriod = Random.Range(lastCheckPeriod, attackPeriod + 0.2f);
            
            // Disable NavMeshAgent if no NavMesh exists
            if (agent != null && !agent.isOnNavMesh)
            {
                agent.enabled = false;
                Debug.LogWarning("NavMesh not found. Enemy AI disabled. Please bake NavMesh.");
            }
            
            Idle();
        }

        public void Idle()
        {
            target = null;
            status = Status.Idle;

            float decisionTime = Random.Range(0, 1);
            StartCoroutine(DecideWhattoDo(decisionTime));
        }

        public void Realize()
        {
            if (status == Status.Realizing) return;

            if (target != null && agent.enabled)
            {
                status = Status.Realizing;
                agent.isStopped = true;
                transform.LookAt(target.position);
                anim.SetTrigger("Realize" + Random.Range(1, 3).ToString());
                StartCoroutine(PlaySound(SoundType.Realize));
                StartCoroutine(HitStatusAfterRealize());
            }
        }

        IEnumerator HitStatusAfterRealize()
        {
            yield return new WaitForSeconds(2.5f);
            // Target is already set in CheckForRealize, just look at it
            if (target != null)
            {
                transform.LookAt(target.position);
            }
            status = Status.Hitting;
        }

        IEnumerator DecideWhattoDo(float time)
        {
            yield return new WaitForSeconds(time);
            if (status == Status.Idle || status == Status.Moving)
            {
                int decision = isPatroller ? Random.Range(0, 2) : 0;
                if (decision == 0)
                {
                    Idle();
                }
                else if (decision == 1)
                {
                    StartCoroutine(GoSomeWhere(false));
                }
            }
        }

        private Transform Get_RandomTarget()
        {
            return Patrolling_Points[Random.Range(0, Patrolling_Points.Length)];
        }

        public IEnumerator GoSomeWhere(bool Escape)
        {
            if (agent != null && agent.enabled && agent.isOnNavMesh && isPatroller && Patrolling_Points.Length > 0)
            {
                target = Get_RandomTarget();
                agent.angularSpeed = 0;
                agent.ResetPath();
                agent.autoRepath = true;
                agent.SetDestination(target.position);
                yield return new WaitUntil(() => !agent.pathPending);
                agent.angularSpeed = 120;
                int moveType = Escape ? 0 : 1;
                if (moveType == 0)
                {
                    // Run
                    status = Escape ? Status.Escaping : Status.Moving;
                    agent.speed = speed * 2;
                }
                else
                {
                    status = Status.Moving;
                    agent.speed = speed;
                }
            }
        }

        void Update()
        {
            if (status == Status.Died || gettingHit)
            {
                if (status == Status.Died && transform.position.y > dyingYpos)
                {
                    transform.position = new Vector3(transform.position.x, dyingYpos, transform.position.z);
                }
                return;
            }
            else if (status == Status.Escaping || status == Status.Moving)
            {
                if (target != null && Time.time > lastCheck + lastCheckPeriod && Vector3.Distance(transform.position, target.position) < 1)
                {
                    lastCheck = Time.time;
                    agent.isStopped = true;
                    Idle();
                }
            }
            else if (status == Status.Hitting && Time.time > LastTimeDamage + LastGetHittoAttackPeriod)
            {
                Attack();
            }
            anim.SetFloat("locomotion", agent.velocity.magnitude);
            CheckForRealize();
        }

        private void CheckForRealize()
        {
            if (Time.time > lastCheckForRealize + 0.5f)
            {
                lastCheckForRealize = Time.time;
                if (status != Status.Realizing)
                {
                    // Check for cube first
                    if (CubeHealth.instance != null && !CubeHealth.instance.IsDestroyed())
                    {
                        float cubeDistance = Vector3.Distance(transform.position, CubeHealth.instance.transform.position);
                        if (cubeDistance <= Range)
                        {
                            // Check player distance
                            float playerDistance = Vector3.Distance(transform.position, HeroController.instance.transform.position);
                            bool playerNearby = playerDistance <= playerDetectionRange && !HeroController.instance.isInvisible && HeroController.instance.Health > 0;
                            
                            if (status == Status.Idle || status == Status.Moving)
                            {
                                // Set target BEFORE calling Realize
                                if (playerNearby)
                                {
                                    target = HeroController.instance.transform;
                                }
                                else
                                {
                                    target = CubeHealth.instance.transform;
                                }
                                Realize();
                            }
                            else if (target != null)
                            {
                                // Update target based on player proximity during attack
                                if (playerNearby && target != HeroController.instance.transform)
                                {
                                    target = HeroController.instance.transform;
                                }
                                else if (!playerNearby && target == HeroController.instance.transform)
                                {
                                    target = CubeHealth.instance.transform;
                                }
                            }
                        }
                    }
                    else
                    {
                        // If cube is destroyed, go idle
                        if (status == Status.Hitting)
                        {
                            Idle();
                        }
                    }
                }
            }
        }

        public void TargetYourRival()
        {
            if (status == Status.Escaping || status == Status.Moving)
            {
                agent.isStopped = true;
            }
            // Prioritize player if nearby
            float playerDistance = Vector3.Distance(transform.position, HeroController.instance.transform.position);
            if (playerDistance <= playerDetectionRange && !HeroController.instance.isInvisible && HeroController.instance.Health > 0)
            {
                target = HeroController.instance.transform;
            }
            else if (CubeHealth.instance != null && !CubeHealth.instance.IsDestroyed())
            {
                target = CubeHealth.instance.transform;
            }
            status = Status.Hitting;
        }

        private float GetDamagePeriod = 0.25f;
        float LastTimeDamage = 0;

        IEnumerator DeactivateAnimator()
        {
            yield return new WaitForSeconds(2.5f);
            anim.enabled = false;
        }

        public void GetDamage(int damage)
        {
            if (health <= 0)
            {
                return;
            }

            if (Time.time >= LastTimeDamage + GetDamagePeriod)
            {
                LastTimeDamage = Time.time;
                health = health - damage;
                GameCanvas_Controller.instance.Show_EnemyHealthPanel(Name, health, TotalHeath);
                if (health > 0)
                {
                    TargetYourRival();
                    anim.SetInteger("Health", health);
                    anim.SetTrigger("GetHit");
                }
                else
                {
                    dyingYpos = transform.position.y;
                    agent.isStopped = true;
                    health = 0;
                    status = Status.Died;
                    if (agent != null)
                    {
                        agent.enabled = false;
                    }
                    Rigidbody rigidbody = transform.gameObject.AddComponent<Rigidbody>();
                    rigidbody.mass = 1000;
                    rigidbody.constraints = RigidbodyConstraints.FreezePositionX | RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezeRotation;
                    StartCoroutine(PlaySound(SoundType.Die));
                    Destroy(gameObject, 5);
                    StartCoroutine(DeactivateAnimator());
                    anim.SetInteger("Health", health);
                    anim.SetTrigger("GetHit");
                    if (gain != null)
                    {
                        gain.Spread();
                    }
                }
                float currentSpeed = agent.speed;

                StartCoroutine(ResetGetHit(currentSpeed));
            }
        }

        private bool gettingHit = false;

        IEnumerator ResetGetHit(float spee)
        {
            gettingHit = true;
            agent.speed = 0;
            yield return new WaitForSeconds(0.25f);
            agent.speed = spee;
            gettingHit = false;
        }

        private float lastTimeSend = 0;

        public IEnumerator GoToEnemy()
        {
            if (agent != null && agent.enabled && agent.isOnNavMesh)
            {
                if (Time.time > lastTimeSend + 0.5f)
                {
                    lastTimeSend = Time.time;
                    agent.angularSpeed = 0;
                    agent.autoRepath = true;
                    agent.ResetPath();
                    agent.SetDestination(target.position);
                    agent.speed = speed * 2;
                    yield return new WaitUntil(() => !agent.pathPending);
                    agent.angularSpeed = 120;
                }
            }
        }

        public void Attack()
        {
            if (target == null)
            {
                Idle();
                return;
            }
            
            // Check if player is out of range - switch back to cube
            if (target == HeroController.instance.transform)
            {
                float playerDistance = Vector3.Distance(transform.position, HeroController.instance.transform.position);
                if (playerDistance > playerDetectionRange && CubeHealth.instance != null && !CubeHealth.instance.IsDestroyed())
                {
                    // Player left range, switch to cube
                    target = CubeHealth.instance.transform;
                }
            }
            
            // Check if current target is still valid
            bool targetIsPlayer = target == HeroController.instance.transform;
            bool targetIsCube = CubeHealth.instance != null && target == CubeHealth.instance.transform;
            
            if (targetIsCube && CubeHealth.instance.IsDestroyed())
            {
                Idle();
                return;
            }
            
            if (targetIsPlayer && HeroController.instance.Health <= 0)
            {
                Idle();
                return;
            }
            
            Vector3 direction = target.position - transform.position;
            direction.y = 0;
            transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.LookRotation(direction), 5 * Time.deltaTime);
            
            if (Time.time >= lastAttackTime + attackPeriod)
            {
                lastAttackTime = Time.time;
                if (target != null)
                {
                    float distance = Vector3.Distance(transform.position, target.position);
                    if (distance > 2.5f)
                    {
                        StartCoroutine(GoToEnemy());
                    }
                    else if (distance <= 2.5f && agent.enabled)
                    {
                        agent.isStopped = true;
                        HitNow();
                    }
                }
            }
        }

        void HitNow()
        {
            if (Random.Range(0, 4) < 3 && !gettingHit)
            {
                anim.SetTrigger("Attack" + Random.Range(1, 4).ToString());
            }
        }

        public void HittingByAnimation()
        {
            StartCoroutine(PlaySound(SoundType.Hit));
            
            // Check who is the current target and damage accordingly
            if (target == HeroController.instance.transform)
            {
                HeroController.instance.GetDamagePlayer(damagePower);
                if (HeroController.instance.Health <= 0)
                {
                    Idle();
                }
            }
            else if (CubeHealth.instance != null && target == CubeHealth.instance.transform && !CubeHealth.instance.IsDestroyed())
            {
                CubeHealth.instance.GetDamage(damagePower);
                if (CubeHealth.instance.IsDestroyed())
                {
                    Idle();
                }
            }
        }

        IEnumerator PlaySound(SoundType type)
        {
            yield return new WaitForSeconds(0.5f);
            switch (type)
            {
                case SoundType.Die:
                    AudioSource.clip = Audio_Die[Random.Range(0, Audio_Die.Length)];
                    break;
                case SoundType.Hit:
                    AudioSource.clip = Audio_Attacks[Random.Range(0, Audio_Attacks.Length)];
                    break;
                case SoundType.Realize:
                    AudioSource.clip = Audio_Realize[Random.Range(0, Audio_Realize.Length)];
                    break;
            }
            AudioSource.Play();
        }
    }

    public enum Status
    {
        Hitting,
        Escaping,
        Moving,
        Died,
        Realizing,
        Idle
    }
}