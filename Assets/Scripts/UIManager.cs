using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;


public class UIManager : MonoBehaviour
{
    [SerializeField]
    private GameObject mainPanel;

    [SerializeField]
    private GameObject[] heroStatsPanel;

    [SerializeField]
    private Image[] charImages;

    [SerializeField]
    private TMP_Text[] nameText;

    [SerializeField]
    private TMP_Text[] hpText;

    [SerializeField]
    private TMP_Text[] mpText;

    [SerializeField]
    private TMP_Text[] lvlText;

    public static UIManager instance;

    void Awake()
    {
        instance = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ToggleMainPanel(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (mainPanel.activeInHierarchy)
            {
                ToggleMainPanel(false);
            }
            else
            {
                ToggleMainPanel(true);
                UpdateHeroStats();
            }
        }
    }

    private void UpdateHeroStats()
    {
        Hero[] heroes = MapManager.instance.Heroes;

        for (int i = 0; i < heroStatsPanel.Length; i++)
        {
            if (heroes[i].gameObject.activeInHierarchy)
            {
                heroStatsPanel[i].SetActive(true);

                charImages[i].sprite = heroes[i].CharImage;
                nameText[i].text = heroes[i].HeroName;
                hpText[i].text = string.Format("HP: {0} / {1}", heroes[i].CurHP, heroes[i].MaxHP);
                mpText[i].text = string.Format("MP: {0} / {1}", heroes[i].CurMP, heroes[i].MaxMP);
                lvlText[i].text = string.Format("Lvl: {0}", heroes[i].CurExp);
            }
            else
            {
                heroStatsPanel[i].SetActive(false);
            }
        }
    }

    public void ToggleMainPanel(bool flag)
    {

        if (flag)
        {
            UpdateHeroStats();
            MapManager.instance.Player.CanMove = false;
        }
        else
        {
            MapManager.instance.Player.CanMove = true;
        }

        mainPanel.SetActive(flag);
    }

}
