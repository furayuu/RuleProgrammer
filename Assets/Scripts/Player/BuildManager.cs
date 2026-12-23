
using UnityEngine;
using UnityEngine.UI;

public class BuildManager : MonoBehaviour
{
    public static BuildManager Instance;

    [Header("UI")]
    public GameObject buildPanel;

    [Header("Ally Prefabs")]
    public GameObject appleAllyPrefab;
    public GameObject bananaAllyPrefab;
    public GameObject cherryAllyPrefab;
    public GameObject orangeAllyPrefab;
    public GameObject melonAllyPrefab;

    [Header("Cost")]
    public int appleCost = 15;
    public int bananaCost = 25;
    public int cherryCost = 35;
    public int orangeCost = 35;
    public int melonCost = 50;

    private BuildPoint currentBuildPoint;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (buildPanel != null)
            buildPanel.SetActive(false);
    }

    void Update()
    {
        if (buildPanel == null || !buildPanel.activeSelf)
            return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            CloseBuildMenu();
        }
    }

    public void OpenBuildMenu(BuildPoint point)
    {
        Debug.Log("OpenBuildMenu");

        if (point == null)
            return;

        if (point.hasAlly)
        {
            Debug.Log("This platform already has an Ally.");
            return;
        }

        currentBuildPoint = point;

        buildPanel.SetActive(true);

        Time.timeScale = 0f;
    }

    public void CloseBuildMenu()
    {
        if (buildPanel != null)
            buildPanel.SetActive(false);

        currentBuildPoint = null;

        Time.timeScale = 1f;
    }

    public void BuildApple()
    {
        BuildAlly(appleAllyPrefab, appleCost);
    }

    public void BuildBanana()
    {
        BuildAlly(bananaAllyPrefab, bananaCost);
    }

    public void BuildCherry()
    {
        BuildAlly(cherryAllyPrefab, cherryCost);
    }

    public void BuildOrange()
    {
        BuildAlly(orangeAllyPrefab, orangeCost);
    }

    public void BuildMelon()
    {
        BuildAlly(melonAllyPrefab, melonCost);
    }

    private void BuildAlly(GameObject prefab, int cost)
    {
        if (currentBuildPoint == null)
            return;

        if (prefab == null)
        {
            Debug.LogError("Ally Prefab is Missing!");
            return;
        }

        if (GameManager.Instance == null)
        {
            Debug.LogError("GameManager Instance is Missing!");
            return;
        }

        if (!GameManager.Instance.SpendMoney(cost))
        {
            Debug.Log("Not enough money");
            return;
        }

        GameObject ally = Instantiate(
            prefab,
            currentBuildPoint.buildPosition.position,
            Quaternion.identity);

        if (ally != null)
        {
            currentBuildPoint.currentAlly = ally;
            currentBuildPoint.hasAlly = true;

            AllyHealth health = ally.GetComponent<AllyHealth>();

            if (health != null)
            {
                health.ownerBuildPoint = currentBuildPoint;
            }
        }

        CloseBuildMenu();
    }
}
