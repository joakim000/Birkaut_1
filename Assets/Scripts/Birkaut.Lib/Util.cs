using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Birkaut.Lib
{
    public static class Util
    {
        public static void ButtonColor(string parentGo)
        {
            foreach (Button b in GameObject.Find(parentGo).GetComponentsInChildren<Button>())
            {
                Color paleRed = new Color32(0xF5, 0xAA, 0xAA, 0xAA);
                var colors = b.colors;
                colors.normalColor = Color.white;
                colors.highlightedColor = paleRed;
                colors.selectedColor = paleRed;
                b.colors = colors;
            }
        }

        public static Vector3 ClampMagnitude(Vector3 v, float min, float max)
        {
            double sm = v.sqrMagnitude;
            if (sm > (double)max * (double)max) return v.normalized * max;
            else if (sm < (double)min * (double)min) return v.normalized * min;
            return v;
        }

        public static IEnumerator AlphaFadeInOut(TMP_Text text)
        {
            bool delayFade = true;
            float increment = 0.0007f;
            for (float i = 0f; i <= 1; i += increment)
            {
                yield return null;
                text.alpha = i;
            }
            while (delayFade)
            {
                delayFade = false;
                yield return new WaitForSeconds(5.5f);
            }
            for (float i = 1f; i >= 0; i -= increment)
            {
                yield return null;
                text.alpha = i;
            }
        }
        public static IEnumerator AlphaFadeIn(TMP_Text text)
        {
            float increment = 0.0007f;
            for (float i = 0f; i <= 1; i += increment)
            {
                yield return null;
                text.alpha = i;
            }
        }
        public static IEnumerator AlphaFadeIn(TMP_Text text, float increment)
        {
            for (float i = 0f; i <= 1; i += increment)
            {
                yield return null;
                text.alpha = i;
            }
        }

    }
}
