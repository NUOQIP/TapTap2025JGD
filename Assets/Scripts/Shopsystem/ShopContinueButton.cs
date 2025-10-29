using UnityEngine;
using UnityEngine.UI;
using CardCore.GameFlow;

namespace CardCore.Shop
{
    [RequireComponent(typeof(Button))]
    public class ShopContinueButton : MonoBehaviour
    {
        [SerializeField] private CampaignManager campaign;

        private void Awake()
        {
            if (campaign == null)
            {
                campaign = FindObjectOfType<CampaignManager>();
            }
            GetComponent<Button>().onClick.AddListener(OnContinueClicked);
        }

        private void OnDestroy()
        {
            GetComponent<Button>().onClick.RemoveListener(OnContinueClicked);
        }

        public void OnContinueClicked()
        {
            if (campaign != null)
            {
                campaign.ContinueAfterShop();
            }
        }
    }
}
