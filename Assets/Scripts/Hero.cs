using UnityEngine;

public class Hero : MonoBehaviour
{
    [SerializeField]
    private string heroName;
    public string HeroName { get { return heroName; } set { heroName = value; } }

    [SerializeField]
    private int Level = 1;
    public int level { get { return Level; } set { Level = value; } }

    [SerializeField]
    private int curExp = 1;
    public int CurExp { get { return curExp; } set { curExp = value; } }

    [SerializeField]
    private int curHP = 10;
    public int CurHP { get { return curHP; } set { curHP = value; } }

    [SerializeField]
    private int maxHP = 100;
    public int MaxHP { get { return maxHP; } set { maxHP = value; } }

    [SerializeField]
    private int curMP = 0;
    public int CurMP { get { return curMP; } set { curMP = value; } }

    [SerializeField]
    private int maxMP = 100;
    public int MaxMP { get { return maxMP; } set { maxMP = value; } }

    [SerializeField]
    private int strength = 1;
    public int Strength { get { return strength; } set { strength = value; } }

    [SerializeField]
    private int defense = 1;
    public int Defense { get { return defense; } set { defense = value; } }

    [SerializeField]
    private int wpnPwr ;
    public int WpnPwr { get { return wpnPwr; } set { wpnPwr = value; } }

    [SerializeField]
    private int amrPwr;
    public int ArmorPwr { get { return amrPwr; } set { amrPwr = value; } }

    [SerializeField]
    private int eqWpnId;
    public int EqWpnId { get { return eqWpnId; } set { eqWpnId = value; } }

    [ SerializeField]
    private Sprite charImage;
    public Sprite CharImage { get { return charImage; } set { charImage = value; } }

    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
