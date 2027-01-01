using TMPro;
using UnityEngine;

public class PlayerHUD : MonoBehaviour
{
    [SerializeField] private PlayerStat player;



    [SerializeField] private TextMeshProUGUI healthText;
    [SerializeField] private TextMeshProUGUI staminaText;
    [SerializeField] private TextMeshProUGUI keyText;



    // Update is called once per frame
    void Update()
    {
        healthText.text = "HEALTH: " + (int)player.GetHealth() + "/100";
        staminaText.text = "STAMINA: " + (int)player.GetStamina() + "/100";
        keyText.text = "KEY: " + player.GetKey() + "/3";
    }
}
