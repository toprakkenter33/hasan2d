using UnityEngine;
using TMPro;

public class ScoreGenerator : MonoBehaviour
{
    public TMP_Text gemscore;
    public static int _gemscore = 0;

    private void Update()
    {
        gemscore.text = _gemscore.ToString();
    }

    private void Start()
    {
        _gemscore = 0;
    }
}
