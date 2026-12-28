using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TutorialController : MonoBehaviour
{
    [SerializeField] private GameObject[] pages;
    [SerializeField] private Button previousButton;
    [SerializeField] private Button nextButton;
    [SerializeField] private TMP_Text nextButtonText;
    [SerializeField] private string nextLabel = ">";
    [SerializeField] private string startLabel = "Start";
    [SerializeField] private StartMenuFlow startMenu;

    private int current;

    private void OnEnable() => ShowPage(0);

    public void NextPage()
    {
        if (current >= pages.Length - 1)
            FinishTutorial();
        else
            ShowPage(current + 1);
    }

    public void PreviousPage() => ShowPage(current - 1);

    public void FinishTutorial() => startMenu.OnTutorialFinished();

    private void ShowPage(int index)
    {
        current = Mathf.Clamp(index, 0, pages.Length - 1);

        for (int i = 0; i < pages.Length; i++)
            pages[i].SetActive(i == current);

        bool isLastPage = current == pages.Length - 1;
        previousButton.interactable = current > 0;
        nextButtonText.text = isLastPage ? startLabel : nextLabel;
    }
}
