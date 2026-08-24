namespace Birkaut.Game
{

    using UnityEngine;

    public class WallHandler : MonoBehaviour
    {
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {

        }

        private void OnCollisionEnter2D(Collision2D c)
        {


        }

        public static void SetWalls(GameObject walls, float thickness, bool square)
        {
            float height = Camera.main.orthographicSize * 2;
            float width = height * Camera.main.aspect;

            float offset = thickness / 2;
            float scaleNS = width;
            float scaleEW = height;
            float posNS = (height / 2) - offset;
            float posEW = (width / 2) - offset;

            if (square)
            {
                scaleNS = scaleEW;
                posEW = posNS;
            }

            walls.transform.Find("WallN").position = new Vector3(0, posNS, 0);
            walls.transform.Find("WallN").localScale = new Vector3(scaleNS, thickness, 1);

            walls.transform.Find("WallS").position = new Vector3(0, -posNS, 0);
            walls.transform.Find("WallS").localScale = new Vector3(scaleNS, thickness, 1);

            walls.transform.Find("WallE").position = new Vector3(posEW, 0, 0);
            walls.transform.Find("WallE").localScale = new Vector3(thickness, scaleEW, 1);

            walls.transform.Find("WallW").position = new Vector3(-posEW, 0, 0);
            walls.transform.Find("WallW").localScale = new Vector3(thickness, scaleEW, 1);
        }

    }
}