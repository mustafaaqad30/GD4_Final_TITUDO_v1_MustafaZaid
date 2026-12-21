using UnityEngine;
using TMPro;

[CreateAssetMenu(
    fileName = "CardDesigns",
    menuName = "TITUDO/Card Designs")]
public class CardDesigns : ScriptableObject
{

    [Header("Number Cards")]
    public GameObject number1;
    public GameObject number2;
    public GameObject number3;
    public GameObject number4;
    public GameObject number5;
    public GameObject number6;
    public GameObject number7;

    [Header("Skill Cards")]
    public GameObject skillDestroyer;
    public GameObject targetBreaker;
    public GameObject doubleDraw;
    public GameObject turnBlock;
    public GameObject totalBooster;
    public GameObject secondChance;

    [Header("Hidden Card")]
    public GameObject hiddenCard;

    [Header("Shop Card Designs")]
    public Sprite skillDestroyerUI;
    public Sprite targetBreakerUI;
    public Sprite doubleDrawUI;
    public Sprite turnBlockUI;
    public Sprite totalBoosterUI;
    public Sprite secondChanceUI;

    public GameObject GetNumberCard(int value)
    {
        switch (value)
        {
            case 1: return number1;
            case 2: return number2;
            case 3: return number3;
            case 4: return number4;
            case 5: return number5;
            case 6: return number6;
            case 7: return number7;
            default: return null;
        }
    }

    public GameObject GetSkillCard(int id)
    {
        switch (id)
        {
            case 0: return skillDestroyer;
            case 1: return targetBreaker;
            case 2: return doubleDraw;
            case 3: return turnBlock;
            case 4: return totalBooster;
            case 5: return secondChance;
            default: return null;
        }
    }

    public Sprite GetShopCard(int id)
    {
        switch (id)
        {
            case 0: return skillDestroyerUI;
            case 1: return targetBreakerUI;
            case 2: return doubleDrawUI;
            case 3: return turnBlockUI;
            case 4: return totalBoosterUI;
            case 5: return secondChanceUI;
            default: return null;
        }
    }

    public static GameObject ShowCard(GameObject card, GameObject designPrefab,
        string fallbackText, bool numberCard, GameObject previousDesign = null)
    {
        if (previousDesign != null)
        {
            previousDesign.SetActive(false);
            Destroy(previousDesign);
        }

        TMP_Text label = card.GetComponentInChildren<TMP_Text>(true);
        GameObject design = CreateDesign(card, designPrefab, numberCard);
        bool hasDesign = design != null;

        MeshRenderer body = card.GetComponent<MeshRenderer>();
        if (body != null)
            body.enabled = !hasDesign;

        if (numberCard)
        {
            Transform front = card.transform.Find("Card  front");
            if (front != null)
            {
                if (front.TryGetComponent(out MeshRenderer renderer))
                    renderer.enabled = false;

                if (front.TryGetComponent(out Collider collider))
                    collider.enabled = false;
            }
        }

        if (label != null)
        {
            label.enabled = !hasDesign;
            label.text = fallbackText;

            if (numberCard)
                label.color = Color.white;
        }

        return design;
    }

    private static GameObject CreateDesign(
        GameObject card, GameObject designPrefab, bool numberCard)
    {
        if (designPrefab == null)
            return null;

        MeshFilter cardMesh = card.GetComponent<MeshFilter>();
        if (cardMesh == null || cardMesh.sharedMesh == null)
            return null;

        GameObject design = new GameObject("CardDesign");
        design.SetActive(false);
        design.transform.SetParent(card.transform, false);

        // Cancel the original card's non-uniform scale before fitting the mesh.
        Vector3 cardScale = card.transform.lossyScale;
        Vector3 designScale = new Vector3(
            1f / Mathf.Abs(cardScale.x),
            1f / Mathf.Abs(cardScale.y),
            1f / Mathf.Abs(cardScale.z));

        design.transform.localScale = designScale;

        GameObject model = Instantiate(designPrefab, design.transform);
        model.transform.localPosition = Vector3.zero;
        model.transform.localRotation =
            Quaternion.Euler(0f, numberCard ? 90f : 180f, 0f) *
            model.transform.localRotation;
        model.SetActive(true);

        Bounds modelBounds = new Bounds();
        bool hasMesh = false;

        foreach (Renderer renderer in model.GetComponentsInChildren<Renderer>(true))
        {
            if (!renderer.enabled ||
                !(renderer is MeshRenderer || renderer is SkinnedMeshRenderer))
                continue;

            Bounds bounds = renderer.localBounds;

            for (int x = -1; x <= 1; x += 2)
            for (int y = -1; y <= 1; y += 2)
            for (int z = -1; z <= 1; z += 2)
            {
                Vector3 corner = bounds.center + Vector3.Scale(
                    bounds.extents, new Vector3(x, y, z));
                Vector3 point = design.transform.InverseTransformPoint(
                    renderer.transform.TransformPoint(corner));

                if (!hasMesh)
                {
                    modelBounds = new Bounds(point, Vector3.zero);
                    hasMesh = true;
                }
                else
                    modelBounds.Encapsulate(point);
            }
        }

        if (!hasMesh || modelBounds.size.x <= 0f || modelBounds.size.z <= 0f)
        {
            Destroy(design);
            return null;
        }

        Bounds cardBounds = cardMesh.sharedMesh.bounds;
        float width = cardBounds.size.x * Mathf.Abs(cardScale.x);
        float length = cardBounds.size.z * Mathf.Abs(cardScale.z);
        float fit = Mathf.Min(width / modelBounds.size.x,
            length / modelBounds.size.z);

        model.transform.localPosition = new Vector3(
            -modelBounds.center.x, -modelBounds.min.y, -modelBounds.center.z);
        design.transform.localPosition = new Vector3(
            cardBounds.center.x, cardBounds.min.y, cardBounds.center.z);
        design.transform.localScale = designScale * fit;

        foreach (Collider collider in model.GetComponentsInChildren<Collider>(true))
            collider.enabled = false;

        foreach (Rigidbody body in model.GetComponentsInChildren<Rigidbody>(true))
        {
            body.isKinematic = true;
            body.useGravity = false;
            body.detectCollisions = false;
        }

        foreach (CardClick click in model.GetComponentsInChildren<CardClick>(true))
            click.enabled = false;

        foreach (SkillCardClick click in model.GetComponentsInChildren<SkillCardClick>(true))
            click.enabled = false;

        foreach (TutorialCardClick click in model.GetComponentsInChildren<TutorialCardClick>(true))
            click.enabled = false;

        foreach (TutorialSkillCardClick click in model.GetComponentsInChildren<TutorialSkillCardClick>(true))
            click.enabled = false;

        design.SetActive(true);
        return design;
    }
}
