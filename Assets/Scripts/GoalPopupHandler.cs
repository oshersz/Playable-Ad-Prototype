using UnityEngine;

public class GoalPopupHandler : MonoBehaviour
{
    [SerializeField] GameObject winningPopup;
    public void OpenLink(string url)
    {
        Application.OpenURL(url);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            winningPopup.SetActive(true);
        }
    }


}
