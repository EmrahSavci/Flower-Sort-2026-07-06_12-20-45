using UnityEngine;

public class FreeCoinButton : MonoBehaviour
{
    [SerializeField]
    private int rewardAmount = 100;

    [SerializeField]
    private RectTransform coinStartPosition;


    public void WatchAd()
    {
        //RewardedAdManager.Instance
        //    .ShowGoldReward(
        //        rewardAmount,
        //        coinStartPosition
        //    );
    }
}