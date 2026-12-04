using UnityEngine;
using TMPro;

public class GetRank : MonoBehaviour
{
    public TextMeshProUGUI selfText;
    public TextMeshProUGUI gradeText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        selfText.text = ScoreData.toString();
        gradeText.text = ScoreData.calculateRank();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
