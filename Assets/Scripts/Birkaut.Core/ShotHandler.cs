namespace Birkaut.Game
{

    using UnityEngine;
    using Birkaut.MagicNumbers;

    public class ShotHandler : MonoBehaviour
    {
        void Start()
        {
            //Debug.Log("Hi, I'm shrapnel");
            GetComponent<Rigidbody2D>().AddForce(transform.TransformDirection(Vector2.up) * Magic.shotPower, ForceMode2D.Impulse);
        }

        //void Update()
        //{
        //}

        private void OnCollisionEnter2D(Collision2D c)
        {
            //if (c.collider.tag.Length >= 3 && c.collider.tag.Substring(0, 3) == "Bat")  // Don't destroy on collision with bat (solves spawn-position problems with different bat-sizes/positions)
            //{
            //    Debug.Log("Shot/shrap collision with:" + c.collider.name);
            //    Invoke("Destroy", 0.01f); // Make sure collision is registrered on other object
            //}
            //else
                Invoke("Destroy", 0.01f); // Make sure collision is registrered on other object
        }

        private void Destroy()
        {
            //Debug.Log("Goodbye, I was shrapnel");
            Destroy(this.gameObject);
        }
    }
}