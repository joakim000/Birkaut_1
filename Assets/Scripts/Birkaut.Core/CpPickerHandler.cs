using Birkaut.Core;
using Birkaut.Data;
using System.Collections.Generic;
using UnityEngine;

namespace Birkaut.UI
{
    public class CpPickerHandler : MonoBehaviour
    {
        private  GameManager gm = GameManager.Instance;
        public GameObject infoParent;
        public GameObject infoPF;
        private List<CpInfo> infos = new();

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            gm.cps.Clear();
            bool loadResult = gm.LoadCampaigns();
            if (loadResult)
            {
                foreach (KeyValuePair<int, Campaign> kvp in gm.cps)
                {
                    GameObject newInfo = Instantiate(infoPF, Vector2.zero, Quaternion.identity, infoParent.transform);
                    infos.Add(newInfo.GetComponent<CpInfo>());
                    newInfo.GetComponent<CpInfo>().SetCampaign(kvp.Key, kvp.Value, infos.Count);
                }
            }
            else
                Debug.Log("loadresult false");
        
        }

        // Update is called once per frame
        void Update()
        {
        
        }
    }
}
