using UnityEngine;

namespace AdvancedRogueLikeandPuzzleSystem
{
    public class BladeScript : MonoBehaviour
    {
        public int Damage;
        public bool byTrigger = false;
        public bool alttakiCube = false;

        private void OnCollisionEnter(Collision collision)
        {
            if (!byTrigger)
            {
                if (collision.collider.CompareTag("Player"))
                {
                    HeroController.instance.GetDamagePlayer(Damage);
                }
                else
                {
                    // Check for CubeHealth in current object or parent
                    CubeHealth cubeHealth = collision.collider.GetComponent<CubeHealth>();
                    if (cubeHealth == null)
                    {
                        cubeHealth = collision.collider.GetComponentInParent<CubeHealth>();
                    }
                    
                    if (cubeHealth != null && !cubeHealth.IsDestroyed())
                    {
                        cubeHealth.GetDamage(Damage);
                    }
                }
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (byTrigger)
            {
                if (other.CompareTag("Player"))
                {
                    if(!alttakiCube)
                    {
                        GetComponent<Collider>().isTrigger = false;
                    }
                    HeroController.instance.GetDamagePlayer(Damage);
                }
                else
                {
                    // Check for CubeHealth in current object or parent
                    CubeHealth cubeHealth = other.GetComponent<CubeHealth>();
                    if (cubeHealth == null)
                    {
                        cubeHealth = other.GetComponentInParent<CubeHealth>();
                    }
                    
                    if (cubeHealth != null && !cubeHealth.IsDestroyed())
                    {
                        if(!alttakiCube)
                        {
                            GetComponent<Collider>().isTrigger = false;
                        }
                        cubeHealth.GetDamage(Damage);
                    }
                }
            }
        }
    }
}
