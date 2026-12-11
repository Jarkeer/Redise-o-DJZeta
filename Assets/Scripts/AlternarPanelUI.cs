using UnityEngine;

public class AlternarPanelUI : MonoBehaviour
{
    [SerializeField] private GameObject panelObjetivo;

    public void AlternarPanel()
    {
        if (panelObjetivo != null)
        {
            panelObjetivo.SetActive(!panelObjetivo.activeSelf);
        }
    }

    public void CerrarPanel()
    {
        if (panelObjetivo != null)
        {
            panelObjetivo.SetActive(false);
        }
    }
}
