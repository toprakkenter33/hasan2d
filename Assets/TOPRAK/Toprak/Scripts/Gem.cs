using UnityEngine;

public class Gem : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            ScoreGenerator._gemscore += 1;
            Destroy(this.gameObject);
        }
    }
}
