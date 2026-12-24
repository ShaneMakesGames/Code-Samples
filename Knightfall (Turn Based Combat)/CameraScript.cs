using System.Collections;
using UnityEngine;

public class CameraScript : MonoBehaviour
{
    public Transform screenShakeParent;
    public bool screenShakeActive;

    public void TryScreenShake()
    {
        if (screenShakeActive) return;

        StartCoroutine(ScreenShakeCoroutine(new Vector2(7f, 7f), 0.075f, 0.225f));
    }

    private IEnumerator ScreenShakeCoroutine(Vector2 shakeVector, float shakeDuration, float totalTimeToShakeFor, float startDelayTime = 0f)
    {
        screenShakeActive = true;

        yield return new WaitForSeconds(startDelayTime);

        float totalTimePassed = 0;
        float currentMoveTimePassed = 0;

        Vector3 startPos = screenShakeParent.position;
        Vector3 posAtMoveStart = startPos;
        int sign = 1;
        Vector3 targetPos = new Vector3(startPos.x + (shakeVector.x * sign), startPos.y + (shakeVector.y * sign), startPos.z);

        while (totalTimePassed < totalTimeToShakeFor)
        {
            if (currentMoveTimePassed < shakeDuration)
            {
                screenShakeParent.position = Vector3.Lerp(posAtMoveStart, targetPos, currentMoveTimePassed / shakeDuration);
                currentMoveTimePassed += Time.deltaTime;
            }
            else
            {
                posAtMoveStart = screenShakeParent.position;
                sign = -sign;
                targetPos = new Vector3(startPos.x + (shakeVector.x * sign), startPos.y + (shakeVector.y * sign), startPos.z);
                currentMoveTimePassed = 0;
            }

            totalTimePassed += Time.deltaTime;
            yield return null;
        }

        posAtMoveStart = screenShakeParent.position;
        totalTimePassed = 0;

        while (totalTimePassed < shakeDuration)
        {
            screenShakeParent.position = Vector3.Lerp(posAtMoveStart, startPos, totalTimePassed / shakeDuration);
            totalTimePassed += Time.deltaTime;
            yield return null;
        }

        screenShakeParent.position = startPos;
        screenShakeActive = false;
    }
}
