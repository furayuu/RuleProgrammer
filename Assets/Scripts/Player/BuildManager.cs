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

        Debug.Log(buildPanel);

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
        if (currentBuildPoint == null)
            return;

        if (appleAllyPrefab == null)
        {
            Debug.LogError("Apple Ally Prefab is Missing!");
            return;
        }

        if (!GameManager.Instance.SpendMoney(appleCost))
        {
            Debug.Log("Not enough money");
            return;
        }

        GameObject ally = Instantiate(
            appleAllyPrefab,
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

    public void BuildBanana()
    {
        if (currentBuildPoint == null)
            return;

        if (appleAllyPrefab == null)
        {
            Debug.LogError("Apple Ally Prefab is Missing!");
            return;
        }

        if (!GameManager.Instance.SpendMoney(appleCost))
        {
            Debug.Log("Not enough money");
            return;
        }

        GameObject ally = Instantiate(
            bananaAllyPrefab,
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

    public void BuildCherry()
    {
        if (currentBuildPoint == null)
            return;

        if (appleAllyPrefab == null)
        {
            Debug.LogError("Apple Ally Prefab is Missing!");
            return;
        }

        if (!GameManager.Instance.SpendMoney(appleCost))
        {
            Debug.Log("Not enough money");
            return;
        }

        GameObject ally = Instantiate(
            cherryAllyPrefab,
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

    public void BuildMelon()
    {
        if (currentBuildPoint == null)
            return;

        if (appleAllyPrefab == null)
        {
            Debug.LogError("Apple Ally Prefab is Missing!");
            return;
        }

        if (!GameManager.Instance.SpendMoney(appleCost))
        {
            Debug.Log("Not enough money");
            return;
        }

        GameObject ally = Instantiate(
            melonAllyPrefab,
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

    public void BuildOrange()
    {
        if (currentBuildPoint == null)
            return;

        if (appleAllyPrefab == null)
        {
            Debug.LogError("Apple Ally Prefab is Missing!");
            return;
        }

        if (!GameManager.Instance.SpendMoney(appleCost))
        {
            Debug.Log("Not enough money");
            return;
        }

        GameObject ally = Instantiate(
            orangeAllyPrefab,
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