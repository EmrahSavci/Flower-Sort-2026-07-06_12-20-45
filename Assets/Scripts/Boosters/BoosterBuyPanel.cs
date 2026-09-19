using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BoosterBuyPanel : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI title;
    [SerializeField] private TextMeshProUGUI description;
    [SerializeField] private TextMeshProUGUI price;
    [SerializeField] private Image boosterIcon;
    [SerializeField] private Button buyButton;
    [SerializeField] private Button closeButton;
    private BoosterBase selectedBooster;

    private void OnEnable()
    {
        buyButton.onClick.AddListener(BuySelected);
        closeButton.onClick.AddListener(Close);
    }

    private void OnDisable()
    {
        buyButton.onClick.RemoveListener(BuySelected);
        closeButton.onClick.RemoveListener(Close);
        selectedBooster = null;
    }

    public void Show(BoosterBase booster)
    {
        if (booster == null) return;
        selectedBooster = booster;
        title.text = booster.purchaseTitle;
        description.text = booster.purchaseDescription;
        price.text = booster.boosterBuyMoneyAmount.ToString();
        boosterIcon.sprite = booster.activeSprite;
        boosterIcon.preserveAspect = true;
        transform.SetAsLastSibling();
        gameObject.SetActive(true);
    }

    public void BuySelected()
    {
        if (selectedBooster == null || !gameObject.activeInHierarchy) return;
        // Currency deduction will be added later.
        selectedBooster.AddPurchasedBooster();
        Close();
    }

    public void Close()
    {
        selectedBooster = null;
        gameObject.SetActive(false);
    }
}
