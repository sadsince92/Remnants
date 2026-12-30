
using UnityEngine;
using TMPro;

public class DreamShardCounterUI : MonoBehaviour
{
    #region UI References
    [SerializeField] private TextMeshProUGUI dreamShardText;
    #endregion

    #region Counter
    private int dreamShardCount = 0;
    public int DreamShardCount => dreamShardCount;
    #endregion

    private void Start()
    {
        UpdateCounter();
    }

    public void AddDreamShard()
    {
        dreamShardCount++;
        UpdateCounter();
    }

    public bool SpendDreamShards(int amount)
    {
        if (amount < 0 || dreamShardCount < amount)
        {
            return false;
        }

        dreamShardCount -= amount;
        UpdateCounter();

        return true;
    }

    private void UpdateCounter()
    {
        dreamShardText.text = dreamShardCount.ToString();
    }
}
