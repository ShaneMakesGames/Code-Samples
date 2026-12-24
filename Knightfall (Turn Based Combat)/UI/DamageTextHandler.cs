using UnityEngine;
using TMPro;
using System.Collections;

public class DamageTextHandler : MonoBehaviour
{
    public bool isAnimating;

    public TextMeshProUGUI damageText;

    public Color damageColor;
    public Color critDamageColor;
    public Color healingColor;

    public float speedModifier;
    private Vector3 startPos;
    private Vector3 moveDir;
    private float moveTimer;
    public float movementTime;

    public float waitTime;
    public float fadeTime;

    public const float MAX_MOVEMENT_AMOUNT = 20f;

    public void SetupDamageText(string textString, bool isDamage, bool isCrit)
    {
        damageText.text = textString;
        if (!isCrit) damageText.color = isDamage ? damageColor : healingColor;
        else damageText.color = critDamageColor;

        StartAnimating();
    }

    private void StartAnimating()
    {
        isAnimating = true;
        moveTimer = 0;
        damageText.transform.localScale = Vector3.one * 1.5f;
        LeanTween.scale(gameObject, Vector3.one * 0.75f, 0.05f);
        startPos = damageText.transform.position;
        damageText.transform.position = startPos + (GetRandomPosition() / 2);
        moveDir = GetRandomPosition();
        PrefabManager.WaitThenReturnPrefabToPool("Damage Text", gameObject, movementTime);
        StartCoroutine(WaitThenScaleAndFadeOut());
    }

    private void Update()
    {
        if (!isAnimating) return;

        damageText.transform.position += moveDir * Time.deltaTime * speedModifier;
        moveTimer += Time.deltaTime;

        if (moveTimer > movementTime)
        {
            isAnimating = false;
            //damageText.transform.localScale = Vector3.zero;
        }
    }

    private IEnumerator WaitThenScaleAndFadeOut()
    {
        yield return new WaitForSeconds(waitTime / BattleManager.singleton.MasterGameSpeedMultiplier);
        LeanTween.scale(damageText.gameObject, Vector3.zero, fadeTime);
        StartCoroutine(UIAnimations.FadeTextMeshProAlphaOverTimeCoroutine(damageText, 0, fadeTime));
    }

    public static Vector3 GetRandomPosition()
    {
        float randomX = Random.Range(-MAX_MOVEMENT_AMOUNT, MAX_MOVEMENT_AMOUNT);
        float randomY = Random.Range(-MAX_MOVEMENT_AMOUNT, MAX_MOVEMENT_AMOUNT);
        float randomZ = Random.Range(-MAX_MOVEMENT_AMOUNT, MAX_MOVEMENT_AMOUNT);

        return new Vector3(randomX, randomY, randomZ);
    }
}