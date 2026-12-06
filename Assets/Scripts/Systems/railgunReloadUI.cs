using UnityEngine;

public class railgunReloadUI : MonoBehaviour
{
    [Header("References")]
    public RailGun railgun;
    public GameObject reloadBarBackground;
    public RectTransform reloadBarFill;

    private float fullWidth;

    void Start()
    {
        if (railgun == null)
            railgun = FindFirstObjectByType<RailGun>();

        if (reloadBarFill != null)
            fullWidth = reloadBarFill.sizeDelta.x;

        if (reloadBarBackground != null)
            reloadBarBackground.SetActive(false);
    }

    void Update()
    {
        if (railgun == null || reloadBarBackground == null || reloadBarFill == null)
            return;

        bool reloading = railgun.IsReloading();

        reloadBarBackground.SetActive(reloading);

        if (reloading)
        {
            float progress = railgun.GetReloadProgress();

            reloadBarFill.sizeDelta = new Vector2(fullWidth * progress, reloadBarFill.sizeDelta.y);
        }
        else
        {
            reloadBarFill.sizeDelta = new Vector2(fullWidth, reloadBarFill.sizeDelta.y);
        }
    }
}