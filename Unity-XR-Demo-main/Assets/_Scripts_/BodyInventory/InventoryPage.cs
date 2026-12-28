using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventoryPage : MonoBehaviour
{
    [System.Serializable]
    private class Row
    {
        public TMP_Text label;
        public Image icon;
    }

    [SerializeField] private BackpackZone backpack;
    [SerializeField] private Row[] rows;
    [SerializeField] private string emptyText = "- empty -";

    private void OnEnable()
    {
        backpack.ContentsChanged += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        backpack.ContentsChanged -= Refresh;
    }

    private void Refresh()
    {
        var items = backpack.StoredItems;

        for (int i = 0; i < rows.Length; i++)
        {
            bool hasItem = i < items.Count;
            var info = hasItem ? items[i].GetComponent<InventoryItem>() : null;

            rows[i].label.text = !hasItem ? emptyText
                               : info != null ? info.DisplayName
                               : items[i].name;

            if (rows[i].icon != null)
            {
                rows[i].icon.sprite = info != null ? info.Icon : null;
                rows[i].icon.preserveAspect = true;
                rows[i].icon.enabled = rows[i].icon.sprite != null;
            }
        }
    }
}
