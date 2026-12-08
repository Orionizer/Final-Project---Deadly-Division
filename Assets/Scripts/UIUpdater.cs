using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIUpdater : MonoBehaviour
{
    [SerializeField] Slider HealthSlider1;
    [SerializeField] Slider HealthSlider2;
    HealthController health1;
    HealthController health2;
    [SerializeField] TextMeshProUGUI speedText;
    BallController ballSpeed;
    void Start()
    {
        ballSpeed = FindFirstObjectByType<BallController>();
        HealthSlider1.maxValue = 100;
        HealthSlider2.maxValue = 100;
    }

    void Update()
    {
        if (health1 == null || health2 == null)
        {
            if (FindObjectsByType<HealthController>().Length == 1)
            {
                health1 = FindObjectsByType<HealthController>()[0];
            }
            if (FindObjectsByType<HealthController>().Length == 2)
            {
                health2 = FindObjectsByType<HealthController>()[1];
            }
        } 
        if (health1 != null)
        {
            HealthSlider1.value = health1.GetHealth();
            if (health1.GetHealth() <= 0)
            {
                speedText.text = "Player 2 Wins!";
            }
        }
        if (health2 != null)
        {
            HealthSlider2.value = health2.GetHealth();
            if (health2.GetHealth() <= 0)
            {
                speedText.text = "Player 1 Wins!";
            }
        }
        if (health2 != null)
        {
            if (health1.GetHealth() > 0 && health2.GetHealth() > 0)
            {
                speedText.text = ballSpeed.GetSpeed().ToString();
            }
        }
        else
        {
            speedText.text = ballSpeed.GetSpeed().ToString();
        }
    }
}
