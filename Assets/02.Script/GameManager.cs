using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("플레이어 체력")]
    public float maxHP = 100f;
    public float playerHP = 100f;

    [Header("UI 연결")]
    public Slider hpBar; // HP 슬라이더
    public TextMeshProUGUI hpText; // HP 텍스트

    void Awake()
    {
        // 싱글톤 패턴
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        UpdateHPUI();
    }

    // HP 증감
    public void ChangeHP(double amount)
    {
        playerHP = Mathf.Clamp(playerHP - (float) amount, 0, maxHP);
        UpdateHPUI();
    }

    // HP UI 업데이트
    public void UpdateHPUI()
    {
        if (hpBar != null)
            hpBar.value = (float) playerHP / maxHP;

        if (hpText != null)
            hpText.text = $"{(int)playerHP}/{(int)maxHP}";
    }
}
